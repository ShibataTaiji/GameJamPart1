using UnityEngine;

[CreateAssetMenu(fileName = "ParentData", menuName = "Scriptable Objects/ParentData")]
public class ParentData : ScriptableObject
{
    [Header("待機時間")]
    public float WaitTime;

    [Header("出現時の声")]
    public AudioClip Voice;

    [Header("ステータス")]
    public float speed = 1.5f;
    [Tooltip("クリック何回で追い払えるか")]
    public int hp = 1;
    [Tooltip("クリックで押し返される距離")]
    public float knockback = 1.5f;

    [Header("出現")]
    [Tooltip("この秒数が経過してから出現する")]
    public float unlockTime = 0f;
    [Tooltip("大きいほど出やすい")]
    public float spawnWeight = 1f;

    [Header("震えの演出(DOTween)")]
    public float shakeStrength = 0.08f;
    public float shakeRotation = 6f;

    [Header("セリフ(UI用。使わなくてもOK)")]
    public string[] serifs = { "いつまで寝てるの!", "こたつ片付けるよ!", "ご飯よ!" };
}
