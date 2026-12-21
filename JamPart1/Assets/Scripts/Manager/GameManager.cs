using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum StageType
{
    stage1,
    stage2,
    stage3,
    stage4,
    stage5,
    Count
}

public class GameManager : MonoBehaviour
{
    public enum State { Ready, Playing, GameOver }

    public static GameManager Instance { get; private set; }

    public int Score => _score;
    [SerializeField] bool autoStart = true;
    [Tooltip("クリック1回あたりの攻撃力(後でアイテム強化する時用)")]
    public int ClickPower = 1;
    public int StageCounter = 0;
    public StageType Type;

    public State CurrentState { get; private set; } = State.Ready;
    public bool IsPlaying => CurrentState == State.Playing;

    /// <summary>生き残った秒数(=スコア)</summary>
    public float SurvivalTime { get; private set; }
    /// <summary>ベスト記録(秒)</summary>
    public float BestTime { get; private set; }
    public int DefeatedCount { get; private set; }

    const string BestKey = "KotatsuBestTime";

    // ---- UIが購読するイベント ----
    public event Action OnGameStart;
    public event Action<float> OnTimeChanged;        // 毎フレーム: 現在の生存秒数
    public event Action<int> OnDefeatedChanged;      // 追い払った数
    public event Action<float, bool> OnGameOver;     // 最終秒数, ベスト更新したか

    [SerializeField]
    private TextMeshProUGUI _scoreText;
    [SerializeField]
    private TextMeshProUGUI _finalScoreText;
    [SerializeField]
    private TextMeshProUGUI _stageText;
    [SerializeField]
    private GameObject _gameOver;
    private int _score = 0;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        BestTime = PlayerPrefs.GetFloat(BestKey, 0f);
        _scoreText.text = "Score:" + _score.ToString();
        _stageText.text = "Level:" + ((int)Type + 1).ToString();
    }

    void Start()
    {
        if (autoStart) StartGame();
    }

    void Update()
    {
        if (!IsPlaying) return;
        SurvivalTime += Time.deltaTime;
        OnTimeChanged?.Invoke(SurvivalTime);
    }

    public void AddScore(int value)
    {
        _score += value;
        _scoreText.text = "Score:" + _score.ToString();
    }

    public void StartGame()
    {
        SurvivalTime = 0f;
        DefeatedCount = 0;
        CurrentState = State.Playing;
        OnGameStart?.Invoke();
        OnDefeatedChanged?.Invoke(0);
        StartCoroutine(ChangeStage());
    }

    public void AddDefeated()
    {
        if (!IsPlaying) return;
        DefeatedCount++;
        OnDefeatedChanged?.Invoke(DefeatedCount);
    }

    /// <summary>親がこたつに触れた時に呼ばれる。</summary>
    public void GameOver()
    {
        if (!IsPlaying) return;
        CurrentState = State.GameOver;

        bool isNewBest = SurvivalTime > BestTime;
        if (isNewBest)
        {
            BestTime = SurvivalTime;
            PlayerPrefs.SetFloat(BestKey, BestTime);
            PlayerPrefs.Save();
        }
        OnGameOver?.Invoke(SurvivalTime, isNewBest);

        StopAllCoroutines();
        _finalScoreText.text = "Score:" + _score.ToString();
        _gameOver.SetActive(true);
    }

    public void Title()
    {
        SceneManager.LoadScene("Title");
    }

    /// <summary>リトライボタンから呼ぶ。シーンを読み直す。</summary>
    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void StageUp()
    {
        StageCounter++;
        Type = (StageType)StageCounter;
        _stageText.text = "Level:" + ((int)Type+1).ToString();
    }

    IEnumerator ChangeStage()
    {
        while(StageCounter < ((int)StageType.Count-1))
        {
            yield return new WaitForSeconds(10);
            StageUp();
        }
    }
}
