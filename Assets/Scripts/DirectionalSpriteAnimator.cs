using UnityEngine;


[RequireComponent(typeof(SpriteRenderer))]
public class DirectionalSpriteAnimator : MonoBehaviour
{
    public enum Mode { Loop, Once, Hold }

    [Header("Sprites")]
    public SpriteSet spriteSet;
    public string startState = "Idle";
    [Tooltip("0 = usa o fps do SpriteSet")]
    public float fpsOverride = 0f;

    [Header("Efeitos (clarão de tiro, etc.)")]
    public bool playOnceOnStart = false;
    public bool destroyWhenFinished = false;

    [Header("Teste")]
    [Tooltip("Força uma linha (direção) para descobrir qual é qual. -1 desliga")]
    public int debugRow = -1;

    public Vector2 Facing { get; private set; } = Vector2.down;

    private SpriteRenderer sr;
    private SpriteSet.Clip current;
    private Mode mode = Mode.Loop;
    private string baseState;
    private float time;
    private float playSpeed = 1f;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        if (current != null) return; // já recebeu um estado de outro script
        if (playOnceOnStart) PlayOnce(startState);
        else SetState(startState);
    }

    public void SetFacing(Vector2 dir)
    {
        if (dir.sqrMagnitude > 0.0001f) Facing = dir.normalized;
    }

    // Estado contínuo (Idle, Walk, Run...). Não interrompe animações únicas em andamento.
    public void SetState(string state)
    {
        baseState = state;
        if (mode == Mode.Loop) SwitchTo(state, Mode.Loop, 1f, false);
    }

    // Toca uma vez (ataque, dano...) e volta para o estado contínuo
    public void PlayOnce(string state, float speed = 1f)
    {
        if (mode == Mode.Hold) return;
        SwitchTo(state, Mode.Once, speed, true);
    }

    // Toca uma vez e congela no último quadro (morte)
    public void PlayHold(string state, float speed = 1f)
    {
        SwitchTo(state, Mode.Hold, speed, true);
    }

    public void SetSpriteSet(SpriteSet set)
    {
        spriteSet = set;
        current = null;
        mode = Mode.Loop;
        SetState(string.IsNullOrEmpty(baseState) ? startState : baseState);
    }

    bool SwitchTo(string state, Mode newMode, float speed, bool restart)
    {
        if (spriteSet == null || string.IsNullOrEmpty(state)) return false;
        SpriteSet.Clip clip = spriteSet.Get(state);
        if (clip == null) return false;
        if (!restart && current == clip && mode == newMode) return true;

        current = clip;
        mode = newMode;
        playSpeed = speed;
        time = 0f;
        return true;
    }

    void Update()
    {
        if (current == null || sr == null || current.directions == null) return;
        int dirs = current.directions.Length;
        if (dirs == 0) return;

        int row = debugRow >= 0 ? Mathf.Clamp(debugRow, 0, dirs - 1) : ComputeRow(dirs);
        Sprite[] frames = current.directions[row].frames;
        if (frames == null || frames.Length == 0) return;

        float fps = fpsOverride > 0f ? fpsOverride : current.fps;
        time += Time.deltaTime * playSpeed;
        int index = Mathf.FloorToInt(time * fps);

        switch (mode)
        {
            case Mode.Loop:
                index %= frames.Length;
                break;
            case Mode.Hold:
                index = Mathf.Min(index, frames.Length - 1);
                break;
            case Mode.Once:
                if (index >= frames.Length)
                {
                    if (destroyWhenFinished) { Destroy(gameObject); return; }
                    string back = string.IsNullOrEmpty(baseState) ? startState : baseState;
                    if (!SwitchTo(back, Mode.Loop, 1f, true)) mode = Mode.Hold;
                    return;
                }
                break;
        }

        sr.flipX = spriteSet != null && spriteSet.fixedRow >= 0 && Facing.x < 0f;
        sr.sprite = frames[index];
    }

    int ComputeRow(int dirs)
    {
        if (spriteSet != null && spriteSet.fixedRow >= 0) return Mathf.Clamp(spriteSet.fixedRow, 0, dirs - 1);

        float angle = Mathf.Atan2(Facing.y, Facing.x) * Mathf.Rad2Deg; // 0 = direita, anti-horário
        if (angle < 0f) angle += 360f;
        int step = Mathf.RoundToInt(angle / (360f / dirs)) % dirs;

        int start = spriteSet != null ? spriteSet.rowFacingRight : 0;
        bool ccw = spriteSet != null && spriteSet.rowsIncreaseCounterClockwise;
        int row = ccw ? start + step : start - step;
        return ((row % dirs) + dirs) % dirs;
    }
}