using UnityEngine;
using System.Collections;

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

    private void OnDisable()
    {
        Time.timeScale = 1f;
    }
}