using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private FighterPlayer player1;
    [SerializeField] private FighterPlayer player2;
    [SerializeField] private Image[] p1Hp = new Image[3];
    [SerializeField] private Image[] p2Hp = new Image[3];
    [SerializeField] private Image p1Gage;
    [SerializeField] private Image p2Gage;
    [SerializeField] private Sprite[] HpSprites = new Sprite[2];

    private bool isEndAnime = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void AddPlayer(FighterPlayer p1, FighterPlayer p2)
    {
        player1 = p1;
        player2 = p2;
        Debug.Log("SetPlayer");
    }

    // Update is called once per frame
    void Update()
    {
        if (player1 != null)
        {
            float p1g = (player1.currentGage * 2.1f) + 180;
            p1Gage.transform.rotation = Quaternion.Euler(0, 0, p1g);
            if (player1.currentHP == 3)
            {
                p1Hp[0].sprite = HpSprites[0];
                p1Hp[1].sprite = HpSprites[0];
                p1Hp[2].sprite = HpSprites[0];
            }
            else if (player1.currentHP == 2)
            {
                p1Hp[0].sprite = HpSprites[1];
                p1Hp[1].sprite = HpSprites[0];
                p1Hp[2].sprite = HpSprites[0];
            }
            else if (player1.currentHP == 1)
            {
                p1Hp[0].sprite = HpSprites[1];
                p1Hp[1].sprite = HpSprites[1];
                p1Hp[2].sprite = HpSprites[0];
            }
            else if (player1.currentHP == 0)
            {
                p1Hp[0].sprite = HpSprites[1];
                p1Hp[1].sprite = HpSprites[1];
                p1Hp[2].sprite = HpSprites[1];
            }

            if (player1.currentHP <= 0)
            {
                if (!isEndAnime)
                {
                    UIAnimation.Instance.PlayBreak();
                    isEndAnime = true;
                }
                if (UIAnimation.Instance.AnimeState == UIAnimation.AnimationState.Playing)
                {
                    return;
                }
                GameDataManager.Instance.AddRoundWin(0);
                GameDataManager.Instance.AddRound();
                if (GameDataManager.Instance.player01Wins >= 3)
                {
                    SceneManager.Instance.SceneChenge("Results");
                }
                else
                {
                    SceneManager.Instance.SceneChenge("fantasyKENDO");
                }
            }
        }

        if (player2 != null)
        {
            float p2g = (player2.currentGage * 2.1f) + 180;
            p2g *= -1;
            p2Gage.transform.rotation = Quaternion.Euler(0, 0, p2g);
            if (player2.currentHP == 3)
            {
                p2Hp[0].sprite = HpSprites[0];
                p2Hp[1].sprite = HpSprites[0];
                p2Hp[2].sprite = HpSprites[0];
            }
            else if (player2.currentHP == 2)
            {
                p2Hp[0].sprite = HpSprites[1];
                p2Hp[1].sprite = HpSprites[0];
                p2Hp[2].sprite = HpSprites[0];
            }
            else if (player2.currentHP == 1)
            {
                p2Hp[0].sprite = HpSprites[1];
                p2Hp[1].sprite = HpSprites[1];
                p2Hp[2].sprite = HpSprites[0];
            }
            else if (player2.currentHP == 0)
            {
                p2Hp[0].sprite = HpSprites[1];
                p2Hp[1].sprite = HpSprites[1];
                p2Hp[2].sprite = HpSprites[1];
                
            }

            if(player2.currentHP <= 0)
            {
                if (!isEndAnime)
                {
                    UIAnimation.Instance.PlayBreak();
                    isEndAnime = true;
                }
                if (UIAnimation.Instance.AnimeState == UIAnimation.AnimationState.Playing)
                {
                    return;
                }
                GameDataManager.Instance.AddRoundWin(1);
                GameDataManager.Instance.AddRound();
                if (GameDataManager.Instance.player02Wins >= 3)
                {
                    SceneManager.Instance.SceneChenge("Results");
                }
                else
                {
                    SceneManager.Instance.SceneChenge("fantasyKENDO");
                }
            }
        }
    }
}
