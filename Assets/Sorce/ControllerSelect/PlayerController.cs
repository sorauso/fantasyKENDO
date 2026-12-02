using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private const int CHARACTER_MAX = 2;
    private const int STICK_INPUT_DELAYDE_TIME = 20;

    public int currentPlayerCharacter = 0;
    private Vector2 moveInput;
    private bool isStickInputDelayed = false;
    private int stickIInputDelayedCounter = 0;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float moveDirection = (moveInput.x > 0) ? 1.0f : (moveInput.x < 0) ? -1.0f : 0.0f;

        if (isStickInputDelayed) { return; }
        else
        {

        }

        if(moveDirection > 0)
        {
            currentPlayerCharacter ++;
            isStickInputDelayed = true;
        }
        else if(moveDirection < 0)
        {
            currentPlayerCharacter --;
            isStickInputDelayed = true;
        }

        if(currentPlayerCharacter < 0)
        {
            currentPlayerCharacter = CHARACTER_MAX;
        }
        else if(currentPlayerCharacter > CHARACTER_MAX)
        {
            currentPlayerCharacter = 0;
        }

    }

    public void OnLightAttackInput(InputAction.CallbackContext context)
    {
        
    }
    public void OnMediumAttackInput(InputAction.CallbackContext context)
    {
      
    }
    public void OnHeavyAttackInput(InputAction.CallbackContext context)
    {
       
    }
    public void OnSpecialAttackInput(InputAction.CallbackContext context)
    {
       
    }
    public void OnGuardInput(InputAction.CallbackContext context)
    {
        
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
}
