using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

public class HitBoxController : MonoBehaviour
{
    private FighterPlayer ownerPlayer;

    private bool hasTriggered = false;

    private Collider2D currentOther;

    [SerializeField] private float offsetHitStopTime = 0.2f;
    [SerializeField] private float HitStopTime = 0.2f;

    //コマンド情報保存用
    CommandActionData ownerData = new CommandActionData();
    CommandActionData otherData = new CommandActionData();

    void Start()
    {
        if (ownerPlayer == null) ownerPlayer = GetComponentInParent<FighterPlayer>();
        Debug.Log("オーナー設定");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        hasTriggered = true;

        currentOther = other;
        FighterPlayer otherPlayer = currentOther.GetComponentInParent<FighterPlayer>();
        if (otherPlayer == null)
        {
            hasTriggered = false;
            currentOther = null;
            return;
        }

        ownerData = ownerPlayer.currentActionData.Copy();
        otherData = otherPlayer.currentActionData.Copy();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if(hasTriggered)
        {
            Debug.Log("接触中");
        }
    }

    void LateUpdate()
    {
        if (!hasTriggered) return;

        FighterPlayer otherPlayer = currentOther.GetComponentInParent<FighterPlayer>();
        if (otherPlayer == null) return;
        if (otherPlayer == ownerPlayer) return;

        hasTriggered = false;

        //攻撃同士の接触
        if (currentOther.CompareTag("HitBox"))
        {

            Debug.Log("攻撃相殺");

            otherPlayer.OnParried(ownerData);
            //ownerPlayer.OnParried(otherData);

            float ownerOffsetLevel = ownerData.offsetLevel;
            float otherOffsetLevel = otherData.offsetLevel;

            int ofsetpatern = otherPlayer.GetPartocleManger().ChoisEffect(ownerOffsetLevel, otherOffsetLevel);
            if(ofsetpatern == 3)
            {
                HitStopManager.Instance.TriggerSlow(0.3f);
            }
            else if (ofsetpatern == 2)
            {
                HitStopManager.Instance.TriggerSlow(0.2f);

            }
            else if (ofsetpatern == 1)
            {
                HitStopManager.Instance.HitStop(HitStopTime);
                
            }

            otherPlayer.GetPartocleManger().PlayEffect(ownerOffsetLevel, otherOffsetLevel, otherPlayer.transform.position.x, ownerPlayer.transform.position.x, otherPlayer.isFacingRight);
            ownerPlayer.GetPartocleManger().PlayEffect(otherOffsetLevel, ownerOffsetLevel, otherPlayer.transform.position.x, ownerPlayer.transform.position.x, ownerPlayer.isFacingRight);
            ownerPlayer.GetPartocleManger().EndSpethal();
        }
        //相手自身に接触
        else if (currentOther.CompareTag("HurtBox"))
        {
            if (!ownerPlayer.isAttacking) return;

            ownerPlayer.SetHitBox(false);

            HitStopManager.Instance.TriggerSlow(0.5f);

            Debug.Log("攻撃ヒット");
            otherPlayer.TakeDamage(ownerPlayer.currentActionData);
            otherPlayer.GetPartocleManger().PlayHitParticle(otherPlayer.transform.position.x, false);
        }
        else
        {
            Debug.Log("当たり判定：例外");
        }
    }
}
