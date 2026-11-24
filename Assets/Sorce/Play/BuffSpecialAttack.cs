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

    private bool isBuffActive = false;

    public override void Execute()
    {
        CommandActionData data = new CommandActionData();
        data.Initialize();
        data.actionName = "Buff";
        data.actionStartFrame = offsetContinueFrame;
        data.offsetLevel = 4;
        data.offsetReach = offsetReach;
        data.recoveryFrame = recoveryFrame + holdRequireFrame;

        owner.currentActionData = data;
        isBuffActive = false;

        currentCoroutine = StartCoroutine(BuffRoutine());
    }

    private IEnumerator BuffRoutine()
    {
        //ホールドが指定フレームに達するまで待機
        yield return WaitForFrames(holdRequireFrame);

        owner.moveSpeedMultiplier = moveSpeedMultiplier;
        isBuffActive = true;

        //バフ終了まで待機
        yield return WaitForFrames(buffDurationFrame);

        owner.moveSpeedMultiplier = 1.0f;
        isBuffActive = false;
    }

    public override void OnInputReleased()
    {
        if(isBuffActive)
        {
            owner.currentActionData.recoveryFrame = recoveryFrame;
            return;
        }
        else
        {
            Cancel();
        }
    }
}
