using UnityEngine;
using System.Collections;
using System.Runtime.ExceptionServices;

public abstract class SpecialAttack : MonoBehaviour
{
    protected FighterPlayer owner;
    protected Coroutine currentCoroutine;

    /// <summary>
    /// 初期化
    /// </summary>
    /// <param name="player">スキルの持ち主</param>
    public virtual void Setup(FighterPlayer player)
    {
        owner = player;
        currentCoroutine = null;
    }

    /// <summary>
    /// スキルの実行
    /// </summary>
    public abstract void Execute();

    /// <summary>
    /// ボタンが離されたときの処理
    /// </summary>
    public abstract void OnInputReleased();

    /// <summary>
    /// スキルのキャンセル（終了）
    /// </summary>
    public virtual void Cancel()
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
            currentCoroutine = null;
            owner.specialAttackCoroutine = null;
            owner.Idle();
        }
    }

    //指定したフレーム数だけ待機するコルーチン
    protected IEnumerator WaitForFrames(int frameCount)
    {
        //フレーム数が0以下の場合は待機せずに終了
        if (frameCount <= 0) yield break;

        //指定したフレーム数だけ待機
        for (int i = 0; i < frameCount; i++)
        {
            yield return null;
        }
    }

    //コルーチンの差し替え用の関数
    protected void ReplaceRoutine(IEnumerator nextRooutine)
    {
        if(currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }

        currentCoroutine = StartCoroutine(nextRooutine);
        if (owner != null)
        {
            owner.specialAttackCoroutine = currentCoroutine;
        }
    }
}
