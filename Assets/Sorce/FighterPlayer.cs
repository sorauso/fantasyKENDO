using UnityEngine;
using UnityEngine.InputSystem;

public class FighterPlayer : MonoBehaviour
{
    [Header("移動パラメータ")]
    //移動速度
    [SerializeField] private float moveSpeed = 6.0f;
    //Z軸の位置
    [SerializeField] private float zPosition = 0.0f;
    //ステージ端の制限値
    [SerializeField] private float xLimit = 10.0f;

    //スティックの入力値を格納する変数
    private Vector2 moveInput;
    //相手の位置を取得するための参照
    private Transform opponent;
    //プレイヤーが右を向いているかどうかのフラグ
    private bool isFacingRight = true;

    public PlayerState currentState = PlayerState.INITIALIZE;
    private CommandButton commandBuffer = CommandButton.NONE;

    //プレイヤーの状態管理用の列挙型
    public enum PlayerState
    {
        INITIALIZE,
        IDLE,
        STARTUP,
        CLASH,
        ACTIVE,
        RECOVERY
    }

    //入力を管理用の列挙型
    public enum CommandButton
    {
        NONE,
        LIGHT_ATTACK,
        MEDIUM_ATTACK,
        HEAVY_ATTACK,
        SPECIAL_ATTACK,
        BodyTechnique,
        GUARD
    }

    private int counter = 0;

    //各ボタンが押された瞬間にのみ呼ばれるメソッド
    public void OnLightAttackInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            counter++;
            OnButtonInput(CommandButton.LIGHT_ATTACK);
            Debug.Log($"{gameObject.name} {counter}");
        }
    }
    public void OnMediumAttackInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            OnButtonInput(CommandButton.MEDIUM_ATTACK);
        }
    }
    public void OnHeavyAttackInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            OnButtonInput(CommandButton.HEAVY_ATTACK);
        }
    }
    public void OnSpecialAttackInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            OnButtonInput(CommandButton.SPECIAL_ATTACK);
        }
    }
    public void OnBodyTechniqueInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            OnButtonInput(CommandButton.BodyTechnique);
        }
    }
    public void OnGuardInput(InputAction.CallbackContext context)
    {
        OnButtonInput(CommandButton.GUARD);
    }

    void Start()
    {
        //フレームレートを一旦ここで60FPSに固定する
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }

    void Update()
    {
        Move();
    }

    //キャラクターの移動
    private void Move()
    {
        if (moveInput != Vector2.zero && currentState == PlayerState.INITIALIZE) currentState = PlayerState.IDLE;
        if (currentState != PlayerState.IDLE) return;
        
        //移動方向
        float moveDirection = (moveInput.x > 0) ? 1.0f : (moveInput.x < 0) ? -1.0f : 0.0f;
        float deltaX = moveDirection * moveSpeed * Time.deltaTime;

        //現在の位置から、新しい座標を計算
        Vector3 currentPos = transform.position;
        float newX = Mathf.Clamp(currentPos.x + deltaX, -xLimit, xLimit);

        transform.position = new Vector3(newX, currentPos.y, zPosition);
    }

    //スティックの入力を受け取る
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnButtonInput(CommandButton command)
    {
        switch(currentState)
        {
            case PlayerState.INITIALIZE:
                currentState = PlayerState.IDLE;
                break;
            case PlayerState.IDLE:
                ExecuteCommand(command);
                break;
            case PlayerState.STARTUP:
            case PlayerState.CLASH:
            case PlayerState.ACTIVE:
                break;
            case PlayerState.RECOVERY:
                //コマンドをバッファリングする
                commandBuffer = command;
                break;
        }
    }

    private void ExecuteCommand(CommandButton command)
    {
        //ここでコマンドを実行する処理を追加する
        switch(command)
        {
            case CommandButton.LIGHT_ATTACK:
                Debug.Log("Light Attack Executed");
                currentState = PlayerState.STARTUP;
                break;
            case CommandButton.MEDIUM_ATTACK:
                Debug.Log("Medium Attack Executed");
                currentState = PlayerState.STARTUP;
                break;
            case CommandButton.HEAVY_ATTACK:
                Debug.Log("Heavy Attack Executed");
                currentState = PlayerState.STARTUP;
                break;
            case CommandButton.SPECIAL_ATTACK:
                Debug.Log("Special Attack Executed");
                currentState = PlayerState.STARTUP;
                break;
            case CommandButton.BodyTechnique:
                Debug.Log("Body Technique Executed");
                currentState = PlayerState.STARTUP;
                break;
            case CommandButton.GUARD:
                Debug.Log("Guard Executed");
                currentState = PlayerState.STARTUP;
                break;
        }
    }

    private void OnRecoveryEnd()
    {
        if(commandBuffer != CommandButton.NONE)
        {
            ExecuteCommand(commandBuffer);
            commandBuffer = CommandButton.NONE;
        }
        currentState = PlayerState.IDLE;
    }

    private void Action()
    {

    }

    //相手の位置を設定する
    public void SetOpponent(Transform target)
    {
        opponent = target;
        Flip();
    }
    
    //相手の位置に応じてキャラクターの向きを変更
    private void Flip()
    {
        //相手の位置が自分の位置より右側にある場合は右向き、左側にある場合は左向き
        if (opponent != null)
        {
            Vector3 directionToOpponent = opponent.position - transform.position;
            if (directionToOpponent.x > 0)
            {
                transform.localScale = new Vector3(1, 1, 1); // 右向き
                isFacingRight = true;
            }
            else if (directionToOpponent.x < 0)
            {
                transform.localScale = new Vector3(-1, 1, 1); // 左向き
                isFacingRight = false;
            }
        }
    }
}
