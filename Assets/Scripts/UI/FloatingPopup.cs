using UnityEngine;

public class FloatingPopup : MonoBehaviour
{
    #region Fields & Properties
    [field: Header("Motion & Lifetime")]
    [field: SerializeField] public float FloatSpeed { get; private set; } = 1.5f;
    [field: SerializeField] public float Lifetime { get; private set; } = 0.9f;
    [field: SerializeField] public float FadeDuration { get; private set; } = 0.35f;
    [field: SerializeField] public float HorizontalJitter { get; private set; } = 0.35f;

    [Header("UI References")]
    [SerializeField] private UnityEngine.UI.Text _popupText;
    [SerializeField] private CanvasGroup _canvasGroup;

    private const float MinElapsed = 0f;
    private const float FullAlpha = 1f;
    private const float MinAlpha = 0f;

    private float _elapsedTime;
    private Vector3 _driftDirection;
    private Camera _cachedCamera;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        ResolveComponents();
        _cachedCamera = Camera.main;
    }

    private void Update()
    {
        _elapsedTime += Time.deltaTime;
        transform.position += (Vector3.up * FloatSpeed + _driftDirection) * Time.deltaTime;
        UpdateFade();

        if (_elapsedTime >= Lifetime)
        {
            Destroy(gameObject);
        }
    }

    private void LateUpdate()
    {
        FaceCamera();
    }
    #endregion

    #region Public Methods
    public void Setup(string message, Color color)
    {
        ResolveComponents();
        _elapsedTime = MinElapsed;
        _driftDirection = new Vector3(
            Random.Range(-HorizontalJitter, HorizontalJitter),
            MinElapsed,
            Random.Range(-HorizontalJitter, HorizontalJitter));

        if (_popupText != null)
        {
            _popupText.text = message;
            _popupText.color = color;
        }

        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = FullAlpha;
        }
    }
    #endregion

    #region Private Methods
    private void ResolveComponents()
    {
        if (_popupText == null)
        {
            _popupText = GetComponentInChildren<UnityEngine.UI.Text>();
        }

        if (_canvasGroup == null)
        {
            _canvasGroup = GetComponent<CanvasGroup>();
        }
    }

    private void UpdateFade()
    {
        if (_canvasGroup == null || FadeDuration <= MinElapsed)
        {
            return;
        }

        float fadeStart = Mathf.Max(MinElapsed, Lifetime - FadeDuration);
        if (_elapsedTime <= fadeStart)
        {
            _canvasGroup.alpha = FullAlpha;
            return;
        }

        float fadeProgress = (_elapsedTime - fadeStart) / FadeDuration;
        _canvasGroup.alpha = Mathf.Lerp(FullAlpha, MinAlpha, fadeProgress);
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
