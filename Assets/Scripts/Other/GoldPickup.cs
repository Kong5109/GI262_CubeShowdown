using UnityEngine;

[RequireComponent(typeof(Collider))]
public class GoldPickup : MonoBehaviour
{
    #region Fields & Properties
    [field: Header("Rewards")]
    [field: SerializeField] public int GoldAmount { get; private set; } = 10;

    [field: Header("Pickup Behavior")]
    [field: SerializeField] public float MagnetRange { get; private set; } = 3f;
    [field: SerializeField] public float MagnetSpeed { get; private set; } = 8f;
    [field: SerializeField] public float RotateSpeed { get; private set; } = 90f;

    private const int MinGoldAmount = 0;
    private const float NoMagnetRange = 0f;
    private const float NoRotateSpeed = 0f;

    private Collider _triggerCollider;
    private Player _targetPlayer;
    private bool _isCollected;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        EnsureTriggerCollider();
    }

    private void Reset()
    {
        EnsureTriggerCollider();
    }

    private void Update()
    {
        if (_isCollected)
        {
            return;
        }

        RotateVisual();
        MoveTowardPlayerInRange();
    }

    private void OnTriggerEnter(Collider other)
    {
        TryCollect(other);
    }
    #endregion

    #region Public Methods
    public void SetGoldAmount(int amount)
    {
        GoldAmount = Mathf.Max(MinGoldAmount, amount);
    }
    #endregion

    #region Private Methods
    private void EnsureTriggerCollider()
    {
        if (_triggerCollider == null)
        {
            _triggerCollider = GetComponent<Collider>();
        }

        if (_triggerCollider != null)
        {
            _triggerCollider.isTrigger = true;
        }
    }

    private void RotateVisual()
    {
        if (RotateSpeed <= NoRotateSpeed)
        {
            return;
        }

        transform.Rotate(Vector3.up, RotateSpeed * Time.deltaTime, Space.World);
    }

    private void MoveTowardPlayerInRange()
    {
        if (MagnetRange <= NoMagnetRange)
        {
            return;
        }

        if (_targetPlayer == null || !_targetPlayer.gameObject.activeInHierarchy)
        {
            _targetPlayer = FindNearestPlayerInRange();
        }

        if (_targetPlayer == null)
        {
            return;
        }

        float sqrRange = MagnetRange * MagnetRange;
        Vector3 targetPosition = _targetPlayer.transform.position;
        if ((targetPosition - transform.position).sqrMagnitude > sqrRange)
        {
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, MagnetSpeed * Time.deltaTime);
    }

    private Player FindNearestPlayerInRange()
    {
        Player[] players = FindObjectsByType<Player>(FindObjectsSortMode.None);
        Player nearestPlayer = null;
        float closestSqrDistance = MagnetRange * MagnetRange;

        for (int i = 0; i < players.Length; i++)
        {
            Player player = players[i];
            if (player == null || !player.gameObject.activeInHierarchy)
            {
                continue;
            }

            float sqrDistance = (player.transform.position - transform.position).sqrMagnitude;
            if (sqrDistance <= closestSqrDistance)
            {
                closestSqrDistance = sqrDistance;
                nearestPlayer = player;
            }
        }

        return nearestPlayer;
    }

    private void TryCollect(Collider other)
    {
        if (_isCollected || other == null)
        {
            return;
        }

        Player player = ResolvePlayer(other);
        if (player == null)
        {
            return;
        }

        _isCollected = true;
        if (GoldAmount > MinGoldAmount)
        {
            player.AddGold(GoldAmount);
            SoundManager.Instance?.Play(SoundType.CoinGet);
            FloatingPopupManager.Instance?.ShowGold(transform.position, GoldAmount);
        }

        Destroy(gameObject);
    }

    private static Player ResolvePlayer(Collider other)
    {
        return other.TryGetComponent(out Player directPlayer)
            ? directPlayer
            : other.GetComponentInParent<Player>();
    }
    #endregion
}
