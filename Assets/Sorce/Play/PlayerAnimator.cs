using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerAnimator : MonoBehaviour
{
    [Header("セクション毎の基準フレーム")]
    [SerializeField] private float baseFrame = 60.0f;

    //アニメーター
    private Animator animator;
    //現在再生中のアニメーション
    private string currentAnimation = "";
    //速度パラメーターのハッシュ
    private static readonly int HashSpeed = Animator.StringToHash("Speed");

    private void Awake()
    {
        if(animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    /// <summary>
    /// アニメーションを変更する関数
    /// </summary>
    /// <param name="animationName">変更したいアニメーション名</param>
    /// <param name="blendTime">アニメーションブレンド時間</param>
    /// <param name="canPlayConsecutively">連続再生可能かどうか</param>
    public void ChangeAnimation(string animationName, float blendTime = 0.1f, bool canPlayConsecutively = false)
    {
        if (animator == null) return;

        if (!canPlayConsecutively)
        {
            if (currentAnimation == animationName) return;
        }

        currentAnimation = animationName;

        animator.CrossFadeInFixedTime(animationName, blendTime, -1, 0f);

        //アニメーションの速度を1に戻す
        ChangeAnimationSpeed();
    }

    /// <summary>
    /// アニメーションの再生速度を変更する
    /// </summary>
    /// <param name="animationFrame">再生したいフレーム数</param>
    public void ChangeAnimationSpeed(int animationFrame = 60)
    {
        if (animator == null) return;

        if (animationFrame <= 0) return;

        if(animationFrame == baseFrame)
        {
            animator.SetFloat(HashSpeed, 1.0f);
            return;
        }

        float rate = baseFrame / animationFrame;
        float speed = 1.0f * rate;
        Debug.Log($"アニメーション再生速度を変更：{speed}");

        animator.SetFloat(HashSpeed, speed);
    }
}
