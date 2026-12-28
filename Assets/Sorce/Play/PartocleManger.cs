using UnityEngine;

public class PartocleManger : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem hitParticle;
    [SerializeField]
    private ParticleSystem AdvantageParticle;
    [SerializeField]
    private ParticleSystem EvenParticle;
    [SerializeField]
    private ParticleSystem guardEffect;
    [SerializeField]
    private ParticleSystem SpethalEffect;
    [SerializeField]
    private ParticleSystem SpethalOube;

    public void PlayEffect(float othr, float owner,float ohPosX, float owPosX, bool isLeft)
    {
        int uin1 = ChoisEffect(othr, owner);

        float posX = owPosX + ((ohPosX - owPosX) / 2);
        if (uin1 == -1)
        {
            Debug.LogError("予期せぬ値");
        }
        if(uin1 == 2)
        {
            PlayAdvantageParticle(posX, isLeft);
        }
        else if (uin1 == 1)
        {
            PlayEvenParticle(posX);
        }
        else if(uin1 == 3)
        {
            PlaySpethalParticle(posX, isLeft);
        }
    }

    public int ChoisEffect(float othr,float owner)
    {
        if (owner == 4)
        {
            if (othr == -1)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }
        else if (owner == -1)
        {
            if (othr == 4)
            {
                return 2;
            }
            else
            {
                return 0;
            }
        }
        else if(owner == 5)
        {
            return 3;
        }
        else
        {
            if (othr == owner || othr == 4)
            {
                return 1;
            }
            else if (othr > owner)
            {
                return 0;
            }
            else if(othr < owner)
            {
                return 2;
            }
        }
        return -1;
    }

    public void PlayHitParticle(float posX,bool isLeft)
    {
        Vector3 pos = hitParticle.transform.position;
        hitParticle.transform.position = new Vector3(posX,pos.y,pos.z);
        hitParticle.Play();
    }

    public void PlayAdvantageParticle(float posX, bool isLeft)
    {
        Vector3 pos = AdvantageParticle.transform.position;
        AdvantageParticle.transform.position = new Vector3(posX, pos.y, pos.z);
        AdvantageParticle.Play();
    }
    public void PlaySpethalParticle(float posX, bool isLeft)
    {
        Vector3 pos = SpethalEffect.transform.position;
        SpethalEffect.transform.position = new Vector3(posX, pos.y, pos.z);
        SpethalEffect.Play();
    }

    public void PlayEvenParticle(float posX)
    {
        Vector3 pos = EvenParticle.transform.position;
        EvenParticle.transform.position = new Vector3(posX, pos.y, pos.z);
        EvenParticle.Play();
    }
    public void StartGuard(float posX)
    {
        Vector3 pos = guardEffect.transform.position;
        guardEffect.transform.position = new Vector3(posX, pos.y, pos.z);
        guardEffect.Play();
    }
    public void EndGuard()
    {
        guardEffect.Stop(
            true,
            ParticleSystemStopBehavior.StopEmitting
        );
    }
    public void StartSpethal(float posX)
    {
        Vector3 pos = SpethalOube.transform.position;
        SpethalOube.transform.position = new Vector3(posX, pos.y, pos.z);
        SpethalOube.Play();
    }
    public void EndSpethal() 
    {
        SpethalOube.Stop(
            true,
            ParticleSystemStopBehavior.StopEmitting
        );
    }
}
