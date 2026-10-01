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
    private CommandActionData currentActionData;

    //プレイヤーの状態管理用の列挙型
    public enum PlayerState
    {
        INITIALIZE,
        IDLE,
        STARTUP,
        OFFSET,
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
        BODY_TECHNIQUE,
        GUARD
    }

    //コマンドのアクションを管理する列挙型
    public enum CommandAction
    {
        NONE,
        LIGHT_ATTACK,
        LIGHT_FRONT_ATTACK,
        MEDIUM_ATTACK,
        MEDIUM_FRONT_ATTACK,
        HEAVY_ATTACK,
        HEAVY_FRONT_ATTACK,
        SPECIAL_ATTACK,
        THROW,
        COUNTER,
        GUARD
    }

    //各ボタンが押された瞬間にのみ呼ばれるメソッド
    public void OnLightAttackInput(InputAction.CallbackContext context)
    {
        if (context.started)OnButtonInput(CommandButton.LIGHT_ATTACK);
    }
    public void OnMediumAttackInput(InputAction.CallbackContext context)
    {
        if (context.started) OnButtonInput(CommandButton.MEDIUM_ATTACK);
    }
    public void OnHeavyAttackInput(InputAction.CallbackContext context)
    {
        if (context.started) OnButtonInput(CommandButton.HEAVY_ATTACK);
    }
    public void OnSpecialAttackInput(InputAction.CallbackContext context)
    {
        if (context.started) OnButtonInput(CommandButton.SPECIAL_ATTACK);
    }
    public void OnBodyTechniqueInput(InputAction.CallbackContext context)
    {
        if (context.started) OnButtonInput(CommandButton.BODY_TECHNIQUE);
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

        ActionDataLoader.GetActionData("NONE", out currentActionData);
    }

    void Update()
    {
        Move();
    }

    //キャラクターの移動
    private void Move()
    {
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
        if(command == CommandButton.NONE) return;
        if (command == CommandButton.GUARD)
        {
            //ガードは常に実行する
            ExecuteCommand(command);
            return;
        }

        switch (currentState)
        {
            case PlayerState.INITIALIZE:
                currentState = PlayerState.IDLE;
                break;
            case PlayerState.IDLE:
                ExecuteCommand(command);
                break;
            case PlayerState.STARTUP:
            case PlayerState.OFFSET:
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
        bool isFrontInput = (moveInput.x > 0 && isFacingRight) || (moveInput.x < 0 && !isFacingRight);
        //ここでコマンドを実行する処理を追加する
        switch (command)
        {
            case CommandButton.LIGHT_ATTACK:
                if(isFrontInput)ActionDataLoader.GetActionData("LIGHT_FRONT_ATTACK", out currentActionData);
                else ActionDataLoader.GetActionData("LIGHT_ATTACK", out currentActionData);
                break;
            case CommandButton.MEDIUM_ATTACK:
                if (isFrontInput) ActionDataLoader.GetActionData("MEDIUM_FRONT_ATTACK", out currentActionData);
                else ActionDataLoader.GetActionData("MEDIUM_ATTACK", out currentActionData);
                break;
            case CommandButton.HEAVY_ATTACK:
                if (isFrontInput) ActionDataLoader.GetActionData("HEAVY_FRONT_ATTACK", out currentActionData);
                else ActionDataLoader.GetActionData("HEAVY_ATTACK", out currentActionData);
                break;
            case CommandButton.SPECIAL_ATTACK:
                ActionDataLoader.GetActionData("SPECIAL_ATTACK", out currentActionData);
                break;
            case CommandButton.BODY_TECHNIQUE:
                if (isFrontInput) ActionDataLoader.GetActionData("COUNTER", out currentActionData);
                else ActionDataLoader.GetActionData("THROW", out currentActionData);
                break;
            case CommandButton.GUARD:
                ActionDataLoader.GetActionData("GUARD", out currentActionData);
                currentState = PlayerState.ACTIVE;
                return;
        }
        currentState = PlayerState.STARTUP;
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
