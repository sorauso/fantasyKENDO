using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

public class HitBoxController : MonoBehaviour
{
    private FighterPlayer ownerPlayer;

    private bool hasTriggered = false;

    private Collider2D currentOther;

    [SerializeField] private float HitStopTime = 0.2f;

    //定数
    private const string TAG_HIT_BOX = "HitBox";
    private const string TAG_HURT_BOX = "HurtBox";

    private const int OFFSET_PATTERN_HEAVY_SLOW = 3;
    private const int OFFSET_PATTERN_MEDIUM_SLOW = 2;
    private const int OFFSET_PATTERN_HIT_STOP = 1;

    private const float HEAVY_SLOW_SCALE = 0.3f;
    private const float MEDIUM_SLOW_SCALE = 0.2f;
    private const float HIT_SLOW_SCALE = 0.5f;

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

        Debug.Log("当たり判定接触");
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
        if (currentOther.CompareTag(TAG_HIT_BOX))
        {

            Debug.Log("攻撃相殺");

            otherPlayer.OnParried(ownerData);

            float ownerOffsetLevel = ownerData.offsetLevel;
            float otherOffsetLevel = otherData.offsetLevel;

            int offsetpatern = otherPlayer.GetPartocleManger().ChoisEffect(ownerOffsetLevel, otherOffsetLevel);
            ApplyClashHitStop(offsetpatern);

            otherPlayer.GetPartocleManger().PlayEffect(ownerOffsetLevel, otherOffsetLevel, otherPlayer.transform.position.x, ownerPlayer.transform.position.x, otherPlayer.isFacingRight);
            ownerPlayer.GetPartocleManger().PlayEffect(otherOffsetLevel, ownerOffsetLevel, otherPlayer.transform.position.x, ownerPlayer.transform.position.x, ownerPlayer.isFacingRight);
            ownerPlayer.GetPartocleManger().EndSpethal();
        }
        //相手自身に接触
        else if (currentOther.CompareTag(TAG_HURT_BOX))
        {
            if (!ownerPlayer.isAttacking) return;

            ownerPlayer.SetHitBox(false);

            HitStopManager.Instance.TriggerSlow(HIT_SLOW_SCALE);

            Debug.Log("攻撃ヒット");
            otherPlayer.TakeDamage(ownerPlayer.currentActionData);
            otherPlayer.GetPartocleManger().PlayHitParticle(otherPlayer.transform.position.x, false);
        }
        else
        {
            Debug.Log("当たり判定：例外");
        }
    }

    //相殺演出
    private void ApplyClashHitStop(int offsetPattern)
    {
        if(offsetPattern == OFFSET_PATTERN_HEAVY_SLOW)
        {
            HitStopManager.Instance.TriggerSlow(HEAVY_SLOW_SCALE);
        }
        else if(offsetPattern == OFFSET_PATTERN_MEDIUM_SLOW)
        {
            HitStopManager.Instance.TriggerSlow(MEDIUM_SLOW_SCALE);
        }
        else if(offsetPattern == OFFSET_PATTERN_HIT_STOP)
        {
            HitStopManager.Instance.HitStop(HitStopTime);
        }
    }
}
