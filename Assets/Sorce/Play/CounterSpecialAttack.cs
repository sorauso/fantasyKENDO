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
        data.offsetLevel = 5;
        data.offsetReach = offsetReach;
        data.recoveryFrame = whiffRecoveryFrames;

        owner.GetPartocleManger().StartSpethal(owner.gameObject.transform.position.x);

        owner.animator.ChangeAnimation(data.actionName,0,true);
        currentCoroutine = StartCoroutine(CounterRoutine());
        owner.specialAttackCoroutine = currentCoroutine;

        owner.currentActionData = data;

       
       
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
