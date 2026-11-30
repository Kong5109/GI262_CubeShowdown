using System;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    #region Fields & Properties
    [field: Header("Stats")]
    [field: SerializeField] public int HP { get; private set; } = 100;
    [field: SerializeField] public float Speed { get; private set; } = 2f;

    [field: Header("AI")]
    [field: SerializeField] public Vector2 MoveInput { get; private set; }
    [field: SerializeField] public Player Target { get; private set; }
    [field: SerializeField] public float TargetRefreshInterval { get; private set; } = 0.25f;
    [field: SerializeField] public float AttackTriggerRange { get; private set; } = 1.5f;

    [field: Header("Combat")]
    [field: SerializeField] public int AttackDamage { get; private set; } = 15;
    [field: SerializeField] public float AttackHitboxStartNormalized { get; private set; } = 0.35f;
    [field: SerializeField] public float AttackHitboxEndNormalized { get; private set; } = 0.65f;
    [field: SerializeField] public Vector3 AttackHitboxOffset { get; private set; } = new Vector3(0f, 1.0f, 1.0f);
    [field: SerializeField] public Vector3 AttackHitboxSize { get; private set; } = new Vector3(1.2f, 1.4f, 1.4f);

    [field: Header("Rewards")]
    [field: SerializeField] public int GoldDropAmount { get; private set; } = 10;
    [field: SerializeField] public GoldPickup GoldDropPrefab { get; private set; }
    [field: SerializeField] public Vector3 DropSpawnOffset { get; private set; } = new Vector3(0f, 0.5f, 0f);

    [field: Header("VFX")]
    [field: SerializeField] public ParticleSystem BloodVfxPrefab { get; private set; }
    [field: SerializeField] public Vector3 BloodSpawnOffset { get; private set; } = new Vector3(0f, 1.0f, 0f);

    public int MaxHP { get; private set; }
    public bool IsDead => _isDead;
    public bool IsStunned => _stunSources.Count > 0;
    public float EffectiveSpeed => IsStunned ? ZeroSpeed : Speed * _speedMultiplier;

    public event Action OnAttacking;
    public event Action<int, int> OnHealthChanged;
    public event Action<Enemy> OnDied;

    private const float DefaultSpeedMultiplier = 1f;
    private const float MinSpeedMultiplier = 0f;
    private const float ZeroSpeed = 0f;
    private const float ReadyTimer = 0f;
    private const int DeathHPThreshold = 0;
    private const int MinGoldDropAmount = 0;
    private const string AttackHitboxName = "AttackHitbox";

    private readonly Dictionary<object, float> _speedModifiers = new Dictionary<object, float>();
    private readonly HashSet<object> _stunSources = new HashSet<object>();
    private EnemyAttackHitbox _attackHitbox;
    private float _speedMultiplier = DefaultSpeedMultiplier;
    private float _refreshTimer;
    private bool _isDead;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        MaxHP = Mathf.Max(DeathHPThreshold, HP);
    }

    private void Start()
    {
        UpdateTarget();
    }

    private void Update()
    {
        _refreshTimer -= Time.deltaTime;
        if (Target == null || !Target.gameObject.activeInHierarchy || _refreshTimer <= ReadyTimer)
        {
            _refreshTimer = TargetRefreshInterval;
            UpdateTarget();
        }
    }
    #endregion

    #region Public Methods
    public void TakeDamage(int damage)
    {
        if (_isDead || damage <= MinGoldDropAmount)
        {
            return;
        }

        HP = Mathf.Max(DeathHPThreshold, HP - damage);
        OnHealthChanged?.Invoke(HP, MaxHP);
        SpawnBloodVfx();
        FloatingPopupManager.Instance?.ShowDamage(transform.position, damage);
        CheckDeath();
    }

    public void SetTarget(Player target)
    {
        Target = target;
    }

    public void UpdateTarget()
    {
        Target = FindNearestPlayer();
    }

    public void ApplySpeedModifier(object source, float multiplier)
    {
        if (source == null)
        {
            return;
        }

        _speedModifiers[source] = Mathf.Max(MinSpeedMultiplier, multiplier);
        RecalculateSpeedMultiplier();
    }

    public void RemoveSpeedModifier(object source)
    {
        if (source == null || !_speedModifiers.Remove(source))
        {
            return;
        }

        RecalculateSpeedMultiplier();
    }

    public void SetStunned(object source, bool isStunned)
    {
        if (source == null)
        {
            return;
        }

        if (isStunned)
        {
            _stunSources.Add(source);
            return;
        }

        _stunSources.Remove(source);
    }

    public void EnableAttackHitbox()
    {
        if (_isDead)
        {
            return;
        }

        EnsureAttackHitbox();
        _attackHitbox?.SetActiveHitbox(true);
    }

    public void DisableAttackHitbox()
    {
        _attackHitbox?.SetActiveHitbox(false);
    }
    #endregion

    #region Private Methods
    private Player FindNearestPlayer()
    {
        Player[] players = FindObjectsByType<Player>(FindObjectsSortMode.None);
        Player nearestPlayer = null;
        float closestSqrDistance = float.MaxValue;

        for (int i = 0; i < players.Length; i++)
        {
            Player player = players[i];
            if (player == null || !player.gameObject.activeInHierarchy)
            {
                continue;
            }

            float sqrDistance = (player.transform.position - transform.position).sqrMagnitude;
            if (sqrDistance < closestSqrDistance)
            {
                closestSqrDistance = sqrDistance;
                nearestPlayer = player;
            }
        }

        return nearestPlayer;
    }

    private void RecalculateSpeedMultiplier()
    {
        float lowestMultiplier = DefaultSpeedMultiplier;
        foreach (float multiplier in _speedModifiers.Values)
        {
            lowestMultiplier = Mathf.Min(lowestMultiplier, multiplier);
        }

        _speedMultiplier = lowestMultiplier;
    }

    private void CheckDeath()
    {
        if (_isDead || HP > DeathHPThreshold)
        {
            return;
        }

        _isDead = true;
        DisableColliders();
        DropGold();
        OnDied?.Invoke(this);

        if (GetComponentInChildren<EnemyStateMachine>() == null)
        {
            Destroy(gameObject);
        }
    }

    private void DisableColliders()
    {
        DisableAttackHitbox();

        Collider[] colliders = GetComponentsInChildren<Collider>();
        for (int i = 0; i < colliders.Length; i++)
        {
            colliders[i].enabled = false;
        }
    }

    private void EnsureAttackHitbox()
    {
        if (_attackHitbox != null)
        {
            return;
        }

        _attackHitbox = GetComponentInChildren<EnemyAttackHitbox>(true);
        if (_attackHitbox == null)
        {
            GameObject hitboxObj = new GameObject(AttackHitboxName);
            hitboxObj.transform.SetParent(transform, false);
            hitboxObj.layer = gameObject.layer;
            _attackHitbox = hitboxObj.AddComponent<EnemyAttackHitbox>();
        }

        _attackHitbox.Initialize(this, AttackHitboxOffset, AttackHitboxSize);
    }

    private void DropGold()
    {
        if (GoldDropAmount <= MinGoldDropAmount)
        {
            return;
        }

        if (GoldDropPrefab != null)
        {
            GoldPickup pickup = Instantiate(GoldDropPrefab, transform.position + DropSpawnOffset, Quaternion.identity);
            pickup.SetGoldAmount(GoldDropAmount);
            return;
        }

        Player recipient = Target != null && Target.gameObject.activeInHierarchy
            ? Target
            : FindNearestPlayer();

        if (recipient != null)
        {
            recipient.AddGold(GoldDropAmount);
            SoundManager.Instance?.Play(SoundType.CoinGet);
            FloatingPopupManager.Instance?.ShowGold(transform.position, GoldDropAmount);
        }
    }

    private void SpawnBloodVfx()
    {
        if (BloodVfxPrefab == null)
        {
            return;
        }

        Instantiate(BloodVfxPrefab, transform.position + BloodSpawnOffset, Quaternion.identity);
    }
    #endregion
}
