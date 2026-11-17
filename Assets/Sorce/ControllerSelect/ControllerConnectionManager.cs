using UnityEngine;
using UnityEngine.InputSystem;
using static GameDataManager;

public class ControllerConnectionManager : MonoBehaviour
{
    [SerializeField] private GameObject controller_01;
    [SerializeField] private GameObject controller_02;

    [SerializeField] private PlayerInput player01;
    [SerializeField] private PlayerInput player02;

    

    private void Start()
    {
        GameDataManager.Instance.ResetController();
        controller_01.SetActive (false);
        controller_02.SetActive(false);
    }
    public void OnPlayerJoined(PlayerInput playerInput)
    {
        //1P�̏ꍇ
        if (playerInput.playerIndex == 0)
        {
            player01 = playerInput;
            controller_01.SetActive(true);
        }

        //2P�̏ꍇ
        else if (playerInput.playerIndex == 1)
        {
            player02 = playerInput;
            controller_02.SetActive(true);

            PlayerDeviceData data01 = new PlayerDeviceData();

            data01.playerIndex = player01.playerIndex;
            data01.device = player01.devices[0];

            PlayerDeviceData data02 = new PlayerDeviceData();

            data02.playerIndex = player02.playerIndex;
            data02.device = player02.devices[0];

            GameDataManager.Instance.AddController(data01, data02);
            SceneManager.Instance.SceneChenge("CharacterSelect");
        }
    }
}
