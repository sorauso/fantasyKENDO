using System.Collections;
using UnityEngine;

public class BuffSpecialAttack : SpecialAttack
{
    [Header("相殺＆長押し設定")]
    [SerializeField] private int offsetContinueFrame = 10;
    [SerializeField] private float offsetReach = 0.2f;
    [SerializeField] private int holdRequireFrame = 60;
    [SerializeField] private int recoveryFrame = 20;

    [Header("バフ設定")]
    [SerializeField] private float moveSpeedMultiplier = 2.0f;
    [SerializeField] private int buffDurationFrame = 300;

    //定数
    private const int BUFF_OFFSET_LEVEL = 5;
    private const float DEFAULT_MOVE_SPEED_MULTIPLER = 1.0f;
    private const string ACTION_BUFF = "BUFF";
    private const string ANIM_BUFF_START = "BUFF_START";
    private const string ANIM_BUFF_HOLD = "BUFF_HOLD";
    private const string ANIM_BUFF_END = "BUFF_END";

    private bool isBuffActive = false;

    public override void Execute()
    {
        CommandActionData data = new CommandActionData();
        data.Initialize();
        data.actionName = ACTION_BUFF;
        data.offsetLevel = BUFF_OFFSET_LEVEL;
        data.offsetReach = offsetReach;
        isBuffActive = false;

        owner.animator.ChangeAnimation(ANIM_BUFF_START, 0, true);
        currentCoroutine = StartCoroutine(BuffRoutine());
        owner.specialAttackCoroutine = currentCoroutine;

        owner.currentActionData = data;
        owner.GetPartocleManger().StartSpethal(owner.gameObject.transform.position.x);
    }

    private IEnumerator BuffRoutine()
    {
        //相殺を発生させる
        owner.Offset();

        yield return WaitForFrames(offsetContinueFrame);
        owner.animator.ChangeAnimation(ANIM_BUFF_HOLD, 0, true);

        //ホールドが指定フレームに達するまで待機
        yield return WaitForFrames(holdRequireFrame - offsetContinueFrame);

        owner.moveSpeedMultiplier = moveSpeedMultiplier;
        isBuffActive = true;
        owner.animator.ChangeAnimation(ANIM_BUFF_END, 0, true);
        owner.GetPartocleManger().PlaySpethalParticle(owner.gameObject.transform.position.x,owner.isFacingRight);

        owner.Recovery();
        yield return WaitForFrames(recoveryFrame);

        owner.Idle();

        //バフ終了まで待機
        yield return WaitForFrames(buffDurationFrame);

        owner.GetPartocleManger().EndSpethal();
        owner.moveSpeedMultiplier = DEFAULT_MOVE_SPEED_MULTIPLER;
        isBuffActive = false;
    }

    private IEnumerator RecoveryRoutine()
    {
        owner.Recovery();
        yield return WaitForFrames(recoveryFrame);

        owner.Idle();
    }

    public override void OnInputReleased()
    {
        if (!isBuffActive)
        {
            StopCoroutine(currentCoroutine);
            currentCoroutine = StartCoroutine(RecoveryRoutine());
            owner.specialAttackCoroutine = currentCoroutine;
        }
        else
        {
            Cancel();
        }
    }

    public override void Cancel()
    {
        if (isBuffActive) return;
        base.Cancel();
    }
}
