using UnityEngine;
using static FighterPlayer;

[System.Serializable]
public struct CommandActionData
{
    public string actionName;
    public int offsetStartFrame;
    public int actionStartFrame;
    public int activeFrame;
    public int recoveryFrame;
    public float offsetReach;
    public float attackReach;
    public float offsetLevel;
    public float attackDamage;
    public float parryRange;

    public void Initialize()
    {
        actionName = "";
        offsetStartFrame = 1;
        actionStartFrame = 1;
        activeFrame = 1;
        recoveryFrame = 1;
        offsetReach = 0.0f;
        attackReach = 0.0f;
        offsetLevel = 0;
        attackDamage = 0;
        parryRange = 0.0f;
    }

    public CommandActionData Copy()
    {
        CommandActionData copy = this;
        return copy;
    }
}
