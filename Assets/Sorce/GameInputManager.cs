using UnityEngine;
using UnityEngine.InputSystem;

public class GameInputManager : MonoBehaviour
{
    public static GameInputManager Instance { get; private set; }


    [SerializeField] private InputAction buttons;

    public bool test = false;

    public enum InputType
    {
        NextScene
    }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        // Enterキーを割り当てたボタンを作成
        buttons = new InputAction(
            type: InputActionType.Button,
            binding: "<Keyboard>/enter"
        );
    }
    private void Update()
    {
        IsPressed(InputType.NextScene);
    }

    public bool IsPressed(InputType inputType)
    {
        if(inputType != InputType.NextScene)
        {
           // return false;
        }
        if (buttons.WasPressedThisFrame())
        {
            test = true;
            return true;
        }
        test = false;
        return false;
    }
}
