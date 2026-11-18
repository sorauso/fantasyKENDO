using UnityEngine;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    // BGM再生用
    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private TextAsset csvFile;

    // BGM一覧
    // 二次元にする必要は今のところないけど増えた時のために一応二次元配列
    private AudioClip[,] bgmList;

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
            Debug.LogError("BGMManager: CSVが設定されていません");
            return;
        }

        // AudioSourceが設定されているか確認
        if (audioSource == null)
        {
            Debug.LogError("BGMManager: AudioSourceが設定されていません");
            return;
        }

        // CSVを行ごとに分割
        string[] lines = csvFile.text
            .Replace("\r", "")
            .Split('\n', System.StringSplitOptions.RemoveEmptyEntries);

        if (lines.Length == 0)
        {
            Debug.LogError("BGMManager: CSVが空です");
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
        bgmList = new AudioClip[h, w];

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

        // BGMを読み込み
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (string.IsNullOrWhiteSpace(csvData[y, x]))
                {
                    continue;
                }

                string path = FilePosition + csvData[y, x];

                bgmList[y, x] = Resources.Load<AudioClip>(path);

                if (bgmList[y, x] == null)
                {
                    Debug.LogWarning(
                        $"BGMManager: BGMが見つかりません {path}"
                    );
                }
            }
        }
    }

    /// <summary>
    /// BGM変更
    /// </summary>
    public void ChangeBGM(int number)
    {
        if (!IsValidBGM(number))
        {
            return;
        }

        // 同じBGMなら変更しない
        if (audioSource.clip == bgmList[number, 0])
        {
            return;
        }

        audioSource.clip = bgmList[number, 0];
        audioSource.loop = true;
        audioSource.Play();
    }

    /// <summary>
    /// BGM停止
    /// </summary>
    public void StopBGM()
    {
        if (audioSource == null)
        {
            return;
        }

        audioSource.Stop();
    }

    /// <summary>
    /// BGMが有効か確認
    /// </summary>
    private bool IsValidBGM(int number)
    {
        if (audioSource == null || bgmList == null)
        {
            return false;
        }

        // 二次元配列の行数で判定
        if (number < 0 || number >= bgmList.GetLength(0))
        {
            Debug.LogWarning(
                $"BGMManager: 範囲外のBGM番号 {number}"
            );
            return false;
        }

        if (bgmList[number, 0] == null)
        {
            Debug.LogWarning(
                $"BGMManager: BGMが登録されていません {number}"
            );
            return false;
        }

        return true;
    }
}