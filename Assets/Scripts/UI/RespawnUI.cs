using UnityEngine;

public class RespawnUI : MonoBehaviour
{
    #region Fields & Properties
    [field: Header("References")]
    [field: SerializeField] public Player Player { get; private set; }
    [field: SerializeField] public WaveManager WaveManager { get; private set; }

    [field: Header("Settings")]
    [field: SerializeField] public float RespawnDuration { get; private set; } = 3f;

    [Header("UI Elements")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private UnityEngine.UI.Text _titleText;
    [SerializeField] private UnityEngine.UI.Text _countdownText;

    private const float HiddenAlpha = 0f;
    private const float VisibleAlpha = 1f;
    private const float ZeroTime = 0f;
    private const string DefaultTitle = "YOU DIED";
    private const string CountdownFormat = "Respawning in {0}...";

    private float _remainingTime;
    private bool _isCountingDown;
    private int _lastDisplayedSeconds = -1;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        ResolveReferences();
        SetVisible(false);
    }

    private void OnEnable()
    {
        if (Player != null)
        {
            Player.OnDied += HandlePlayerDied;
        }
    }

    private void Update()
    {
        if (!_isCountingDown)
        {
            return;
        }

        _remainingTime -= Time.deltaTime;
        if (_remainingTime <= ZeroTime)
        {
            CompleteRespawn();
            return;
        }

        UpdateCountdownText();
    }

    private void OnDisable()
    {
        if (Player != null)
        {
            Player.OnDied -= HandlePlayerDied;
        }
    }
    #endregion

    #region Public Methods
    public void StartRespawnCountdown()
    {
        _remainingTime = Mathf.Max(ZeroTime, RespawnDuration);
        _lastDisplayedSeconds = -1;
        _isCountingDown = true;

        if (_titleText != null)
        {
            _titleText.text = DefaultTitle;
        }

        SetVisible(true);
        UpdateCountdownText();
    }
    #endregion

    #region Private Methods
    private void ResolveReferences()
    {
        if (Player == null)
        {
            Player = FindAnyObjectByType<Player>();
        }

        if (WaveManager == null)
        {
            WaveManager = FindAnyObjectByType<WaveManager>();
        }

        if (_canvasGroup == null)
        {
            _canvasGroup = GetComponentInChildren<CanvasGroup>();
        }
    }

    private void HandlePlayerDied()
    {
        WaveManager?.ResetCurrentWaveOnPlayerDeath();
        StartRespawnCountdown();
    }

    private void UpdateCountdownText()
    {
        int seconds = Mathf.CeilToInt(_remainingTime);
        if (seconds == _lastDisplayedSeconds)
        {
            return;
        }

        _lastDisplayedSeconds = seconds;
        if (_countdownText != null)
        {
            _countdownText.text = string.Format(CountdownFormat, seconds);
        }
    }

    private void CompleteRespawn()
    {
        _isCountingDown = false;
        SetVisible(false);
        Player?.Respawn();
    }

    private void SetVisible(bool isVisible)
    {
        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = isVisible ? VisibleAlpha : HiddenAlpha;
            _canvasGroup.interactable = isVisible;
            _canvasGroup.blocksRaycasts = isVisible;
        }
    }
    #endregion
}
