using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class EnemyAttackHitbox : MonoBehaviour
{
    #region Fields & Properties
    [SerializeField] private Enemy _owner;

    private BoxCollider _hitboxCollider;
    private bool _hasHitThisSwing;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        ResolveComponents();
    }

    private void Reset()
    {
        ResolveComponents();
    }

    private void OnTriggerEnter(Collider other)
    {
        TryDealDamage(other);
    }
    #endregion

    #region Public Methods
    public void Initialize(Enemy owner, Vector3 localCenter, Vector3 size)
    {
        _owner = owner;
        ResolveComponents();

        if (_hitboxCollider != null)
        {
            _hitboxCollider.isTrigger = true;
            _hitboxCollider.center = localCenter;
            _hitboxCollider.size = size;
        }

        SetActiveHitbox(false);
    }

    public void SetActiveHitbox(bool isActive)
    {
        if (isActive)
        {
            _hasHitThisSwing = false;
        }

        if (_hitboxCollider != null)
        {
            _hitboxCollider.enabled = isActive;
        }

        if (gameObject.activeSelf != isActive)
        {
            gameObject.SetActive(isActive);
        }
    }
    #endregion

    #region Private Methods
    private void ResolveComponents()
    {
        if (_owner == null)
        {
            _owner = GetComponentInParent<Enemy>();
        }

        if (_hitboxCollider == null)
        {
            _hitboxCollider = GetComponent<BoxCollider>();
        }

        if (_hitboxCollider != null)
        {
            _hitboxCollider.isTrigger = true;
        }
    }

    private void TryDealDamage(Collider other)
    {
        if (_hasHitThisSwing || _owner == null || _owner.IsDead || other == null)
        {
            return;
        }

        Player player = other.TryGetComponent(out Player directPlayer)
            ? directPlayer
            : other.GetComponentInParent<Player>();

        if (player == null || player.IsDead)
        {
            return;
        }

        _hasHitThisSwing = true;
        player.TakeDamage(_owner.AttackDamage);
    }
    #endregion
}
