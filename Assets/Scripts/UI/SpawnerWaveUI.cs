using UnityEngine;

public class SpawnerWaveUI : MonoBehaviour
{
    #region Fields & Properties
    [field: Header("References")]
    [field: SerializeField] public WaveManager WaveManager { get; private set; }

    [Header("UI & Decal")]
    [SerializeField] private UnityEngine.UI.Text _waveText;
    [SerializeField] private UnityEngine.UI.Text _statusText;
    [SerializeField] private GameObject _decalObject;

    [Header("Colors")]
    [SerializeField] private Color _readyColor = new Color(0.96f, 0.78f, 0.28f, 1f);
    [SerializeField] private Color _activeColor = new Color(0.95f, 0.30f, 0.30f, 1f);

    private const string WaveFormat = "WAVE {0}";
    private const string ReadyStatus = "READY";
    private const string ActiveStatus = "IN PROGRESS";

    private Camera _cachedCamera;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        ResolveReferences();
        _cachedCamera = Camera.main;
    }

    private void OnEnable()
    {
        SubscribeEvents();
        RefreshState();
    }

    private void Start()
    {
        RefreshState();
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
    public void RefreshState()
    {
        ResolveReferences();
        if (WaveManager == null)
        {
            return;
        }

        UpdateWaveDisplay(WaveManager.CurrentWave, !WaveManager.CanStartNextWave);
        SetDecalVisible(WaveManager.CanStartNextWave);
    }
    #endregion

    #region Private Methods
    private void ResolveReferences()
    {
        if (WaveManager == null)
        {
            WaveManager = GetComponentInParent<WaveManager>();
        }
    }

    private void SubscribeEvents()
    {
        if (WaveManager == null)
        {
            return;
        }

        WaveManager.OnWaveStarted += HandleWaveStarted;
        WaveManager.OnWaveCleared += HandleWaveCleared;
    }

    private void UnsubscribeEvents()
    {
        if (WaveManager == null)
        {
            return;
        }

        WaveManager.OnWaveStarted -= HandleWaveStarted;
        WaveManager.OnWaveCleared -= HandleWaveCleared;
    }

    private void HandleWaveStarted(int wave)
    {
        UpdateWaveDisplay(wave, true);
        SetDecalVisible(false);
    }

    private void HandleWaveCleared(int wave)
    {
        UpdateWaveDisplay(wave, false);
        SetDecalVisible(true);
    }

    private void UpdateWaveDisplay(int wave, bool isWaveActive)
    {
        if (_waveText != null)
        {
            _waveText.text = string.Format(WaveFormat, wave);
        }

        if (_statusText != null)
        {
            _statusText.text = isWaveActive ? ActiveStatus : ReadyStatus;
            _statusText.color = isWaveActive ? _activeColor : _readyColor;
        }
    }

    private void SetDecalVisible(bool isVisible)
    {
        if (_decalObject != null && _decalObject.activeSelf != isVisible)
        {
            _decalObject.SetActive(isVisible);
        }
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
