using System;
using UnityEngine;

public class WeaponHolder : MonoBehaviour
{
    #region Fields & Properties
    [field: Header("Data")]
    [field: SerializeField] public BowSO BowData { get; private set; }
    [field: SerializeField] public GameObject ArrowPrefab { get; private set; }

    [field: Header("Reference")]
    [field: SerializeField] public Bow Bow { get; private set; }
    [field: SerializeField] public Player Player { get; private set; }

    public event Action<BowSO> OnBowChanged;
    public event Action<GameObject> OnArrowChanged;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        if (Bow != null && BowData != null)
        {
            Bow.SetUp(BowData);
        }
    }
    #endregion

    #region Public Methods
    public void Shoot()
    {
        if (Bow == null) return;

        if (BowData != null)
        {
            Bow.SetUp(BowData);
        }

        Bow.Shoot(ArrowPrefab);
    }

    public void SetArrowPrefab(GameObject arrowPrefab)
    {
        if (arrowPrefab == null)
        {
            return;
        }

        ArrowPrefab = arrowPrefab;
        OnArrowChanged?.Invoke(ArrowPrefab);
    }

    public void SetBowData(BowSO bowData)
    {
        if (bowData == null)
        {
            return;
        }

        BowData = bowData;
        if (Bow != null)
        {
            Bow.SetUp(BowData);
        }

        OnBowChanged?.Invoke(BowData);
    }
    #endregion

    #region Private Methods
    #endregion
}
