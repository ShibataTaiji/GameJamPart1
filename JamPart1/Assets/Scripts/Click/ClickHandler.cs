using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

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

        if (Mouse.current.leftButton.isPressed)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Vector2 world = cam.ScreenToWorldPoint(mousePos);
            var hits = Physics2D.OverlapPointAll(world);

            // 重なっている場合はこたつに一番近い親を優先
            Mother best = null;
            float bestDist = float.MaxValue;
            foreach (var hit in hits)
            {
                var mother = hit.GetComponent<Mother>();
                if (mother == null) continue;
                float d = Vector2.Distance(mother.transform.position, Kotatu.Instance.transform.position);
                if (d < bestDist) { bestDist = d; best = mother; }
            }

            if (best != null)
            {
                switch (GameManager.Instance.Type)
                {
                    case StageType.stage1:
                        GameManager.Instance.AddScore(1000);
                        break;
                    case StageType.stage2:
                        GameManager.Instance.AddScore(1500);
                        break;
                    case StageType.stage3:
                        GameManager.Instance.AddScore(2000);
                        break;
                    case StageType.stage4:
                        GameManager.Instance.AddScore(3000);
                        break;
                    case StageType.stage5:
                        GameManager.Instance.AddScore(6000);
                        break;

                }

                best.Hit(gm.ClickPower);
            }
        }
    }
}
