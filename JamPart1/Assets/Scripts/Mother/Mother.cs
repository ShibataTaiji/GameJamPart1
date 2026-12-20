using DG.Tweening;
using System;
using UnityEngine;

public class Mother : MonoBehaviour
{
    [SerializeField] Transform visual;          // 震わせる見た目(子オブジェクト)
    [SerializeField] SpriteRenderer sprite;     // 被弾フラッシュ用(任意)

    public ParentData Data { get; private set; }

    // ---- SEや演出用のイベント ----
    public static event Action<Mother> OnAnyHit;       // クリックされた
    public static event Action<Mother> OnAnyDefeated;  // 追い払われた
    public static event Action<Mother> OnAnyReached;   // こたつに触れた
    public static event Action<Mother, string> OnAnySerif; // セリフ(出現時)

    int hp;
    float speed;
    bool isKnockback;
    bool reached;
    AudioSource source;

    public void Init(ParentData data, float speedScale)
    {
        Data = data;
        hp = data.hp;
        speed = data.speed * speedScale;

        if (visual == null) visual = transform;
        StartShake();

        if (data.serifs != null && data.serifs.Length > 0)
        {
            OnAnySerif?.Invoke(this, data.serifs[UnityEngine.Random.Range(0, data.serifs.Length)]);
        }

        source = GetComponent<AudioSource>();
        source.PlayOneShot(Data.Voice);
    }

    // ---- 震えアニメーション ----
    void StartShake()
    {
        visual.DOKill();

        // 位置の震え(ずっとブルブル)
        visual.DOShakePosition(
                duration: 0.5f,
                strength: new Vector3(Data.shakeStrength, Data.shakeStrength, 0f),
                vibrato: 30,
                randomness: 90f,
                snapping: false,
                fadeOut: false)
            .SetLoops(-1, LoopType.Restart)
            .SetLink(gameObject);

        // 回転の震え(怒ってる感じ)
        visual.DOShakeRotation(
                duration: 0.5f,
                strength: new Vector3(0f, 0f, Data.shakeRotation),
                vibrato: 25,
                randomness: 90f,
                fadeOut: false)
            .SetLoops(-1, LoopType.Restart)
            .SetLink(gameObject);
    }

    void Update()
    {
        var gm = GameManager.Instance;
        var kotatsu = Kotatu.Instance;
        if (gm == null || kotatsu == null || !gm.IsPlaying || reached) return;
        if (isKnockback) return;

        Vector2 target = kotatsu.transform.position;
        Vector2 dir = (target - (Vector2)transform.position).normalized;
        transform.position += (Vector3)(dir * speed * Time.deltaTime);

        // こたつに触れたらゲームオーバー
        if (Vector2.Distance(transform.position, target) <= kotatsu.HitRadius)
        {
            reached = true;
            OnAnyReached?.Invoke(this);
            gm.GameOver();
        }
    }

    /// <summary>クリックされた時に ClickHandler から呼ばれる。</summary>
    public void Hit(int power)
    {
        if (reached) return;
        hp -= power;
        OnAnyHit?.Invoke(this);

        if (hp <= 0)
        {
            Defeat();
            return;
        }

        visual.DOPunchScale(Vector3.one * 0.25f, 0.15f, 8, 0.5f).SetLink(gameObject);
        if (sprite != null)
        {
            sprite.DOKill();
            sprite.color = Color.red;
            sprite.DOColor(Color.white, 0.2f).SetLink(gameObject);
        }

        var kotatsu = Kotatu.Instance;
        if (kotatsu == null) return;
        Vector2 dir = ((Vector2)transform.position - (Vector2)kotatsu.transform.position).normalized;
        Vector2 dest = (Vector2)transform.position + dir * Data.knockback;

        isKnockback = true;
        transform.DOMove(dest, 0.15f)
            .SetEase(Ease.OutQuad)
            .SetLink(gameObject)
            .OnComplete(() => isKnockback = false);
    }

    void Defeat()
    {
        reached = true; // 以降の判定を止める
        GetComponent<Collider2D>().enabled = false;
        OnAnyDefeated?.Invoke(this);
        GameManager.Instance?.AddDefeated();

        var kotatsu = Kotatu.Instance;
        Vector2 dir = kotatsu != null
            ? ((Vector2)transform.position - (Vector2)kotatsu.transform.position).normalized
            : Vector2.right;

        transform.DOKill();
        visual.DOKill();
        var seq = DOTween.Sequence().SetLink(gameObject);
        seq.Append(transform.DOMove((Vector2)transform.position + dir * 3f, 0.3f).SetEase(Ease.OutQuad));
        seq.Join(transform.DOScale(0f, 0.3f).SetEase(Ease.InBack));
        seq.OnComplete(() => Destroy(gameObject));
    }
}
