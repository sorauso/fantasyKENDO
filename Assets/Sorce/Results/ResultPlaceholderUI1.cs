using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class ResultPlaceholderUI: MonoBehaviour
{
    public bool isEnabled;

    // UI操作用の入力
    [SerializeField]
    private InputActionReference navigateAction;

    [SerializeField] private InputActionReference action;

    private int optionIndex = 0;

    public TMP_Text text;

    const int optionIndex_MAx = 2;


    [SerializeField] private Vector2 StertPosition;


    [SerializeField] private float verticalMovement;

    [SerializeField] private Image selectionArrow;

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

        GameDataManager.Instance.Initialize();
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


        selectionArrow.gameObject.transform.position = new Vector2(StertPosition.x, StertPosition.y - (verticalMovement * optionIndex));

        if (action.action.WasPressedThisFrame())
        {
            switch (optionIndex)
            {
                case 0:
                    BackPlay();
                    break;

                case 1:
                    BackCharacteroSelect();
                    break;

                case 2:
                    BackTitle();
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

        text.text = "RESULT\n";

        if (optionIndex == 0) { text.text += ">"; }
        text.text += $"BackTitle\n";

        if (optionIndex == 1) { text.text += ">"; }
        text.text += $"BackCharacteroSelect\n";

        if (optionIndex == 2) { text.text += ">"; }
        text.text += $"BackPlay\n";
    }
    private void BackTitle()
    {
        SceneManager.Instance.SceneChenge("Title");
    }

    private void BackCharacteroSelect()
    {
        SceneManager.Instance.SceneChenge("CharacterSelect");
    }

    private void BackPlay()
    {
        SceneManager.Instance.SceneChenge("fantasyKENDO");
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