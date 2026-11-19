using UnityEngine;

public class HitBoxController : MonoBehaviour
{
    private FighterPlayer ownerPlayer;

    private bool hasTriggered = false;

    private Collider2D currentOther;

    [SerializeField] private float offsetHitStopTime = 0.2f;
    [SerializeField] private float HitStopTime = 0.2f;

    void Start()
    {
        if(ownerPlayer == null)ownerPlayer = GetComponentInParent<FighterPlayer>();
        Debug.Log("ƒI[ƒi[İ’è");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        hasTriggered = true;
        currentOther = other;
    }

    void LateUpdate()
    {
        if (!hasTriggered) return;
        hasTriggered = false;

        if (HitStopManager.Instance.IsStopping) return;

        FighterPlayer otherPlayer = currentOther.GetComponentInParent<FighterPlayer>();
        if (otherPlayer == null) return;
        if (otherPlayer == ownerPlayer) return;

        //UŒ‚“¯m‚ÌÚG
        if (currentOther.CompareTag("HitBox"))
        {
            HitStopManager.Instance.HitStop(offsetHitStopTime);

            Debug.Log("UŒ‚‘ŠE");
            float otherOffsetLevel = otherPlayer.GetOffsetLevel();
            float ownerOffsetLevel = ownerPlayer.GetOffsetLevel();
            otherPlayer.OnParried(ownerOffsetLevel);
            ownerPlayer.OnParried(otherOffsetLevel);
            otherPlayer.GetPartocleManger().PlayEffect(ownerOffsetLevel,otherOffsetLevel, otherPlayer.transform.position.x, ownerPlayer.transform.position.x, otherPlayer.isFacingRight);
            ownerPlayer.GetPartocleManger().PlayEffect(otherOffsetLevel,ownerOffsetLevel, otherPlayer.transform.position.x, ownerPlayer.transform.position.x, ownerPlayer.isFacingRight);
        }
        //‘Šè©g‚ÉÚG
        else if (currentOther.CompareTag("HurtBox"))
        {
            if (!ownerPlayer.isAttacking) return;

            HitStopManager.Instance.HitStop(HitStopTime);

            Debug.Log("UŒ‚ƒqƒbƒg");
            float damage = ownerPlayer.GetAttackDamage();
            otherPlayer.TakeDamage((int)damage);
            otherPlayer.GetPartocleManger().PlayHitParticle(otherPlayer.transform.position.x, false);
        }

       
    }
}
