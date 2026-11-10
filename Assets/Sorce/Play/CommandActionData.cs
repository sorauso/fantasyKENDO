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
}
