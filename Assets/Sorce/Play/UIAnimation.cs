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
    [SerializeField] private RectTransform roundImage;
    [SerializeField] private RectTransform timeUpImage;
    [SerializeField] private RectTransform breakImage;
    [SerializeField] private Image roundNumberImage;
    [SerializeField] private Sprite[] roundNumber = new Sprite[5];
    [SerializeField] private CanvasGroup dadeImage;

    public enum AnimationState
    {
        Idle,       // –¢Ä¶E‘Ò‹@’†
        Playing,    // Ä¶’†
        Finished    // Ä¶I—¹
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
    // ˆÚ“®
    // ==========================================

    public IEnumerator Move(RectTransform target, Vector2 from, Vector2 to, float duration, AnimationCurve curve = null)
    {
        if (target == null)yield break;

        target.anchoredPosition = from;

        yield return Animate(duration, t => target.anchoredPosition = Vector2.LerpUnclamped(from, to, t), curve);
    }

    // ==========================================
    // ‰ñ“]
    // ==========================================

    public IEnumerator Rotate(RectTransform target, float from, float to, float duration, AnimationCurve curve = null)
    {
        if (target == null)yield break;

        target.localRotation =
            Quaternion.Euler(0, 0, from);

        yield return Animate(duration, t => target.localRotation = Quaternion.Euler(0, 0, Mathf.LerpUnclamped(from, to, t)), curve);
    }

    // ==========================================
    // Šg‘åk¬
    // ==========================================

    public IEnumerator Scale(RectTransform target, Vector3 from, Vector3 to, float duration, AnimationCurve curve = null)
    {
        if (target == null)yield break;

        target.localScale = from;

        yield return Animate(duration, t => target.localScale = Vector3.LerpUnclamped(from, to, t), curve);
    }

    // ==========================================
    // ƒtƒF[ƒh
    // ==========================================

    public IEnumerator Fade(CanvasGroup target, float from, float to, float duration, AnimationCurve curve = null)
    {
        if (target == null)yield break;

        target.alpha = from;

        yield return Animate(duration, t => target.alpha = Mathf.LerpUnclamped(from, to, t), curve);
    }

    // ==========================================
    // ‘Ò‹@
    // ==========================================

    public IEnumerator Wait(float duration)
    {
        yield return new WaitForSecondsRealtime(
            Mathf.Max(0f, duration)
        );
    }

    // ==========================================
    // ‹¤’ÊƒAƒjƒ[ƒVƒ‡ƒ“ˆ—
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
        readyImage.gameObject.SetActive(true);

        // ‰Šúó‘Ôi¬‚³‚¢ó‘Ôj
        readyImage.localScale = Vector3.zero;

        // ‡@ Šg‘å‚µ‚È‚ª‚ç“oê
        yield return Scale(
            readyImage,
            new Vector3(13.7161f, 6.2586f, 6.2586f) * 0.6f,
            new Vector3(13.7161f, 6.2586f, 6.2586f),
            0.5f
        );

        // ‡A ˆê’èŠÔ’â~
        yield return Wait(0.5f);

        // ‡B ‚³‚ç‚ÉŠg‘å‚µ‚Ä‘Şê
        yield return Scale(
            readyImage,
            new Vector3(13.7161f, 6.2586f, 6.2586f),
            new Vector3(13.7161f, 6.2586f, 6.2586f) * 2f,
            0.2f
        );

        // ‡C ”ñ•\¦
        readyImage.gameObject.SetActive(false);

        yield return Wait(0.1f);
    }

    public IEnumerator RoundSequence()
    {

        roundImage.gameObject.SetActive(true);

        // ‰Šúó‘Ôi¬‚³‚¢ó‘Ôj
        roundImage.localScale = Vector3.zero;

        // ‡@ Šg‘å‚µ‚È‚ª‚ç“oê
        yield return Scale(
            roundImage,
            Vector3.one * 0.6f,
            Vector3.one,
            0.5f
        );

        // ‡A ˆê’èŠÔ’â~
        yield return Wait(0.5f);

        // ‡B ‚³‚ç‚ÉŠg‘å‚µ‚Ä‘Şê
        yield return Scale(
            roundImage,
            Vector3.one,
            Vector3.one * 2f,
            0.2f
        );

        // ‡C ”ñ•\¦
        roundImage.gameObject.SetActive(false);

        yield return Wait(0.1f);
    }

    private IEnumerator EndSequence(RectTransform target)
    {
        AnimeState = AnimationState.Playing;

        target.gameObject.SetActive(true);

        // ‡@ Šg‘å‚µ‚È‚ª‚ç“oê
        yield return Scale(
            target,
            Vector3.one * 0.6f,
            Vector3.one,
            0.5f
        );

        // ‡A ’â~
        yield return Wait(0.5f);

        // ‡B Šg‘å‚µ‚Ä‘Şê
        yield return Scale(
            target,
            Vector3.one,
            Vector3.one * 2f,
            0.2f
        );

        target.gameObject.SetActive(false);

        // ‡C ƒtƒF[ƒhƒCƒ“
        yield return FadeOutSequence();

        // ‡D ‘S‰‰oI—¹
        AnimeState = AnimationState.Finished;
    }

    public IEnumerator FadeOutSequence()
    {
        AnimeState = AnimationState.Playing;

        dadeImage.gameObject.SetActive(true);

        yield return Fade(
            dadeImage,
            0f,
            1f,
            0.5f
        );

        AnimeState = AnimationState.Finished;
    }

    public IEnumerator FadeInSequence()
    {
        AnimeState = AnimationState.Playing;

        dadeImage.gameObject.SetActive(true);

        yield return Wait(0.2f);

        yield return Fade(
            dadeImage,
            1f,
            0f,
            0.5f
        );

        dadeImage.gameObject.SetActive(false);

        AnimeState = AnimationState.Finished;
    }


    public IEnumerator StartSequence()
    {
        AnimeState = AnimationState.Playing;

        // ƒ‰ƒEƒ“ƒh”Ô†‚ğİ’è
        int round = GameDataManager.Instance.currentRound;

        if (round < 1 || round > roundNumber.Length)
        {
            Debug.LogError($"–³Œø‚Èƒ‰ƒEƒ“ƒh”Ô†: {round}");
            AnimeState = AnimationState.Idle;
            yield break;
        }

        roundNumberImage.sprite = roundNumber[round - 1];

        // ‡@ ƒtƒF[ƒhƒCƒ“
        yield return FadeInSequence();

        // ‡A ROUND‰‰o
        yield return RoundSequence();

        // ‡B READY‰‰o
        yield return ReadySequence();

        // ‡C ‘S‰‰oI—¹
        AnimeState = AnimationState.Finished;
    }


    public IEnumerator TimeUpSequence()
    {
        yield return EndSequence(timeUpImage);
    }

    public void PlayTimeUp()
    {
        if (AnimeState == AnimationState.Playing)
            return;

        StartCoroutine(TimeUpSequence());
    }
    public IEnumerator BreakSequence()
    {
        yield return EndSequence(breakImage);
    }

    public void PlayBreak()
    {
        if (AnimeState == AnimationState.Playing)
            return;

        StartCoroutine(BreakSequence());
    }

    public void PlayStart()
    {
        if (AnimeState == AnimationState.Playing)
            return;

        StartCoroutine(StartSequence());
    }
}