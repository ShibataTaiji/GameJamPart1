using System;
using System.Collections.Generic;
using UnityEngine;

public class RankingManager : MonoBehaviour
{
    public static RankingManager Instance { get; private set; }

    [SerializeField] int maxEntries = 5;

    const string Key = "KotatsuRanking";

    readonly List<int> scores = new List<int>();

    /// <summary>上位から順のスコア一覧(最大 maxEntries 件)</summary>
    public IReadOnlyList<int> Scores => scores;

    /// <summary>今回のスコアの順位(0始まり)。ランク外なら -1。「NEW!」の強調表示などに使う。</summary>
    public int LastRank { get; private set; } = -1;

    /// <summary>ランキングが更新された時(ゲームオーバー後)</summary>
    public event Action OnRankingUpdated;

    void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
        EventManager.OnGameOver += HandleGameOver;
    }

    void OnDestroy()
    {
        EventManager.OnGameOver -= HandleGameOver;
    }

    public void HandleGameOver(float survivalTime, bool isNewBest)
    {
        Submit(GameManager.Instance.Score);
    }

    /// <summary>スコアを登録する。</summary>
    public void Submit(int score)
    {
        LastRank = -1;

        // 自分より低いスコアの手前に挿入(同点は先に登録された方が上)
        int index = scores.FindIndex(s => score > s);
        if (index < 0) index = scores.Count;

        if (index < maxEntries)
        {
            scores.Insert(index, score);
            if (scores.Count > maxEntries)
                scores.RemoveRange(maxEntries, scores.Count - maxEntries);
            LastRank = index;
            Save();
        }

        // ---- UnityRoomのランキングに送る場合はここ ----
        // (公式のクライアントライブラリ導入後、ドキュメントの書き方に合わせてください)
        // UnityroomApiClient.Instance.SendScore(1, score, ScoreboardWriteMode.HighScoreDesc);

        OnRankingUpdated?.Invoke();
    }

    void Save()
    {
        PlayerPrefs.SetString(Key, string.Join(",", scores));
        PlayerPrefs.Save();
    }

    public void Load()
    {
        scores.Clear();
        string raw = PlayerPrefs.GetString(Key, "");
        if (string.IsNullOrEmpty(raw)) return;

        foreach (var s in raw.Split(','))
        {
            if (int.TryParse(s, out int v))
            {
                scores.Add(v);
            }

        }
        scores.Sort((a, b) => b.CompareTo(a)); // 念のため降順に
    }

    /// <summary>デバッグ用: Inspectorの歯車メニューから実行すると記録を消せる。</summary>
    [ContextMenu("Reset Ranking")]
    public void ResetRanking()
    {
        scores.Clear();
        PlayerPrefs.DeleteKey(Key);
        LastRank = -1;
        OnRankingUpdated?.Invoke();
    }
}
