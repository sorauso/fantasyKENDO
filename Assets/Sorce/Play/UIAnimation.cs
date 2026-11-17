using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class UIAnimation : MonoBehaviour
{
    public static UIAnimation Instance { get; private set; }

    [Header("Default Settings")]
    [SerializeField]
    private AnimationCurve defaultCurve =
        AnimationCurve.EaseInOut(0, 0, 1, 1);

    [SerializeField] private RectTransform readyImage;
    [SerializeField] private RectTransform roundImage;
    [SerializeField] private RectTransform timeUpImage;
    [SerializeField] private RectTransform breakImage;
    [SerializeField] private Image roundNumberImage;
    [SerializeField] private Sprite[] roundNumber = new Sprite[5];

    public enum AnimationState
    {
        Idle,       // ñ¢çƒê∂ÅEë“ã@íÜ
        Playing,    // çƒê∂íÜ
        Finished    // çƒê∂èIóπ
    }

    public AnimationState AnimeState { get; private set; } = AnimationState.Idle;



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
    // à⁄ìÆ
    // ==========================================

    public IEnumerator Move(RectTransform target, Vector2 from, Vector2 to, float duration, AnimationCurve curve = null)
    {
        if (target == null)yield break;

        target.anchoredPosition = from;

        yield return Animate(duration, t => target.anchoredPosition = Vector2.LerpUnclamped(from, to, t), curve);
    }

    // ==========================================
    // âÒì]
    // ==========================================

    public IEnumerator Rotate(RectTransform target, float from, float to, float duration, AnimationCurve curve = null)
    {
        if (target == null)yield break;

        target.localRotation =
            Quaternion.Euler(0, 0, from);

        yield return Animate(duration, t => target.localRotation = Quaternion.Euler(0, 0, Mathf.LerpUnclamped(from, to, t)), curve);
    }

    // ==========================================
    // ägëÂèkè¨
    // ==========================================

    public IEnumerator Scale(RectTransform target, Vector3 from, Vector3 to, float duration, AnimationCurve curve = null)
    {
        if (target == null)yield break;

        target.localScale = from;

        yield return Animate(duration, t => target.localScale = Vector3.LerpUnclamped(from, to, t), curve);
    }

    // ==========================================
    // ÉtÉFÅ[Éh
    // ==========================================

    public IEnumerator Fade(CanvasGroup target, float from, float to, float duration, AnimationCurve curve = null)
    {
        if (target == null)yield break;

        target.alpha = from;

        yield return Animate(duration, t => target.alpha = Mathf.LerpUnclamped(from, to, t), curve);
    }

    // ==========================================
    // ë“ã@
    // ==========================================

    public IEnumerator Wait(float duration)
    {
        yield return new WaitForSecondsRealtime(
            Mathf.Max(0f, duration)
        );
    }

    // ==========================================
    // ã§í ÉAÉjÉÅÅ[ÉVÉáÉìèàóù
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
        AnimeState = AnimationState.Playing;

        readyImage.gameObject.SetActive(true);

        // èâä˙èÛë‘Åiè¨Ç≥Ç¢èÛë‘Åj
        readyImage.localScale = Vector3.zero;

        // á@ ägëÂÇµÇ»Ç™ÇÁìoèÍ
        yield return Scale(
            readyImage,
            new Vector3(13.7161f, 6.2586f, 6.2586f) * 0.6f,
            new Vector3(13.7161f, 6.2586f, 6.2586f),
            0.5f
        );

        // áA àÍíËéûä‘í‚é~
        yield return Wait(0.5f);

        // áB Ç≥ÇÁÇ…ägëÂÇµÇƒëﬁèÍ
        yield return Scale(
            readyImage,
            new Vector3(13.7161f, 6.2586f, 6.2586f),
            new Vector3(13.7161f, 6.2586f, 6.2586f) * 2f,
            0.2f
        );

        // áC îÒï\é¶
        readyImage.gameObject.SetActive(false);

        AnimeState = AnimationState.Finished;
    }

    public IEnumerator RoundSequence()
    {
        AnimeState = AnimationState.Playing;

        roundImage.gameObject.SetActive(true);

        // èâä˙èÛë‘Åiè¨Ç≥Ç¢èÛë‘Åj
        roundImage.localScale = Vector3.zero;

        // á@ ägëÂÇµÇ»Ç™ÇÁìoèÍ
        yield return Scale(
            roundImage,
            Vector3.one * 0.6f,
            Vector3.one,
            0.5f
        );

        // áA àÍíËéûä‘í‚é~
        yield return Wait(0.5f);

        // áB Ç≥ÇÁÇ…ägëÂÇµÇƒëﬁèÍ
        yield return Scale(
            roundImage,
            Vector3.one,
            Vector3.one * 2f,
            0.2f
        );

        // áC îÒï\é¶
        roundImage.gameObject.SetActive(false);

        AnimeState = AnimationState.Finished;
    }

    public IEnumerator RoundTimeUp()
    {
        AnimeState = AnimationState.Playing;

        timeUpImage.gameObject.SetActive(true);

        // èâä˙èÛë‘Åiè¨Ç≥Ç¢èÛë‘Åj
        timeUpImage.localScale = Vector3.zero;

        // á@ ägëÂÇµÇ»Ç™ÇÁìoèÍ
        yield return Scale(
            timeUpImage,
            Vector3.one * 0.6f,
            Vector3.one,
            0.5f
        );

        // áA àÍíËéûä‘í‚é~
        yield return Wait(0.5f);

        // áB Ç≥ÇÁÇ…ägëÂÇµÇƒëﬁèÍ
        yield return Scale(
            timeUpImage,
            Vector3.one,
            Vector3.one * 2f,
            0.2f
        );

        // áC îÒï\é¶
        timeUpImage.gameObject.SetActive(false);

        AnimeState = AnimationState.Finished;
    }
    public IEnumerator RoundBreak()
    {
        AnimeState = AnimationState.Playing;

        breakImage.gameObject.SetActive(true);

        // èâä˙èÛë‘Åiè¨Ç≥Ç¢èÛë‘Åj
        breakImage.localScale = Vector3.zero;

        // á@ ägëÂÇµÇ»Ç™ÇÁìoèÍ
        yield return Scale(
            breakImage,
            Vector3.one * 0.6f,
            Vector3.one,
            0.5f
        );

        // áA àÍíËéûä‘í‚é~
        yield return Wait(0.5f);

        // áB Ç≥ÇÁÇ…ägëÂÇµÇƒëﬁèÍ
        yield return Scale(
            breakImage,
            Vector3.one,
            Vector3.one * 2f,
            0.2f
        );

        // áC îÒï\é¶
        breakImage.gameObject.SetActive(false);

        AnimeState = AnimationState.Finished;
    }


    public void PlayReady()
    {
        if (AnimeState == AnimationState.Playing)
            return;

        StartCoroutine(ReadySequence());
    }

    public void PlayRound()
    {
        if (AnimeState == AnimationState.Playing)
            return;

        int round = GameDataManager.Instance.currentRound;
        if(round > 5)
        {
            return;
        }
        roundNumberImage.sprite = roundNumber[round -1];

        StartCoroutine(RoundSequence());
    }

    public void RoundTimeUpPlayTimeUp()
    {
        if (AnimeState == AnimationState.Playing)
            return;

        StartCoroutine(RoundTimeUp());
    }

    public void PlayBreak()
    {
        if (AnimeState == AnimationState.Playing)
            return;

        StartCoroutine(RoundBreak());
    }
}