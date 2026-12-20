using UnityEngine;

public class Kotatu : MonoBehaviour
{
    public static Kotatu Instance { get; private set; }

    [Tooltip("親がこの距離まで近づいたらゲームオーバー")]
    public float HitRadius = 0.8f;

    void Awake() => Instance = this;

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, HitRadius);
    }
}
