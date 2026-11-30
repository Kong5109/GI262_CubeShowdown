using UnityEngine;

public class PlayerHudUI : MonoBehaviour
{
    #region Fields & Properties
    [field: Header("References")]
    [field: SerializeField] public Player Player { get; private set; }
    [field: SerializeField] public WeaponHolder WeaponHolder { get; private set; }

    [field: Header("HUD Settings")]
    [field: SerializeField] public float SmoothFillSpeed { get; private set; } = 8f;

    [Header("UI Elements")]
    [SerializeField] private UnityEngine.UI.Image _hpFillImage;
    [SerializeField] private UnityEngine.UI.Text _hpText;
    [SerializeField] private UnityEngine.UI.Text _goldText;
    [SerializeField] private UnityEngine.UI.Text _bowText;
    [SerializeField] private UnityEngine.UI.Text _arrowText;

    private const float MinFill = 0f;
    private const float MaxFill = 1f;
    private const float FillSnapThreshold = 0.001f;
    private const int ZeroHealth = 0;

    private const string HpFormat = "{0}/{1}";
    private const string GoldFormat = "Gold: {0} G";
    private const string BowFormat = "Bow: {0}";
    private const string ArrowFormat = "Arrow: {0}";
    private const string EmptyNamePlaceholder = "-";
    private const string CloneSuffix = "(Clone)";

    private float _targetHpFill = MaxFill;
    private int _lastObservedHp = -1;
    private int _lastObservedMaxHp = -1;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        ResolveReferences();
        ConfigureHpFillImage();
    }

    private void OnEnable()
    {
        SubscribeEvents();
        RefreshAll();
    }

    private void Start()
    {
        RefreshAll();
        SnapHpFill();
    }

    private void Update()
    {
        SyncHealthIfChangedExternally();
        UpdateSmoothHpFill();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }
    #endregion

    #region Public Methods
    public void RefreshAll()
    {
        ResolveReferences();

        if (Player != null)
        {
            UpdateHealth(Player.CurrentHP, Player.MaxHP);
            UpdateGold(Player.Gold);
        }

        if (WeaponHolder != null)
        {
            UpdateBow(WeaponHolder.BowData);
            UpdateArrow(WeaponHolder.ArrowPrefab);
        }
    }

    public void UpdateHealth(int currentHp, int maxHp)
    {
        int clampedMax = Mathf.Max(ZeroHealth, maxHp);
        int clampedCurrent = Mathf.Clamp(currentHp, ZeroHealth, clampedMax);

        _lastObservedHp = clampedCurrent;
        _lastObservedMaxHp = clampedMax;
        _targetHpFill = clampedMax > ZeroHealth
            ? Mathf.Clamp01((float)clampedCurrent / clampedMax)
            : MinFill;

        if (_hpText != null)
        {
            _hpText.text = string.Format(HpFormat, clampedCurrent, clampedMax);
        }
    }

    public void UpdateGold(int gold)
    {
        if (_goldText != null)
        {
            _goldText.text = string.Format(GoldFormat, gold);
        }
    }

    public void UpdateBow(BowSO bowData)
    {
        if (_bowText == null)
        {
            return;
        }

        string bowName = bowData != null ? CleanAssetName(bowData.name) : EmptyNamePlaceholder;
        _bowText.text = string.Format(BowFormat, bowName);
    }

    public void UpdateArrow(GameObject arrowPrefab)
    {
        if (_arrowText == null)
        {
            return;
        }

        string arrowName = arrowPrefab != null ? CleanAssetName(arrowPrefab.name) : EmptyNamePlaceholder;
        _arrowText.text = string.Format(ArrowFormat, arrowName);
    }
    #endregion

    #region Private Methods
    private void ResolveReferences()
    {
        if (Player == null)
        {
            Player = FindAnyObjectByType<Player>();
        }

        if (WeaponHolder == null && Player != null)
        {
            WeaponHolder = Player.WeaponHolder != null
                ? Player.WeaponHolder
                : Player.GetComponentInChildren<WeaponHolder>();
        }
    }

    private void ConfigureHpFillImage()
    {
        if (_hpFillImage == null)
        {
            return;
        }

        _hpFillImage.type = UnityEngine.UI.Image.Type.Filled;
        _hpFillImage.fillMethod = UnityEngine.UI.Image.FillMethod.Vertical;
        _hpFillImage.fillOrigin = (int)UnityEngine.UI.Image.OriginVertical.Bottom;
    }

    private void SubscribeEvents()
    {
        if (Player != null)
        {
            Player.OnHealthChanged += UpdateHealth;
            Player.OnGoldChanged += UpdateGold;
        }

        if (WeaponHolder != null)
        {
            WeaponHolder.OnBowChanged += UpdateBow;
            WeaponHolder.OnArrowChanged += UpdateArrow;
        }
    }

    private void UnsubscribeEvents()
    {
        if (Player != null)
        {
            Player.OnHealthChanged -= UpdateHealth;
            Player.OnGoldChanged -= UpdateGold;
        }

        if (WeaponHolder != null)
        {
            WeaponHolder.OnBowChanged -= UpdateBow;
            WeaponHolder.OnArrowChanged -= UpdateArrow;
        }
    }

    private void SyncHealthIfChangedExternally()
    {
        if (Player == null)
        {
            return;
        }

        if (Player.CurrentHP != _lastObservedHp || Player.MaxHP != _lastObservedMaxHp)
        {
            UpdateHealth(Player.CurrentHP, Player.MaxHP);
        }
    }

    private void UpdateSmoothHpFill()
    {
        if (_hpFillImage == null)
        {
            return;
        }

        if (Mathf.Abs(_hpFillImage.fillAmount - _targetHpFill) <= FillSnapThreshold)
        {
            _hpFillImage.fillAmount = _targetHpFill;
            return;
        }

        _hpFillImage.fillAmount = Mathf.Lerp(_hpFillImage.fillAmount, _targetHpFill, SmoothFillSpeed * Time.deltaTime);
    }

    private void SnapHpFill()
    {
        if (_hpFillImage != null)
        {
            _hpFillImage.fillAmount = _targetHpFill;
        }
    }

    private static string CleanAssetName(string rawName)
    {
        return string.IsNullOrEmpty(rawName)
            ? EmptyNamePlaceholder
            : rawName.Replace(CloneSuffix, string.Empty).Trim();
    }
    #endregion
}
