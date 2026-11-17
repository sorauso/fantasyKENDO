using UnityEngine;
using UnityEngine.UI;


public class RoundWinUI : MonoBehaviour
{
    [SerializeField] private Sprite[] winSprites = new Sprite[2];
    [SerializeField] private Image[] p1win = new Image[3];
    [SerializeField] private Image[] p2win = new Image[3];
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (GameDataManager.Instance.player01Wins == 3)
        {
            p1win[0].sprite = winSprites[0];
            p1win[1].sprite = winSprites[0];
            p1win[2].sprite = winSprites[0];
        }
        else if (GameDataManager.Instance.player01Wins == 2)
        {
            p1win[0].sprite = winSprites[0];
            p1win[1].sprite = winSprites[0];
            p1win[2].sprite = winSprites[1];
        }
        else if (GameDataManager.Instance.player01Wins == 1)
        {
            p1win[0].sprite = winSprites[0];
            p1win[1].sprite = winSprites[1];
            p1win[2].sprite = winSprites[1];
        }
        else if (GameDataManager.Instance.player01Wins == 0)
        {
            p1win[0].sprite = winSprites[1];
            p1win[1].sprite = winSprites[1];
            p1win[2].sprite = winSprites[1];
        }

        if (GameDataManager.Instance.player02Wins == 3)
        {
            p2win[0].sprite = winSprites[0];
            p2win[1].sprite = winSprites[0];
            p2win[2].sprite = winSprites[0];
        }
        else if (GameDataManager.Instance.player02Wins == 2)
        {
            p2win[0].sprite = winSprites[0];
            p2win[1].sprite = winSprites[0];
            p2win[2].sprite = winSprites[1];
        }
        else if (GameDataManager.Instance.player02Wins == 1)
        {
            p2win[0].sprite = winSprites[0];
            p2win[1].sprite = winSprites[1];
            p2win[2].sprite = winSprites[1];
        }
        else if (GameDataManager.Instance.player02Wins == 0)
        {
            p2win[0].sprite = winSprites[1];
            p2win[1].sprite = winSprites[1];
            p2win[2].sprite = winSprites[1];
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
