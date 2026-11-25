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

        owner.currentActionData = data;

        owner.ChangeAnimation(data.actionName,0,true);
    }

    public override void OnInputReleased()
    {
        //Cancel();
    }
}
