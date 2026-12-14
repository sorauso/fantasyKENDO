using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

public class HitBoxController : MonoBehaviour
{
    private FighterPlayer ownerPlayer;

    private bool hasTriggered = false;

    private Collider2D currentOther;

    [SerializeField] private float offsetHitStopTime = 0.2f;
    [SerializeField] private float HitStopTime = 0.2f;

    void Start()
    {
        if (ownerPlayer == null) ownerPlayer = GetComponentInParent<FighterPlayer>();
        Debug.Log("ÉIÅ[ÉiÅ[ê›íË");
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

        //çUåÇìØémÇÃê⁄êG
        if (currentOther.CompareTag("HitBox"))
        {

            Debug.Log("çUåÇëäéE");
            CommandActionData ownerActionData = new CommandActionData();
            CommandActionData otherActionData = new CommandActionData();
            ownerActionData = ownerPlayer.currentActionData.Copy();
            otherActionData = otherPlayer.currentActionData.Copy();

            otherPlayer.OnParried(ownerActionData);
            ownerPlayer.OnParried(otherActionData);

            float ownerOffsetLevel = ownerPlayer.currentActionData.offsetLevel;
            float otherOffsetLevel = otherPlayer.currentActionData.offsetLevel;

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
        //ëäéËé©êgÇ…ê⁄êG
        else if (currentOther.CompareTag("HurtBox"))
        {
            if (!ownerPlayer.isAttacking) return;

            HitStopManager.Instance.TriggerSlow(0.5f);

            Debug.Log("çUåÇÉqÉbÉg");
            otherPlayer.TakeDamage(ownerPlayer.currentActionData);
            otherPlayer.GetPartocleManger().PlayHitParticle(otherPlayer.transform.position.x, false);
        }


    }
}
