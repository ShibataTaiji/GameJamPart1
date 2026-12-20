using System.Collections.Generic;
using UnityEngine;

public class ParentSpawner : MonoBehaviour
{
    [SerializeField] Mother parentPrefab;
    [SerializeField] ParentData[] parentTypes;

    [Header("出現位置")]
    [SerializeField] float spawnRadius = 9f;

    [Header("難易度カーブ")]
    [SerializeField] float startInterval = 2.0f;     // 最初の出現間隔(秒)
    [SerializeField] float minInterval = 0.5f;       // 最短の出現間隔
    [SerializeField] float intervalDecayPerSec = 0.015f; // 1秒ごとに短くなる量
    [SerializeField] float speedGrowthPerSec = 0.01f;    // 1秒ごとに速度倍率が増える量
    [SerializeField] float maxSpeedScale = 2.5f;

    float timer;
    readonly List<ParentData> candidates = new List<ParentData>();

    void Start()
    {
        timer = startInterval; // 最初の1体は少し待ってから
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null || !gm.IsPlaying) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        float t = gm.SurvivalTime;
        timer = Mathf.Max(minInterval, startInterval - t * intervalDecayPerSec);

        Spawn(t);
    }

    void Spawn(float elapsed)
    {
        var data = PickType(elapsed);
        if (data == null || Kotatu.Instance == null) return;

        Vector2 center = Kotatu.Instance.transform.position;
        float angle = Random.Range(0f, Mathf.PI);   // 0〜180度 = 上半分
        Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        Vector2 pos = center + dir * spawnRadius;

        var mother = Instantiate(parentPrefab, pos, Quaternion.identity);
        float speedScale = Mathf.Min(maxSpeedScale, 1f + elapsed * speedGrowthPerSec);
        mother.Init(data, speedScale);
    }

    /// <summary>出現済み(unlockTime経過)の種類から、重み付きランダムで選ぶ。</summary>
    ParentData PickType(float elapsed)
    {
        candidates.Clear();
        float total = 0f;
        foreach (var parentType in parentTypes)
        {
            if (parentType == null || elapsed < parentType.unlockTime) continue;
            candidates.Add(parentType);
            total += parentType.spawnWeight;
        }
        if (candidates.Count == 0) return null;

        float r = Random.value * total;
        foreach (var d in candidates)
        {
            r -= d.spawnWeight;
            if (r <= 0f) return d;
        }
        return candidates[candidates.Count - 1];
    }
}
