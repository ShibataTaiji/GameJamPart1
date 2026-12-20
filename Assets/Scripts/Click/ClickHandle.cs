using UnityEngine;

public class ClickHandler : MonoBehaviour
{
    [SerializeField] Camera cam;

    void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null || !gm.IsPlaying) return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector2 world = cam.ScreenToWorldPoint(Input.mousePosition);
            var hits = Physics2D.OverlapPointAll(world);

            // 重なっている場合はこたつに一番近い親を優先
            ParentEnemy best = null;
            float bestDist = float.MaxValue;
            foreach (var h in hits)
            {
                var p = h.GetComponent<ParentEnemy>();
                if (p == null) continue;
                float d = Vector2.Distance(p.transform.position, Kotatsu.Instance.transform.position);
                if (d < bestDist) { bestDist = d; best = p; }
            }
            if (best != null) best.Hit(gm.ClickPower);
        }
    }
}
