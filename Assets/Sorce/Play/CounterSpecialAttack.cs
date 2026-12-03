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

    public override void Execute()
    {
        CommandActionData data = new CommandActionData();
        data.Initialize();
        data.actionName = "COUNTER";
        data.actionStartFrame = counterContinueFrame;
        data.offsetLevel = 4;
        data.offsetReach = offsetReach;
        data.recoveryFrame = whiffRecoveryFrames;

        owner.ChangeAnimation(data.actionName,0,true);
        currentCoroutine = StartCoroutine(CounterRoutine());
        owner.specialAttackCoroutine = currentCoroutine;

        owner.currentActionData = data;

       owner.GetPartocleManger().StartSpethal(owner.gameObject.transform.position.x);
    }

    private IEnumerator CounterRoutine()
    {

        //相殺を発生させる
        owner.Offset();
        yield return WaitForFrames(counterContinueFrame);

        owner.Recovery();
        yield return WaitForFrames(whiffRecoveryFrames);

        owner.GetPartocleManger().EndSpethal();
        owner.OnRecoveryEnd();
    }

    public override void OnInputReleased()
    {
        //Cancel();
    }
}
