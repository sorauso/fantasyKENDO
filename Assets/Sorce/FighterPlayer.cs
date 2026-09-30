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

    private Vector2 moveInput;
    //相手の位置を取得するための参照
    private Transform opponent;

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
            }
            else if (directionToOpponent.x < 0)
            {
                transform.localScale = new Vector3(-1, 1, 1); // 左向き
            }
        }
    }
}
