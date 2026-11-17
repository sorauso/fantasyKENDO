using UnityEngine;

public class RoundEffectController : MonoBehaviour
{
    private bool isReady = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UIAnimation.Instance.PlayRound();
    }

    // Update is called once per frame
    void Update()
    {
        if(UIAnimation.Instance.AnimeState == UIAnimation.AnimationState.Playing)
        {
            return;
        }

        if (isReady)
        {
            return;
        }
        UIAnimation.Instance.PlayReady();
        isReady = true;
    }
}
