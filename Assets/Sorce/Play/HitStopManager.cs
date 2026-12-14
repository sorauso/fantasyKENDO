using System.Collections;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class HitStopManager : MonoBehaviour
{
    public static HitStopManager Instance { get; private set; }

    private Coroutine hitStopCoroutine;

    public bool IsStopping { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public void HitStop(float duration)
    {
        if (hitStopCoroutine != null)
        {
            StopCoroutine(hitStopCoroutine);
        }

        hitStopCoroutine = StartCoroutine(HitStopRoutine(duration));
    }

    public void TriggerSlow(float duration)
    {
        if (hitStopCoroutine != null)
        {
            StopCoroutine(hitStopCoroutine);
        }

        hitStopCoroutine = StartCoroutine(SlowRoutine(duration));
    }

    private IEnumerator HitStopRoutine(float duration)
    {
        // ゲームを停止
        Time.timeScale = 0f;
        IsStopping = true;

        // 指定時間待機
        yield return new WaitForSecondsRealtime(duration);

        // ゲームを再開
        Time.timeScale = 1f;
        IsStopping = false;

        hitStopCoroutine = null;
    }

    private IEnumerator SlowRoutine(float duration)
    {
        // ゲームを停止
        IsStopping = true;

        float timer = 0.0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float t = timer / duration;

            Time.timeScale = Mathf.Lerp(0.0f, 0.7f, t);

            yield return null;
        }

        // ゲームを再開
        Time.timeScale = 1f;
        IsStopping = false;

        hitStopCoroutine = null;
    }

    private void OnDisable()
    {
        Time.timeScale = 1f;
    }
}