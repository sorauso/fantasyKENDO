using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIAnimation : MonoBehaviour
{
    public static UIAnimation Instance { get; private set; }

    [Header("Default Settings")]
    [SerializeField]
    private AnimationCurve defaultCurve =
        AnimationCurve.EaseInOut(0, 0, 1, 1);

    [SerializeField] private RectTransform readyImage;

    public enum AnimationState
    {
        Idle,       // 未再生・待機中
        Playing,    // 再生中
        Finished    // 再生終了
    }

    public AnimationState ReadyState { get; private set; } = AnimationState.Idle;



    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    // ==========================================
    // 移動
    // ==========================================

    public IEnumerator Move(RectTransform target, Vector2 from, Vector2 to, float duration, AnimationCurve curve = null)
    {
        if (target == null)yield break;

        target.anchoredPosition = from;

        yield return Animate(duration, t => target.anchoredPosition = Vector2.LerpUnclamped(from, to, t), curve);
    }

    // ==========================================
    // 回転
    // ==========================================

    public IEnumerator Rotate(RectTransform target, float from, float to, float duration, AnimationCurve curve = null)
    {
        if (target == null)yield break;

        target.localRotation =
            Quaternion.Euler(0, 0, from);

        yield return Animate(duration, t => target.localRotation = Quaternion.Euler(0, 0, Mathf.LerpUnclamped(from, to, t)), curve);
    }

    // ==========================================
    // 拡大縮小
    // ==========================================

    public IEnumerator Scale(RectTransform target, Vector3 from, Vector3 to, float duration, AnimationCurve curve = null)
    {
        if (target == null)yield break;

        target.localScale = from;

        yield return Animate(duration, t => target.localScale = Vector3.LerpUnclamped(from, to, t), curve);
    }

    // ==========================================
    // フェード
    // ==========================================

    public IEnumerator Fade(CanvasGroup target, float from, float to, float duration, AnimationCurve curve = null)
    {
        if (target == null)yield break;

        target.alpha = from;

        yield return Animate(duration, t => target.alpha = Mathf.LerpUnclamped(from, to, t), curve);
    }

    // ==========================================
    // 待機
    // ==========================================

    public IEnumerator Wait(float duration)
    {
        yield return new WaitForSecondsRealtime(
            Mathf.Max(0f, duration)
        );
    }

    // ==========================================
    // 共通アニメーション処理
    // ==========================================

    private IEnumerator Animate(float duration, System.Action<float> onUpdate, AnimationCurve curve = null)
    {
        curve ??= defaultCurve;

        if (duration <= 0f)
        {
            onUpdate(1f);
            yield break;
        }

        float elapsed = 0f;

        onUpdate(curve.Evaluate(0f));

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);

            onUpdate(curve.Evaluate(progress));

            yield return null;
        }

        onUpdate(curve.Evaluate(1f));
    }

    public IEnumerator ReadySequence()
    {
        ReadyState = AnimationState.Playing;

        readyImage.gameObject.SetActive(true);

        yield return UIAnimation.Instance.Move(readyImage, new Vector2(-1200, 0), Vector2.zero, 0.3f);

        yield return UIAnimation.Instance.Wait(0.5f);

        readyImage.gameObject.SetActive(false);

        ReadyState = AnimationState.Finished;
    }



    public void PlayReady()
    {
        if (ReadyState == AnimationState.Playing)
            return;

        StartCoroutine(ReadySequence());
    }
}