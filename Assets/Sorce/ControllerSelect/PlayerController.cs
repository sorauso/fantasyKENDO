using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private const int CHARACTER_MAX = 3;
    private const float STICK_INPUT_DELAYDE_TIME = 1.0f;

    public int currentPlayerCharacter { get; private set; } = 0;
    public bool isSelected { get; private set; } = false;
    public bool ismove { get; private set; } = false;
    private Vector2 moveInput;
    private bool isStickInputDelayed = false;
    private float stickIInputDelayedCounter = 0;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float moveDirection = (moveInput.x > 0) ? 1.0f : (moveInput.x < 0) ? -1.0f : 0.0f;
        if(moveDirection == 0)
        {
            isStickInputDelayed = false;
        }

        if (isStickInputDelayed) 
        {
            if (!ismove)
            {
                ismove = true;
            }
            stickIInputDelayedCounter+=Time.deltaTime;
            if (stickIInputDelayedCounter > STICK_INPUT_DELAYDE_TIME)
            {
                isStickInputDelayed = false;
            }
            return; 
        }
        stickIInputDelayedCounter = 0;
        ismove = false;

        if(isSelected)
        {
            return;
        }

        if (moveDirection > 0)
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
            currentPlayerCharacter = CHARACTER_MAX - 1;
        }
        else if(currentPlayerCharacter >= CHARACTER_MAX)
        {
            currentPlayerCharacter = 0;
        }

    }

    public void OnLightAttackInput(InputAction.CallbackContext context)
    {
        if (!isSelected)
        {
            isSelected = true;
        }
        else
        {
            isSelected = false;
        }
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
