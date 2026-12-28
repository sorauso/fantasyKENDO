using System.Collections;
using UnityEngine;

public class CounterSpecialAttack : SpecialAttack
{
    [Header("カウンターの継続フレーム")]
    [SerializeField] private int counterContinueFrame = 10;
    [Header("相殺距離")]
    [SerializeField] private float offsetReach = 0.2f;
    [Header("失敗時の硬直フレーム")]
    [SerializeField] private int whiffRecoveryFrames = 20;

    //定数
    private const int COUNTER_OFFSET_LEVEL = 5;
    private const string ACTION_COUNTER = "COUNTER";

    public override void Execute()
    {
        CommandActionData data = new CommandActionData();
        data.Initialize();
        data.actionName = ACTION_COUNTER;
        data.actionStartFrame = counterContinueFrame;
        data.offsetLevel = COUNTER_OFFSET_LEVEL;
        data.offsetReach = offsetReach;
        data.recoveryFrame = whiffRecoveryFrames;
        owner.currentActionData = data;

        owner.GetPartocleManger().StartSpethal(owner.gameObject.transform.position.x);

        owner.animator.ChangeAnimation(data.actionName,0,true);
        currentCoroutine = StartCoroutine(CounterRoutine());
        owner.specialAttackCoroutine = currentCoroutine;
    }

    private IEnumerator CounterRoutine()
    {
        //相殺を発生させる
        owner.Offset();
        yield return WaitForFrames(counterContinueFrame);

        owner.Recovery();
        yield return WaitForFrames(whiffRecoveryFrames);

        owner.OnRecoveryEnd();

        owner.GetPartocleManger().EndSpethal();
    }

    public override void OnInputReleased()
    {
        //Cancel();
    }
}
