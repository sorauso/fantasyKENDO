using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Analytics.IAnalytic;

public class RoundStartController : MonoBehaviour
{
    [Header("1P / 2P �̃X�|�[���ʒu")]
    [SerializeField] private Vector3 player1SpawnPos = new Vector3(-3.0f, 0.0f, 0.0f);
    [SerializeField] private Vector3 player2SpawnPos = new Vector3(3.0f, 0.0f, 0.0f);
    [SerializeField] private PlayerUI playerUi;
    [SerializeField] private CameraManager camera;

    [SerializeField] private GameObject player1Prefab;
    [SerializeField] private GameObject player2Prefab;

    [SerializeField] private GameObject[] playerPrefabs;

    private GameObject p1;
    private GameObject p2;

    public void Start()
    {
        if (GameDataManager.Instance.player01 == null)
        {
            Debug.LogError("player01Controller Is null");
            return;
            
        }
        if (GameDataManager.Instance.player02 == null)
        {
            Debug.LogError("player02Controller Is null");
            return;
        }
        if(GameDataManager.Instance.player01Character > playerPrefabs.Length)
        {
            return;
        }
        if (GameDataManager.Instance.player02Character > playerPrefabs.Length)
        {
            return;
        }

        PlayerInput player01 = PlayerInput.Instantiate(
             prefab: playerPrefabs[GameDataManager.Instance.player01Character],
             playerIndex: 0,
             pairWithDevice: GameDataManager.Instance.player01.device
        );

        PlayerInput player02 = PlayerInput.Instantiate(
            prefab: playerPrefabs[GameDataManager.Instance.player02Character],
            playerIndex: 1,
            pairWithDevice: GameDataManager.Instance.player02.device
        );

        p1 = player01.gameObject;
        p1.name = "Player1";
        p1.transform.position = player1SpawnPos;
        p1.transform.rotation = Quaternion.Euler(0, 180, 0); // Y軸を180度回転させる

        player01.SwitchCurrentActionMap("Player1");
        Debug.Log($"[1P ��������]�f�o�C�X: {player01.currentControlScheme}");

        p2 = player02.gameObject;
        p2.name = "Player2";
        p2.transform.position = player2SpawnPos;
        p2.transform.rotation = Quaternion.Euler(0, 0, 0); // Y軸を0度回転させる

        player02.SwitchCurrentActionMap("Player2");
        Debug.Log($"[2P ��������]�f�o�C�X: {player02.currentControlScheme}");

        SetupOpponent();
    }

    private void SetupOpponent()
    {
        var p1Fighter = p1.GetComponent<FighterPlayer>();
        var p2Fighter = p2.GetComponent<FighterPlayer>();

        if (p1Fighter != null && p2Fighter != null)
        {
            p1Fighter.SetOpponent(p2.transform);
            p2Fighter.SetOpponent(p1.transform);

            playerUi.AddPlayer(p1Fighter, p2Fighter);
            camera.AddPlayer(p1Fighter, p2Fighter);
        }
    }
}
