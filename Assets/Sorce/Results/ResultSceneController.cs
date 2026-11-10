using UnityEngine;

public class ResultSceneController : MonoBehaviour
{

    private void Update()
    {
        if (GameInputManager.Instance.IsPressed(GameInputManager.InputType.NextScene))
        {
            SceneManager.Instance.SceneChenge("Title");
        }
    }
}
