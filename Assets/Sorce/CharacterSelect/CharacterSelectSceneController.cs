using UnityEngine;

public class CharacterSelectSceneController : MonoBehaviour
{

    private void Update()
    {
        if (GameInputManager.Instance.IsPressed(GameInputManager.InputType.NextScene))
        {
            SceneManager.Instance.SceneChenge("fantasyKENDO");
        }
    }
}
