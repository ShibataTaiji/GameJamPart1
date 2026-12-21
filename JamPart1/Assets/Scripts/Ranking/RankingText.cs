using TMPro;
using UnityEngine;

public class RankingText : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI[] rankTexts;     // 1位〜5位(上から順)

    bool subscribed;

    void OnEnable()
    {
        Subscribe();
        Refresh();
    }

    void Start()
    {
        Subscribe(); // OnEnable時にRankingManagerが未準備だった場合の保険
        Refresh();
    }

    void OnDestroy()
    {
        if (subscribed && RankingManager.Instance != null)
            RankingManager.Instance.OnRankingUpdated -= Refresh;
    }

    void Subscribe()
    {
        if (subscribed || RankingManager.Instance == null) return;
        RankingManager.Instance.OnRankingUpdated += Refresh;
        subscribed = true;
    }

    public void Refresh()
    {
        var rm = RankingManager.Instance;
        if (rm == null) return;

        for (int i = 0; i < rankTexts.Length; i++)
        {
            string score = i < rm.Scores.Count ? rm.Scores[i].ToString() : "---";
            rankTexts[i].text = $"{i + 1}位  {score}";
        }
    }
}
