using UnityEngine;


public class ControllerSelectSceneController : MonoBehaviour
{

    private void Update()
    {
        if (GameInputManager.Instance.IsPressed(GameInputManager.InputType.NextScene))
        {
            SceneManager.Instance.SceneChenge("CharacterSelect");
        }
    }
}
