using System;
using UnityEngine;

public class PlayerGuardSystem
{
    //定数
    private const string ANIM_GUARD_START = "GUARD_START";
    private const string ANIM_GUARD_HOLD = "GUARD_HOLD";
    private const string ANIM_GUARD_END = "GUARD_END";
    private const string ACTION_GUARD = "GUARD";

    //プレイヤー
    private readonly FighterPlayer owner;
    private readonly float startCost;
    private readonly float costPerSecond;

    public bool isGuarding {  get; private set; }

    public PlayerGuardSystem(FighterPlayer _owner,float _startCost,float _costPerSecond)
    {
        owner = _owner;
        startCost = _startCost;
        costPerSecond = _costPerSecond;
    }

    /// <summary>
    /// ガードを開始
    /// </summary>
    /// <returns>ガードを開始出来たらtrueを返す</returns>
    public bool TryStart()
    {
        if (isGuarding) return false;
        if (owner == null) return false;
        if (!owner.TryConsumeGage(startCost)) return false;

        isGuarding = true;
        owner.EnterGuardState(ACTION_GUARD);
        owner.PlayAnimation(ANIM_GUARD_START);
        owner.StartGuardEffect();
        return true;
    }

    /// <summary>
    /// ガードのアップデート
    /// </summary>
    public void Update()
    {
        if (!isGuarding) return;
        if (owner == null) return;

        owner.PlayAnimation(ANIM_GUARD_HOLD);

        if (!owner.ConsumeGageOverTime(costPerSecond * Time.deltaTime))
        {
            End();
        }
    }

    /// <summary>
    /// ガードの終了処理
    /// </summary>
    public void End()
    {
        if (!isGuarding) return;
        if(owner == null) return;

        isGuarding = false;
        owner.ExitGuardState();
        owner.PlayAnimation(ANIM_GUARD_END);
        owner.EndGuardEffect();
        owner.StartGuardRecovery(ACTION_GUARD);
    }
}
