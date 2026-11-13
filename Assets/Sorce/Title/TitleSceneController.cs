using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.InputSystem;


public class TitleSceneController : MonoBehaviour
{
    [SerializeField] private InputActionReference action;

    private void Start()
    {
        SceneManager.Instance.Initialize();
        GameDataManager.Instance.Initialize();
        action.action.Enable();
    }

    private void Update()
    {
       
        if (action.action.WasPressedThisFrame())
        {
            //SceneManager.Instance.SceneChenge("ControllerSelect");
        }
    }
}
