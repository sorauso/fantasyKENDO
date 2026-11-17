using UnityEngine;

public class HitBoxController : MonoBehaviour
{
    private FighterPlayer ownerPlayer;

    void Start()
    {
        if(ownerPlayer == null)ownerPlayer = GetComponentInParent<FighterPlayer>();
        Debug.Log("ƒI[ƒi[İ’è");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        FighterPlayer otherPlayer = other.GetComponentInParent<FighterPlayer>();
        if (otherPlayer == null) return;
        if (otherPlayer == ownerPlayer) return;

        //UŒ‚“¯m‚ÌÚG
        if (other.CompareTag("HitBox"))
        {
            HitStopManager.Instance.HitStop(0.2f);

            Debug.Log("UŒ‚‘ŠE");
            float otherOffsetLevel = otherPlayer.GetOffsetLevel();
            float ownerOffsetLevel = ownerPlayer.GetOffsetLevel();
            otherPlayer.OnParried(ownerOffsetLevel);
            ownerPlayer.OnParried(otherOffsetLevel);
        }
        //‘Šè©g‚ÉÚG
        else if(other.CompareTag("HurtBox"))
        {
            if (!ownerPlayer.isAttacking) return;

            Debug.Log("UŒ‚ƒqƒbƒg");
            float damage = ownerPlayer.GetAttackDamage();
            otherPlayer.TakeDamage((int)damage);

            HitStopManager.Instance.HitStop(0.5f);
        }
    }
}
