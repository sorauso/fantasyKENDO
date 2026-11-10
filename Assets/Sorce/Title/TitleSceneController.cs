using UnityEngine;


public class TitleSceneController : MonoBehaviour
{
   

    private void Start()
    {
        SceneManager.Instance.Initialize();
        GameDataManager.Instance.Initialize();
    }

    private void Update()
    {
        if (GameInputManager.Instance.IsPressed(GameInputManager.InputType.NextScene))
        {
            SceneManager.Instance.SceneChenge("ControllerSelect");
        }
    }
}
