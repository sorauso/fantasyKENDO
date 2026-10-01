using UnityEngine;
using static FighterPlayer;

[System.Serializable]
public struct CommandActionData
{
    public string actionName;
    public float offsetStartTime;
    public float actionStartTime;
    public float activeTime;
    public float recoveryTime;
    public float offsetReach;
    public float attackReach;
    public float offsetLevel;
    public float attackDamage;
}
