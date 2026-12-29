using System.Collections;
using System.Collections.Specialized;

//using Unity.VisualScripting;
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

    [Header("パラメータの初期値")]
    [SerializeField] private int MAX_HP = 3;
    [SerializeField] private float MAX_GAGE = 100;

    [Header("ガードのゲージ消費量(発動時)")]
    [SerializeField] private float guardGageConsumptionOnStart = 5.0f;
    [Header("ガードのゲージ消費量 / 秒")]
    [SerializeField] private float guardGageConsumptionPerSecond = 1.0f;

    [Header("特殊技のゲージ消費量")]
    [SerializeField] private float specialAttackConsumption = 10.0f;

    [Header("プレイヤー同士の距離が近い場合の判定")]
    [SerializeField] private float pushbackDistance = 1.0f;

    [Header("コライダー")]
    [SerializeField] private BoxCollider2D hitBox;
    [SerializeField] private BoxCollider2D hurtBox;

    [Header("アニメーション設定")]
    [SerializeField] private PlayerAnimator playerAnimator;
    public PlayerAnimator animator { get { return playerAnimator; } }

        [Header("モーションブレンドの偏移時間（秒）")]
    [SerializeField] private float brendTime;

    [Header("エフェクト管理用クラス")]
    [SerializeField] private PartocleManger partocleManger;
    public PartocleManger GetPartocleManger() { return partocleManger; }

    [Header("コマンドデータのローダー")]
    [SerializeField] private ActionDataLoader actionDataLoader;
    public ActionDataLoader loader { get { return actionDataLoader; } }

    // 定数
    private const int TARGET_FRAME = 60;
    private const float HALF_OFFSET_PUSHBACK_SCALE = 0.5f;
    private const float FACING_RIGHT_Y_ANGLE = 180.0f;
    private const float FACING_LEFT_Y_ANGLE = 0.0f;
    private const int OFFSET_LEVEL_LIGHT_FRONT = -1;
    private const int OFFSET_LEVEL_GUARD = 4;

    private const string ANIM_IDLE = "IDLE";
    private const string ANIM_WALK = "WALK";
    private const string ANIM_HIT = "HIT";
    private const string ANIM_GUARD_START = "GUARD_START";
    private const string ANIM_GUARD_HOLD = "GUARD_HOLD";
    private const string ANIM_GUARD_END = "GUARD_END";

    private const string ACTION_LIGHT_FRONT_ATTACK = "LIGHT_FRONT_ATTACK";
    private const string ACTION_LIGHT_ATTACK = "LIGHT_ATTACK";
    private const string ACTION_MEDIUM_FRONT_ATTACK = "MEDIUM_FRONT_ATTACK";
    private const string ACTION_MEDIUM_ATTACK = "MEDIUM_ATTACK";
    private const string ACTION_HEAVY_ATTACK = "HEAVY_ATTACK";
    private const string ACTION_GUARD = "GUARD";
    private const string ACTION_LOSE_OFFSET = "LOSE_OFFSET";
    private const string ACTION_HALF_OFFSET = "HALF_OFFSET";

    //スティックの入力値を格納する変数
    private Vector2 moveInput;
    //相手の位置を取得するための参照
    private Transform opponent;
    //プレイヤーが右を向いているかどうかのフラグ
    public bool isFacingRight { get; private set; } = true;

    //プレイヤーの状態を管理する変数
    private PlayerState currentState = PlayerState.IDLE;
    private CommandButton commandBuffer = CommandButton.NONE;
    private float stickXBuffer = 0.0f;
    public CommandActionData currentActionData;
    private SpecialAttack specialAttack;
    public float moveSpeedMultiplier = 1.0f;

    //プレイヤーのHP
    public int currentHP { get; private set; }
    public float currentGage { get; private set; }

    //ガード中かどうかのフラグ
    private bool isGuarding = false;
    //攻撃かどうかのフラグ
    public bool isAttacking { get; private set; }

    //アクションを管理するコルーチン
    private Coroutine currentActionCoroutine = null;
    //特殊技を管理するコルーチン
    public Coroutine specialAttackCoroutine = null;

    private Vector3 pendingPosition;

    const float CLASH_PUSHBACK_DURATION = 0.1f;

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
        GUARD,
        LOSE_OFFSET,
        HALF_OFFSET
    }


    /// <summary>
    /// 相殺による移動処理
    /// </summary>
    public IEnumerator OffsetMove(float target,float duration)
    {
        float timer = 0.0f;

        float start = transform.position.x;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float t = timer / duration;

            float ret = Mathf.Lerp(start, target, t);
            Vector3 pos = new Vector3(ret, transform.position.y, transform.position.z);
            transform.position = pos;

            pendingPosition = transform.position;

            yield return null;
        }
    }

    //各ボタンが押された瞬間にのみ呼ばれるメソッド
    public void OnLightAttackInput(InputAction.CallbackContext context)
    {
        if (context.started) OnButtonInput(CommandButton.LIGHT_ATTACK);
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
        if (context.canceled)
        {
            specialAttack.OnInputReleased();
            Debug.Log("特殊技終了");
            return;
        }
        if (context.started)
        {
            StartSpecialAttack();
        }
    }
    public void OnGuardInput(InputAction.CallbackContext context)
    {
        if (context.canceled)
        {
            EndGuard();
            return;
        }
        ExecuteCommand(CommandButton.GUARD, moveInput.x);
    }
    //スティックの入力を受け取る
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }


    void Start()
    {
        //フレームレートを一旦ここで60FPSに固定する
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = TARGET_FRAME;

        //ActionDataLoader.GetActionData("NONE", out currentActionData);
        currentActionCoroutine = null;
        specialAttackCoroutine = null;

        currentHP = MAX_HP;
        currentGage = MAX_GAGE;

        isAttacking = false;

        if (hitBox != null) hitBox.enabled = false;
        if (hurtBox != null) hurtBox.enabled = true;

        if (playerAnimator == null) playerAnimator = GetComponent<PlayerAnimator>();

        pendingPosition = transform.position;

        partocleManger.EndGuard();
        partocleManger.EndSpethal();

        if (specialAttack == null) specialAttack = GetComponent<SpecialAttack>();

        if (specialAttack != null)
        {
            specialAttack.Setup(this);
        }

        if (animator != null) animator.ChangeAnimation(ANIM_IDLE, brendTime);
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
    }

    void Update()
    {
        if (HitStopManager.Instance.IsStopping) return;

        transform.position = pendingPosition;

        UpdateGuard();
        Move();

        Pushback();
    }

    //キャラクターの移動
    private void Move()
    {
        if (currentState != PlayerState.IDLE) return;

        if (UIAnimation.Instance.AnimeState == UIAnimation.AnimationState.Playing) return;

        //移動方向
        float moveDirection = (moveInput.x > 0) ? 1.0f : (moveInput.x < 0) ? -1.0f : 0.0f;
        if (moveDirection == 0.0f)
        {
            if (animator != null) animator.ChangeAnimation(ANIM_IDLE, brendTime);
        }
        else
        {
            if (animator != null) animator.ChangeAnimation(ANIM_WALK, brendTime);
        }
        float deltaX = moveDirection * moveSpeed * moveSpeedMultiplier * Time.deltaTime;

        //現在の位置から、新しい座標を計算
        Vector3 currentPos = transform.position;
        float newX = Mathf.Clamp(currentPos.x + deltaX, -xLimit, xLimit);

        pendingPosition = new Vector3(newX, currentPos.y, zPosition);
    }

    //押し戻しの処理
    private void Pushback()
    {
        if (opponent == null) return;

        //プレイヤー同士の距離を計算
        float distanceX = opponent.position.x - transform.position.x;

        if (Mathf.Abs(distanceX) < pushbackDistance)
        {
            //どのくらいめり込んでいるか
            float overlap = pushbackDistance - Mathf.Abs(distanceX);
            //押し戻す方向を決定
            float direction = (distanceX > 0) ? -1.0f : 1.0f;

            //押し戻す位置を計算
            Vector3 pos = transform.position;
            pos.x += direction * overlap;
            pos.x = Mathf.Clamp(pos.x, -xLimit, xLimit);
            pendingPosition = pos;
        }
    }

    //ボタン入力を受け取る
    private void OnButtonInput(CommandButton command)
    {
        if (command == CommandButton.NONE) return;

        if (UIAnimation.Instance.AnimeState == UIAnimation.AnimationState.Playing) return;

        switch (currentState)
        {
            case PlayerState.INITIALIZE:
                currentState = PlayerState.IDLE;
                break;
            case PlayerState.IDLE:
                ExecuteCommand(command, moveInput.x);
                break;
            case PlayerState.STARTUP:
            case PlayerState.OFFSET:
            case PlayerState.ACTIVE:
                break;
            case PlayerState.RECOVERY:
                //コマンドをバッファリングする
                commandBuffer = command;
                stickXBuffer = moveInput.x;
                break;
        }
    }

    /// <summary>
    /// ダメージを受ける
    /// </summary>
    /// <param name="data">相手のコマンドデータ</param>
    public void TakeDamage(CommandActionData data)
    {
        if (currentHP == 0) return;

        currentHP -= (int)data.attackDamage;
        if (currentHP < 0) currentHP = 0;

        StopCurrentActionCoroutine();
        float distance = 0.0f;
        isAttacking = false;

        //相手の方が強い吹き飛ばし
        distance = data.parryRange;
        ExecuteCommand(CommandButton.LOSE_OFFSET, 0.0f);
        if (animator != null) animator.ChangeAnimation(ANIM_HIT, brendTime);

        //後ろに吹き飛ばす
        ApplyKnockback(distance);
    }

    /// <summary>
    /// 相殺時の吹き飛ばし
    /// </summary>
    /// <param name="data">相手のコマンドデータ</param>
    public void OnParried(CommandActionData data)
    {
        StopCurrentActionCoroutine();
        float distance = 0.0f;
        isAttacking = false;

        float otherOffsetLevel = data.offsetLevel;
        float parryRange = data.parryRange;

        if (isGuarding)
        {
            if (otherOffsetLevel == OFFSET_LEVEL_LIGHT_FRONT)
            {
                //相手の方が強い吹き飛ばし
                distance = parryRange;
                EndGuard();
                ExecuteCommand(CommandButton.LOSE_OFFSET, 0.0f);

                Debug.Log("ガード vs 前弱");
            }
            else if (otherOffsetLevel == OFFSET_LEVEL_GUARD)
            {
                Debug.Log("ガード vs ガード");
            }
            else
            {
                distance = 0.5f;
                EndGuard();
                ExecuteCommand(CommandButton.HALF_OFFSET, 0.0f);

                Debug.Log("ガード vs その他");
            }
        }
        else if (currentActionData.actionName == "LIGHT_FRONT_ATTACK")
        {
            if (otherOffsetLevel != OFFSET_LEVEL_GUARD)
            {
                //相手の方が強い吹き飛ばし
                distance = parryRange;
                ExecuteCommand(CommandButton.LOSE_OFFSET, 0.0f);

                Debug.Log("前弱 vs その他");
            }
            else
            {
                ResolveParryWin(false, "前弱 vs ガード");
                return;
            }
        }
        else
        {
            //ここで一定距離吹き飛ばす処理
            if (otherOffsetLevel == currentActionData.offsetLevel || otherOffsetLevel == OFFSET_LEVEL_GUARD)
            {
                distance = parryRange * HALF_OFFSET_PUSHBACK_SCALE;
                ExecuteCommand(CommandButton.HALF_OFFSET, 0.0f);

                Debug.Log("vs その他 互角");
            }
            else if(otherOffsetLevel == OFFSET_LEVEL_GUARD)
            {
                distance = 0.5f;
                ExecuteCommand(CommandButton.HALF_OFFSET, 0.0f);

                Debug.Log("その他 vs ガード");
            }
            else if (otherOffsetLevel > currentActionData.offsetLevel)
            {
                //相手の方が強い吹き飛ばし
                distance = parryRange;
                ExecuteCommand(CommandButton.LOSE_OFFSET, 0.0f);

                Debug.Log("vs その他 負け");
            }
            else
            {
                ResolveParryWin(false, "vs その他 勝ち");
                return;
            }
        }

        //後ろに吹き飛ばす
        ApplyKnockback(distance);
    }

    //相殺有利時の
    private void ResolveParryWin(bool endGuard, string logMessage)
    {
        Idle();
        if (endGuard) EndGuard();
        Debug.Log(logMessage);
    }

    //吹き飛ばし処理
    private void ApplyKnockback(float distance)
    {
        if (distance <= 0.0f) return;

        float direction = isFacingRight ? -1.0f : 1.0f;
        float targetX = Mathf.Clamp(transform.position.x + direction * distance, -xLimit, xLimit);
        StartCoroutine(OffsetMove(targetX, CLASH_PUSHBACK_DURATION));
    }

    //コマンドに応じてアクションを実行する
    private void ExecuteCommand(CommandButton command, float stickInputX)
    {
        bool isFrontInput = (stickInputX > 0 && isFacingRight) || (stickInputX < 0 && !isFacingRight);
        //コマンドに応じてアクションデータを取得する
        switch (command)
        {
            case CommandButton.LIGHT_ATTACK:
                if (isFrontInput) LoadAndPlayAction(ACTION_LIGHT_FRONT_ATTACK);
                else LoadAndPlayAction(ACTION_LIGHT_ATTACK);
                break;
            case CommandButton.MEDIUM_ATTACK:
                if (isFrontInput) LoadAndPlayAction(ACTION_MEDIUM_FRONT_ATTACK);
                else LoadAndPlayAction(ACTION_MEDIUM_ATTACK);
                break;
            case CommandButton.HEAVY_ATTACK:
                LoadAndPlayAction(ACTION_HEAVY_ATTACK);
                break;
            case CommandButton.GUARD:
                LoadAndPlayAction(ACTION_GUARD, false);
                StartGuard();
                return;
            case CommandButton.LOSE_OFFSET:
                LoadAndPlayAction(ACTION_LOSE_OFFSET);
                break;
            case CommandButton.HALF_OFFSET:
                LoadAndPlayAction(ACTION_HALF_OFFSET);
                break;
        }

        //現在のアクションが実行中であれば停止
        StopCurrentActionCoroutine();
        //アクションを実行するコルーチンを開始
        currentActionCoroutine = StartCoroutine(ActionRoutine());
    }

    //データ取得+アニメの再生
    private void LoadAndPlayAction(string actionName,bool resetAnim = true)
    {
        loader.GetActionData(actionName, out currentActionData);
        if(animator != null)
        {
            animator.ChangeAnimation(currentActionData.actionName, brendTime, resetAnim);
        }
    }

    //アクションの各フェーズを管理するコルーチン
    private IEnumerator ActionRoutine()
    {
        //コマンドの入力状態にする
        Startup();
        yield return RunActionPhase(currentActionData.offsetStartFrame,null);

        yield return RunActionPhase(currentActionData.actionStartFrame, Offset);

        yield return RunActionPhase(currentActionData.activeFrame, Active);

        yield return RunActionPhase(currentActionData.recoveryFrame, Recovery);

        //硬直終了時の処理実行
        OnRecoveryEnd();
    }

    //フェーズ進行
    private IEnumerator RunActionPhase(int frames,System.Action onEnterPhase)
    {
        if (frames == 0) yield break;

        onEnterPhase?.Invoke();
        animator.ChangeAnimationSpeed(frames);
        yield return WaitForFrames(frames);
    }

    //指定したフレーム数だけ待機するコルーチン
    private IEnumerator WaitForFrames(int frameCount)
    {
        //フレーム数が0以下の場合は待機せずに終了
        if (frameCount <= 0) yield break;

        float duration = frameCount / Time.timeScale;

        //指定したフレーム数だけ待機
        for (int i = 0; i < (int)duration; i++)
        {
            yield return null;
            duration = frameCount / Time.timeScale;
        }
    }

    /// <summary>
    /// コマンド入力状態に変更
    /// </summary>
    public void Startup()
    {
        currentState = PlayerState.STARTUP;
        Debug.Log($"コマンド受付: {currentActionData.actionName}");

        ////攻撃判定を無効化
        //if (hitBox != null) hitBox.enabled = false;
        ////プレイヤー自身のコライダーを有効化
        //if (hurtBox != null) hurtBox.enabled = true;
    }

    //仮ゆるして
    public void SetHitBox(bool state)
    {
        hitBox.enabled = state;
    }

    /// <summary>
    /// 相殺発生
    /// </summary>
    public void Offset()
    {
        currentState = PlayerState.OFFSET;
        Debug.Log($"相殺発生({currentActionData.actionStartFrame})　　: {currentActionData.actionName}");
        //ここで相殺用判定を有効化・位置変更
        ConfigureHitBox(currentActionData.offsetReach, true);
        //プレイヤー自身のコライダーを無効化
        if (hurtBox != null) hurtBox.enabled = false;
    }

    /// <summary>
    /// アクション実行
    /// </summary>
    public void Active()
    {
        currentState = PlayerState.ACTIVE;
        Debug.Log($"攻撃発生({currentActionData.activeFrame})　　: {currentActionData.actionName}");
        //ここで攻撃判定を有効化・位置変更
        ConfigureHitBox(currentActionData.attackReach, true, true);
        isAttacking = true;
    }

    /// <summary>
    /// 硬直発生
    /// </summary>
    public void Recovery()
    {
        currentState = PlayerState.RECOVERY;
        Debug.Log($"硬直開始({currentActionData.recoveryFrame})　　: {currentActionData.actionName}");

        currentActionData.offsetLevel = 0;

        isAttacking = false;
        //ここで攻撃判定を無効化
        if (hitBox != null) hitBox.enabled = false;
        //プレイヤー自身のコライダーを有効化
        if (hurtBox != null) hurtBox.enabled = true;
    }

    /// <summary>
    /// 硬直終了
    /// </summary>
    public void OnRecoveryEnd()
    {
        if (commandBuffer != CommandButton.NONE)
        {
            Debug.Log($"先行入力　　: {commandBuffer}");

            ExecuteCommand(commandBuffer, stickXBuffer);
            commandBuffer = CommandButton.NONE;
            return;
        }

        Debug.Log($"硬直終了　　: {currentActionData.actionName}");
        Idle();
        //アニメーションを待機状態に戻す
        animator.ChangeAnimation(ANIM_IDLE, brendTime);
    }

    /// <summary>
    /// アイドル状態に
    /// </summary>
    public void Idle()
    {
        currentState = PlayerState.IDLE;

        if (hitBox != null) hitBox.enabled = false;
        if (hurtBox != null) hurtBox.enabled = true;
    }
    
    //ヒットボックスのサイズを変更
    private void ConfigureHitBox(float reach,bool enableCollider,bool resetFirst = false)
    {
        if(hitBox == null)return;

        if (resetFirst) hitBox.enabled = false;
        hitBox.enabled = enableCollider;
        hitBox.size = new Vector2(reach, hitBox.size.y);
        hitBox.offset = new Vector2(reach * 0.5f, hitBox.offset.y);
    }

    //ガード開始時の処理
    private void StartGuard()
    {
        if (isGuarding) return;
        //ゲージが足りていなければガードできない
        if (currentGage < guardGageConsumptionOnStart) return;

        //他のアクションが実行されている場合は停止
        StopCurrentActionCoroutine();

        //自身の判定を無効化
        hurtBox.enabled = false;
        //ここで攻撃判定を無効化
        if (hitBox != null) hitBox.enabled = true;

        //ここで相殺用判定を有効化・位置変更
        ConfigureHitBox(currentActionData.offsetReach, true, false);

        currentGage -= guardGageConsumptionOnStart;
        isGuarding = true;
        isAttacking = false;
        currentState = PlayerState.STARTUP;
        //ガードのアニメーションを再生
        if (animator != null) animator.ChangeAnimation(ANIM_GUARD_START, brendTime);
        partocleManger.StartGuard(transform.position.x);
    }

    //ガード中のアップデート
    private void UpdateGuard()
    {
        if (!isGuarding) return;

        if (animator != null) animator.ChangeAnimation(ANIM_GUARD_HOLD, brendTime);

        //ガード中のゲージ消費
        currentGage -= guardGageConsumptionPerSecond * Time.deltaTime;
        if (currentGage <= 0)
        {
            currentGage = 0;
            EndGuard();
        }
    }

    //ガード終了時の処理
    private void EndGuard()
    {
        if (!isGuarding) return;

        //自身の判定を有効化
        hurtBox.enabled = true;

        isGuarding = false;

        if (animator != null) animator.ChangeAnimation(ANIM_GUARD_END, brendTime);

        //ガード後の硬直を開始
        loader.GetActionData(ACTION_GUARD, out currentActionData);
        currentActionCoroutine = StartCoroutine(ActionRoutine());

        partocleManger.EndGuard();
    }

    //特殊技を開始
    private void StartSpecialAttack()
    {
        if (specialAttack == null) return;

        //ゲージが足りていなければ発動できない
        if (currentGage < specialAttackConsumption) return;
        currentGage -= specialAttackConsumption;

        Debug.Log($"現在のゲージ：{currentGage}、消費ゲージ：{specialAttackConsumption}");

        //現在のアクションが実行中であれば停止
        StopCurrentActionCoroutine();

        //特殊技を実行
        specialAttack.Execute();

    }

    /// <summary>
    /// 相手のトランスフォームを登録
    /// </summary>
    /// <param name="target">相手のトランスフォーム</param>
    public void SetOpponent(Transform target)
    {
        opponent = target;
        currentHP = MAX_HP;
        currentGage = MAX_GAGE;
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
                transform.rotation = Quaternion.Euler(0, FACING_RIGHT_Y_ANGLE, 0); // Y軸を180度回転させる
                isFacingRight = true;
            }
            else if (directionToOpponent.x < 0)
            {
                transform.rotation = Quaternion.Euler(0, FACING_LEFT_Y_ANGLE, 0); // Y軸を0度回転させる
                isFacingRight = false;
            }
        }
    }

    //コルーチンを停止する関数
    private void StopCurrentActionCoroutine()
    {
        if (currentActionCoroutine != null)
        {
            StopCoroutine(currentActionCoroutine);
            currentActionCoroutine = null;
        }
        if (specialAttackCoroutine != null)
        {
            specialAttack.Cancel();
        }
    }
}
