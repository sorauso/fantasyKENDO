using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterSelectSceneController : MonoBehaviour
{
    [SerializeField] private GameObject player1Prefab;
    [SerializeField] private GameObject player2Prefab;
    [SerializeField] private CharacterSelectPlaceholderUI ui;

    private GameObject p1;
    private GameObject p2;

    public void Start()
    {
        SceneManager.Instance.SceneChenge("fantasyKENDO");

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

        PlayerInput player01 = PlayerInput.Instantiate(
             prefab: player1Prefab,
             playerIndex: 0,
             controlScheme: "Player1",
             pairWithDevice: GameDataManager.Instance.player01.device
        );

        PlayerInput player02 = PlayerInput.Instantiate(
            prefab: player2Prefab,
            playerIndex: 1,
            controlScheme: "Player2",
            pairWithDevice: GameDataManager.Instance.player02.device
        );

        p1 = player01.gameObject;
        p1.name = "Player1";

        player01.SwitchCurrentActionMap("Player1");
        Debug.Log($"[1P ��������]�f�o�C�X: {player01.currentControlScheme}");

        p2 = player02.gameObject;
        p2.name = "Player2";

        player02.SwitchCurrentActionMap("Player2");
        Debug.Log($"[2P ��������]�f�o�C�X: {player02.currentControlScheme}");

        SetupOpponent();
    }

    private void SetupOpponent()
    {
        var p1Fighter = p1.GetComponent<PlayerController>();
        var p2Fighter = p2.GetComponent<PlayerController>();

        if (p1Fighter != null && p2Fighter != null)
        {
            ui.SetContllore(p1Fighter,p2Fighter);
        }
    }
}
