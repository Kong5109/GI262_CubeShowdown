using UnityEngine;
using UnityEngine.Rendering;

public class MainMenuUI : MonoBehaviour
{
    #region Fields & Properties
    [field: Header("References")]
    [field: SerializeField] public InputManager InputManager { get; private set; }

    [field: Header("Settings")]
    [field: SerializeField] public bool OpenOnStart { get; private set; } = true;
    [field: SerializeField] public bool PauseTimeWhenOpen { get; private set; } = true;
    [field: SerializeField] public float FadeDuration { get; private set; } = 0.4f;

    [Header("UI & Blur")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private Volume _blurVolume;
    [SerializeField] private UnityEngine.UI.Button _playButton;
    [SerializeField] private UnityEngine.UI.Button _exitButton;

    public bool IsOpen { get; private set; }

    private const float HiddenAlpha = 0f;
    private const float VisibleAlpha = 1f;
    private const float PausedTimeScale = 0f;
    private const float NormalTimeScale = 1f;
    private const float MinFadeDuration = 0.01f;
    private const float AlphaSnapThreshold = 0.001f;

    private float _currentAlpha;
    private float _targetAlpha;
    private bool _isFading;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        ResolveReferences();
        ApplyVisualState(HiddenAlpha);
    }

    private void OnEnable()
    {
        SubscribeEvents();
    }

    private void Start()
    {
        if (OpenOnStart)
        {
            OpenMenu();
        }
        else
        {
            SetImmediateClosed();
        }
    }

    private void Update()
    {
        UpdateFade();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }

    private void OnDestroy()
    {
        if (PauseTimeWhenOpen)
        {
            Time.timeScale = NormalTimeScale;
        }
    }
    #endregion

    #region Public Methods
    public void OpenMenu()
    {
        IsOpen = true;
        _targetAlpha = VisibleAlpha;
        _isFading = true;

        if (_canvasGroup != null)
        {
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;
        }

        if (PauseTimeWhenOpen)
        {
            Time.timeScale = PausedTimeScale;
        }
    }

    public void CloseMenu()
    {
        IsOpen = false;
        _targetAlpha = HiddenAlpha;
        _isFading = true;

        if (_canvasGroup != null)
        {
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
        }

        if (PauseTimeWhenOpen)
        {
            Time.timeScale = NormalTimeScale;
        }
    }

    public void ToggleMenu()
    {
        if (IsOpen)
        {
            CloseMenu();
            return;
        }

        OpenMenu();
    }

    public void ExitGame()
    {
        if (PauseTimeWhenOpen)
        {
            Time.timeScale = NormalTimeScale;
        }

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    #endregion

    #region Private Methods
    private void ResolveReferences()
    {
        if (InputManager == null)
        {
            InputManager = FindAnyObjectByType<InputManager>();
        }

        if (_canvasGroup == null)
        {
            _canvasGroup = GetComponentInChildren<CanvasGroup>();
        }
    }

    private void SubscribeEvents()
    {
        if (InputManager != null)
        {
            InputManager.OnPausePressed += HandlePausePressed;
        }

        if (_playButton != null)
        {
            _playButton.onClick.AddListener(HandlePlayClicked);
        }

        if (_exitButton != null)
        {
            _exitButton.onClick.AddListener(HandleExitClicked);
        }
    }

    private void UnsubscribeEvents()
    {
        if (InputManager != null)
        {
            InputManager.OnPausePressed -= HandlePausePressed;
        }

        if (_playButton != null)
        {
            _playButton.onClick.RemoveListener(HandlePlayClicked);
        }

        if (_exitButton != null)
        {
            _exitButton.onClick.RemoveListener(HandleExitClicked);
        }
    }

    private void HandlePlayClicked()
    {
        SoundManager.Instance?.Play(SoundType.UISelectDefault);
        CloseMenu();
    }

    private void HandleExitClicked()
    {
        SoundManager.Instance?.Play(SoundType.UISelectDefault);
        ExitGame();
    }

    private void HandlePausePressed()
    {
        ToggleMenu();
    }

    private void SetImmediateClosed()
    {
        IsOpen = false;
        _targetAlpha = HiddenAlpha;
        _isFading = false;
        ApplyVisualState(HiddenAlpha);

        if (_canvasGroup != null)
        {
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
        }
    }

    private void UpdateFade()
    {
        if (!_isFading)
        {
            return;
        }

        float duration = Mathf.Max(MinFadeDuration, FadeDuration);
        float step = Time.unscaledDeltaTime / duration;
        _currentAlpha = Mathf.MoveTowards(_currentAlpha, _targetAlpha, step);
        ApplyVisualState(_currentAlpha);

        if (Mathf.Abs(_currentAlpha - _targetAlpha) <= AlphaSnapThreshold)
        {
            _currentAlpha = _targetAlpha;
            ApplyVisualState(_currentAlpha);
            _isFading = false;
        }
    }

    private void ApplyVisualState(float alpha)
    {
        _currentAlpha = Mathf.Clamp01(alpha);

        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = _currentAlpha;
        }

        if (_blurVolume != null)
        {
            _blurVolume.weight = _currentAlpha;
        }
    }
    #endregion
}
