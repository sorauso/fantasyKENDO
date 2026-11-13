using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterSelectSceneController : MonoBehaviour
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
            //SceneManager.Instance.SceneChenge("fantasyKENDO");
        }
    }
}
