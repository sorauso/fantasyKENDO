using UnityEngine;
using UnityEngine.InputSystem;


public class ControllerSelectSceneController : MonoBehaviour
{
    [SerializeField] private InputActionReference action;

    private void Start()
    {
        action.action.Enable();
    }

    private void Update()
    {

        if (action.action.WasPressedThisFrame())
        {
            //SceneManager.Instance.SceneChenge("CharacterSelect");
        }
    }
}
