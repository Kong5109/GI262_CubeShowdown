using UnityEngine;

public class EnemyHealthBarUI : MonoBehaviour
{
    #region Fields & Properties
    [field: Header("References")]
    [field: SerializeField] public Enemy Enemy { get; private set; }

    [field: Header("Settings")]
    [field: SerializeField] public float SmoothFillSpeed { get; private set; } = 10f;
    [field: SerializeField] public bool HideWhenFull { get; private set; } = false;

    [Header("UI Elements")]
    [SerializeField] private UnityEngine.UI.Image _fillImage;
    [SerializeField] private CanvasGroup _canvasGroup;

    private const float MinFill = 0f;
    private const float MaxFill = 1f;
    private const float FillSnapThreshold = 0.001f;
    private const float FullAlpha = 1f;
    private const float HiddenAlpha = 0f;
    private const int ZeroHealth = 0;

    private float _targetFill = MaxFill;
    private Camera _cachedCamera;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        ResolveReferences();
        ConfigureFillImage();
        _cachedCamera = Camera.main;
    }

    private void OnEnable()
    {
        SubscribeEvents();
        RefreshImmediate();
    }

    private void Start()
    {
        RefreshImmediate();
    }

    private void Update()
    {
        UpdateSmoothFill();
    }

    private void LateUpdate()
    {
        FaceCamera();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }
    #endregion

    #region Public Methods
    public void RefreshImmediate()
    {
        ResolveReferences();
        if (Enemy == null)
        {
            return;
        }

        int maxHp = Enemy.MaxHP > ZeroHealth ? Enemy.MaxHP : Enemy.HP;
        HandleHealthChanged(Enemy.HP, maxHp);

        if (_fillImage != null)
        {
            _fillImage.fillAmount = _targetFill;
        }
    }
    #endregion

    #region Private Methods
    private void ResolveReferences()
    {
        if (Enemy == null)
        {
            Enemy = GetComponentInParent<Enemy>();
        }

        if (_canvasGroup == null)
        {
            _canvasGroup = GetComponent<CanvasGroup>();
        }
    }

    private void ConfigureFillImage()
    {
        if (_fillImage == null)
        {
            return;
        }

        _fillImage.type = UnityEngine.UI.Image.Type.Filled;
        _fillImage.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
        _fillImage.fillOrigin = (int)UnityEngine.UI.Image.OriginHorizontal.Left;
    }

    private void SubscribeEvents()
    {
        if (Enemy != null)
        {
            Enemy.OnHealthChanged += HandleHealthChanged;
        }
    }

    private void UnsubscribeEvents()
    {
        if (Enemy != null)
        {
            Enemy.OnHealthChanged -= HandleHealthChanged;
        }
    }

    private void HandleHealthChanged(int currentHp, int maxHp)
    {
        int clampedMax = Mathf.Max(ZeroHealth, maxHp);
        int clampedCurrent = Mathf.Clamp(currentHp, ZeroHealth, clampedMax);
        _targetFill = clampedMax > ZeroHealth
            ? Mathf.Clamp01((float)clampedCurrent / clampedMax)
            : MinFill;

        UpdateVisibility();
    }

    private void UpdateVisibility()
    {
        if (_canvasGroup == null)
        {
            return;
        }

        bool isDead = _targetFill <= MinFill + FillSnapThreshold;
        bool shouldHide = isDead || (HideWhenFull && _targetFill >= MaxFill - FillSnapThreshold);
        _canvasGroup.alpha = shouldHide ? HiddenAlpha : FullAlpha;
    }

    private void UpdateSmoothFill()
    {
        if (_fillImage == null)
        {
            return;
        }

        if (Mathf.Abs(_fillImage.fillAmount - _targetFill) <= FillSnapThreshold)
        {
            _fillImage.fillAmount = _targetFill;
            return;
        }

        _fillImage.fillAmount = Mathf.Lerp(_fillImage.fillAmount, _targetFill, SmoothFillSpeed * Time.deltaTime);
    }

    private void FaceCamera()
    {
        if (_cachedCamera == null)
        {
            _cachedCamera = Camera.main;
        }

        if (_cachedCamera == null)
        {
            return;
        }

        transform.rotation = _cachedCamera.transform.rotation;
    }
    #endregion
}
