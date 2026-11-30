using UnityEngine;

public class PlayerHudUI : MonoBehaviour
{
    #region Fields & Properties
    [field: Header("References")]
    [field: SerializeField] public Player Player { get; private set; }
    [field: SerializeField] public WeaponHolder WeaponHolder { get; private set; }

    [field: Header("HUD Settings")]
    [field: SerializeField] public UnityEngine.UI.Image.FillMethod HpFillMethod { get; private set; } = UnityEngine.UI.Image.FillMethod.Horizontal;
    [field: SerializeField] public float SmoothFillSpeed { get; private set; } = 8f;
    [field: SerializeField] public float LowHpThreshold { get; private set; } = 0.3f;
    [field: SerializeField] public Color NormalHpColor { get; private set; } = new Color(0.90f, 0.22f, 0.27f, 1f);
    [field: SerializeField] public Color LowHpColor { get; private set; } = new Color(1f, 0.14f, 0.18f, 1f);
    [field: SerializeField] public float PulseScale { get; private set; } = 1.12f;
    [field: SerializeField] public float PulseRecoverSpeed { get; private set; } = 10f;

    [Header("UI Elements")]
    [SerializeField] private UnityEngine.UI.Image _hpFillImage;
    [SerializeField] private UnityEngine.UI.Text _hpText;
    [SerializeField] private UnityEngine.UI.Text _goldText;
    [SerializeField] private UnityEngine.UI.Text _bowText;
    [SerializeField] private UnityEngine.UI.Text _arrowText;

    [Header("Feedback Targets")]
    [SerializeField] private RectTransform _hpPulseTarget;
    [SerializeField] private RectTransform _goldPulseTarget;

    private const float MinFill = 0f;
    private const float MaxFill = 1f;
    private const float FillSnapThreshold = 0.001f;
    private const float ScaleSnapThreshold = 0.001f;
    private const int ZeroHealth = 0;
    private const int UninitializedValue = -1;

    private const string HpFormat = "{0}/{1}";
    private const string GoldFormat = "{0:N0}";
    private const string EmptyNamePlaceholder = "-";
    private const string CloneSuffix = "(Clone)";

    private float _targetHpFill = MaxFill;
    private int _lastObservedHp = UninitializedValue;
    private int _lastObservedMaxHp = UninitializedValue;
    private int _lastObservedGold = UninitializedValue;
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
        RecoverPulseScale(_hpPulseTarget);
        RecoverPulseScale(_goldPulseTarget);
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
        bool didHpChange = _lastObservedHp != UninitializedValue && clampedCurrent != _lastObservedHp;

        _lastObservedHp = clampedCurrent;
        _lastObservedMaxHp = clampedMax;
        _targetHpFill = clampedMax > ZeroHealth
            ? Mathf.Clamp01((float)clampedCurrent / clampedMax)
            : MinFill;

        if (_hpText != null)
        {
            _hpText.text = string.Format(HpFormat, clampedCurrent, clampedMax);
        }

        UpdateHpColor();

        if (didHpChange)
        {
            TriggerPulse(_hpPulseTarget);
        }
    }

    public void UpdateGold(int gold)
    {
        bool didGoldChange = _lastObservedGold != UninitializedValue && gold != _lastObservedGold;
        _lastObservedGold = gold;

        if (_goldText != null)
        {
            _goldText.text = string.Format(GoldFormat, gold);
        }

        if (didGoldChange)
        {
            TriggerPulse(_goldPulseTarget);
        }
    }

    public void UpdateBow(BowSO bowData)
    {
        if (_bowText == null)
        {
            return;
        }

        _bowText.text = bowData != null ? CleanAssetName(bowData.name) : EmptyNamePlaceholder;
    }

    public void UpdateArrow(GameObject arrowPrefab)
    {
        if (_arrowText == null)
        {
            return;
        }

        _arrowText.text = arrowPrefab != null ? CleanAssetName(arrowPrefab.name) : EmptyNamePlaceholder;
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
        _hpFillImage.fillMethod = HpFillMethod;
        _hpFillImage.fillOrigin = HpFillMethod == UnityEngine.UI.Image.FillMethod.Horizontal
            ? (int)UnityEngine.UI.Image.OriginHorizontal.Left
            : (int)UnityEngine.UI.Image.OriginVertical.Bottom;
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

    private void UpdateHpColor()
    {
        if (_hpFillImage == null)
        {
            return;
        }

        _hpFillImage.color = _targetHpFill <= LowHpThreshold ? LowHpColor : NormalHpColor;
    }

    private void SnapHpFill()
    {
        if (_hpFillImage != null)
        {
            _hpFillImage.fillAmount = _targetHpFill;
            UpdateHpColor();
        }
    }

    private void TriggerPulse(RectTransform target)
    {
        if (target == null)
        {
            return;
        }

        target.localScale = Vector3.one * PulseScale;
    }

    private void RecoverPulseScale(RectTransform target)
    {
        if (target == null)
        {
            return;
        }

        if ((target.localScale - Vector3.one).sqrMagnitude <= ScaleSnapThreshold * ScaleSnapThreshold)
        {
            target.localScale = Vector3.one;
            return;
        }

        target.localScale = Vector3.Lerp(target.localScale, Vector3.one, PulseRecoverSpeed * Time.deltaTime);
    }

    private static string CleanAssetName(string rawName)
    {
        return string.IsNullOrEmpty(rawName)
            ? EmptyNamePlaceholder
            : rawName.Replace(CloneSuffix, string.Empty).Trim();
    }
    #endregion
}
