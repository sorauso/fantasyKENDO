using System;
using System.Collections.Generic;
using UnityEngine;


public class ActionDataLoader : MonoBehaviour
{
    [Header("読み込むCSV")]
    [SerializeField] private TextAsset csvFile;

    private Dictionary<string,CommandActionData> actionDatabase = new Dictionary<string, CommandActionData>();

    private void Awake()
    {
        //最初にCSVを読み込む
        LoadCSV();
    }

    private void LoadCSV()
    {
        //csvファイルを読み込む
        if(csvFile == null)
        {
            Debug.LogError("CSVファイルが見つかりません");
            return;
        }

        string[] lines = csvFile.text.Split(new[] {'\r', '\n'}, StringSplitOptions.RemoveEmptyEntries);

        //ヘッダー行をスキップしてデータ行を処理
        for (int i = 1; i < lines.Length; i++)
        {
            string[] values = lines[i].Split(',');

            if (values.Length < 5) continue;

            CommandActionData data = new CommandActionData
            {
                actionName = values[0],
                offsetStartFrame = int.Parse(values[1]),
                actionStartFrame = int.Parse(values[2]),
                activeFrame = int.Parse(values[3]),
                recoveryFrame = int.Parse(values[4]),
                offsetReach = float.Parse(values[5]),
                attackReach = float.Parse(values[6]),
                offsetLevel = float.Parse(values[7]),
                attackDamage = float.Parse(values[8]),
                parryRange = float.Parse(values[9])
            };

            actionDatabase[data.actionName] = data;
        }

        Debug.Log($"技データを{actionDatabase.Count}件読み込みました");

    }

    public bool GetActionData(string actionName,out CommandActionData data)
    {
        if (actionDatabase == null) LoadCSV();
        return actionDatabase.TryGetValue(actionName, out data);
    }
}
