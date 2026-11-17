using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class ControllerSelectPlaceholderUI: MonoBehaviour
{
    public bool isEnabled;

    // UI操作用の入力
    [SerializeField]
    private InputActionReference navigateAction;

    [SerializeField] private InputActionReference action;

    private int optionIndex = 0;

    public TMP_Text text;

    const int optionIndex_MAx = 0;

    private void Start()
    {

        // オプションシーンに入った時点で表示する
        isEnabled = true;

        // 入力を有効化
        if (navigateAction != null)
        {
            navigateAction.action.Enable();
        }
        if (action != null)
        {
            action.action.Enable();
        }

        SaveValue();

        // 最初からオプション内容を表示する
        DrawValue();
    }


    private void Update()
    {
        if (navigateAction == null)
        {
            return;
        }


        // UIの十字キー入力を取得
        Vector2 input =
            navigateAction.action.ReadValue<Vector2>();


        // 十字キー上で項目を上へ移動
        if (navigateAction.action.WasPressedThisFrame() &&
            input.y > 0.5f)
        {
            optionIndex--;
        }


        // 十字キー下で項目を下へ移動
        if (navigateAction.action.WasPressedThisFrame() &&
            input.y < -0.5f)
        {
            optionIndex++;
        }


        // 選択項目を範囲内に収める
        if (optionIndex > optionIndex_MAx)
        {
            optionIndex = 0;
        }
        else if (optionIndex < 0)
        {
            optionIndex = optionIndex_MAx;
        }

        if (action.action.WasPressedThisFrame())
        {
            switch (optionIndex)
            {
                case 0:
                    nextScene();
                    break;
            }
        }

        SaveValue();

        DrawValue();
    }


    private void OnDisable()
    {
        // 入力停止
        if (navigateAction != null)
        {
            navigateAction.action.Disable();
        }
    }


    private void SaveValue()
    {
    }


    private void DrawValue()
    { 

        text.text = "CONTROLLER_SELECT\n";

        if (optionIndex == 0) { text.text += ">"; }
        text.text += $"Next\n";
    }
    private void nextScene()
    {
        //SceneManager.Instance.SceneChenge("CharacterSelect");
    }

    /// <summary>
    /// 外部からオプション画面を開く
    /// </summary>
    public void OpenOption()
    {
        isEnabled = true;

        DrawValue();

        Debug.Log(
            "options：設定画面を開きました"
        );
    }


    /// <summary>
    /// 外部からオプション画面を閉じる
    /// </summary>
    public void CloseOption()
    {
        isEnabled = false;

        text.text = "";

        Debug.Log(
            "options：設定画面を閉じました"
        );
    }
}