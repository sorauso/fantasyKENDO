using UnityEngine;

public class SEManager : MonoBehaviour
{
    public static SEManager Instance { get; private set; }

    // SE再生用
    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private TextAsset csvFile;

    // SE一覧
    private AudioClip[,] SEList;

    // CSVデータを保持
    private string[,] csvData;

    [Header("Resourcesからのフォルダの場所")]
    [SerializeField]
    private string FilePosition;

    private void Awake()
    {
        // シングルトン化
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // CSVが設定されているか確認
        if (csvFile == null)
        {
            Debug.LogError("SEManager: CSVが設定されていません");
            return;
        }

        // CSVを行ごとに分割
        string[] lines = csvFile.text
            .Replace("\r", "")
            .Split('\n', System.StringSplitOptions.RemoveEmptyEntries);

        if (lines.Length == 0)
        {
            Debug.LogError("SEManager: CSVが空です");
            return;
        }

        // 行数と最大列数を取得
        int h = lines.Length;
        int w = 0;

        foreach (string line in lines)
        {
            w = Mathf.Max(w, line.Split(',').Length);
        }

        // 配列を初期化
        csvData = new string[h, w];
        SEList = new AudioClip[h, w];

        // CSVデータを読み込み
        for (int y = 0; y < h; y++)
        {
            string[] data = lines[y].Split(',');

            Debug.Log($"行{y} 列数:{data.Length}");

            for (int x = 0; x < data.Length; x++)
            {
                csvData[y, x] = data[x].Trim();
            }
        }

        // SEを読み込み
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (string.IsNullOrWhiteSpace(csvData[y, x]))
                {
                    continue;
                }

                string path = FilePosition + csvData[y, x];

                SEList[y, x] = Resources.Load<AudioClip>(path);

                if (SEList[y, x] == null)
                {
                    Debug.LogWarning($"SEManager: SEが見つかりません {path}");
                }
            }
        }
    }

    /// <summary>
    /// SEの再生
    /// </summary>
    public void PlaySE(int number)
    {
        if (!IsValidSE(number))
        {
            return;
        }

        audioSource.clip = SEList[number, 0];
        audioSource.loop = false;
        audioSource.Play();
    }

    /// <summary>
    /// SEのループ再生
    /// </summary>
    public void PlaySEIsLoop(int number)
    {
        if (!IsValidSE(number))
        {
            return;
        }

        audioSource.clip = SEList[number, 0];
        audioSource.loop = true;
        audioSource.Play();
    }

    /// <summary>
    /// SEの停止
    /// </summary>
    public void StopSE()
    {
        if (audioSource == null)
        {
            return;
        }

        audioSource.Stop();
    }

    /// <summary>
    /// SEが有効か確認
    /// </summary>
    private bool IsValidSE(int number)
    {
        if (audioSource == null || SEList == null)
        {
            return false;
        }

        if (number < 0 || number >= SEList.GetLength(0))
        {
            Debug.LogWarning($"SEManager: 範囲外のSE番号 {number}");
            return false;
        }

        if (SEList[number, 0] == null)
        {
            Debug.LogWarning($"SEManager: SEが登録されていません {number}");
            return false;
        }

        return true;
    }
}