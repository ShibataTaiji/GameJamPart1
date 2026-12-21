using System;
using UnityEngine;

public static class EventManager
{
    // ---- UIが購読するイベント ----
    public static event Action OnGameStart;
    public static event Action<float> OnTimeChanged;        // 毎フレーム: 現在の生存秒数
    public static event Action<int> OnDefeatedChanged;      // 追い払った数
    public static event Action<float, bool> OnGameOver;     // 最終秒数, ベスト更新したか

    public static void GameOver(float time, bool isBest)
    {
        OnGameOver?.Invoke(time,isBest);
    }

    public static void GameStart()
    {
        OnGameStart?.Invoke();
    }

    public static void TimeChanged(float time)
    {
        OnTimeChanged?.Invoke(time);
    }
}
