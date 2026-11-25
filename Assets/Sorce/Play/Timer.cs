using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [Header("数字画像 0～9")]
    [SerializeField] private Sprite[] numberSprites = new Sprite[10];

    [Header("表示用Image")]
    [SerializeField] private Image tensImage;
    [SerializeField] private Image onesImage;

    [Header("タイマー")]
    [SerializeField] private int startTime = 10;

    [SerializeField] private PlayerUI playerUI;

    private int remainingTime;
    private float timer;
    private bool isRunning;

    private void Start()
    {
        remainingTime = startTime;
        timer = 0.0f;
        isRunning = true;

        UpdateDisplay();
    }

    private void Update()
    {
        if (!isRunning) return;

        if(UIAnimation.Instance.AnimeState == UIAnimation.AnimationState.Playing)
        {
            return;
        }

        timer += Time.deltaTime;

        while (timer >= 1.0f)
        {
            timer -= 1.0f;

            remainingTime--;
            remainingTime = Mathf.Max(remainingTime, 0);

            UpdateDisplay();

            if (remainingTime <= 0)
            {

                StartCoroutine(TimeUpSequence());
                break;
            }
        }
    }

    private IEnumerator TimeUpSequence()
    {
        isRunning = false;

        // TIME UP演出が終了するまで待つ
        yield return UIAnimation.Instance.TimeUpSequence();
        playerUI.WasWin();

        // 次のラウンドへ
        GameDataManager.Instance.AddRound();
        if (playerUI.isEnd())
        {
            SceneManager.Instance.SceneChenge("Results");
        }
        else
        {
            SceneManager.Instance.SceneChenge("fantasyKENDO");
        }
    }

    private void UpdateDisplay()
    {
        int tens = remainingTime / 10;
        int ones = remainingTime % 10;

        tensImage.sprite = numberSprites[tens];
        onesImage.sprite = numberSprites[ones];
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public void StartTimer()
    {
        isRunning = true;
    }

    public void ResetTimer()
    {
        remainingTime = startTime;
        timer = 0.0f;
        isRunning = false;
        UpdateDisplay();
    }

    public int GetRemainingTime()
    {
        return remainingTime;
    }
}
