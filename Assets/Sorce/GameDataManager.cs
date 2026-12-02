using UnityEngine;
using UnityEngine.InputSystem;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance { get; private set; }

    public class PlayerDeviceData
    {
        public int playerIndex;
        public InputDevice device;
    }
    public PlayerDeviceData player01 { get; private set; }
    public PlayerDeviceData player02 { get; private set; }

    // プレイヤーごとの勝利ラウンド数
    public int player01Wins { get; private set; } = 0;
    public int player02Wins { get; private set; } = 0;

    // 現在のラウンド数
    public int currentRound { get; private set; } = 1;

    //キャラクターの保存
    public GameObject player01Character { get; private set; }
    public GameObject player02Character { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Initialize()
    {
        player01Wins = 0;
        player02Wins = 0;
        currentRound = 1;
    }
    public void ResetController()
    {
        player01 = null;
        player02 = null;
    }

    public void AddController(PlayerDeviceData p1, PlayerDeviceData p2)
    {
        player01 = p1;
        player02 = p2;
    }

    public void CetCharacter(GameObject p1, GameObject p2)
    {
        player01Character = p1;
        player02Character = p2;
    }

    public void AddRound()
    {
        currentRound++;
    }
    public void AddRoundWin(int playerIndex)
    {
        switch (playerIndex)
        {
        case 0:
            player01Wins++;
            break;

        case 1:
            player02Wins++;
            break;
        }
    }
}
