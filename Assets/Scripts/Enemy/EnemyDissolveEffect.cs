using UnityEngine;

public class EnemyDissolveEffect : MonoBehaviour
{
    #region Fields & Properties
    [field: Header("References")]
    [field: SerializeField] public Enemy Enemy { get; private set; }

    [field: Header("Dissolve Settings")]
    [field: SerializeField] public float DissolveDelay { get; private set; } = 2.0f;
    [field: SerializeField] public float DissolveDuration { get; private set; } = 2.0f;

    private const float MinDissolveAmount = 0f;
    private const float MaxDissolveAmount = 1f;
    private const float MinDuration = 0.01f;
    private const float InitialTimer = 0f;

    private static readonly int DissolveAmountId = Shader.PropertyToID("_DissolveAmount");

    private Renderer[] _renderers;
    private MaterialPropertyBlock _propertyBlock;
    private bool _isDissolving;
    private float _elapsedTime;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        ResolveReferences();
        _propertyBlock = new MaterialPropertyBlock();
        ApplyDissolveAmount(MinDissolveAmount);
    }

    private void OnEnable()
    {
        if (Enemy != null)
        {
            Enemy.OnDied += HandleEnemyDied;
        }
    }

    private void Update()
    {
        if (!_isDissolving)
        {
            return;
        }

        _elapsedTime += Time.deltaTime;
        if (_elapsedTime < DissolveDelay)
        {
            return;
        }

        float duration = Mathf.Max(MinDuration, DissolveDuration);
        float progress = Mathf.Clamp01((_elapsedTime - DissolveDelay) / duration);
        ApplyDissolveAmount(progress);

        if (progress >= MaxDissolveAmount)
        {
            _isDissolving = false;
        }
    }

    private void OnDisable()
    {
        if (Enemy != null)
        {
            Enemy.OnDied -= HandleEnemyDied;
        }
    }
    #endregion

    #region Public Methods
    public void StartDissolve()
    {
        _elapsedTime = InitialTimer;
        _isDissolving = true;
    }
    #endregion

    #region Private Methods
    private void ResolveReferences()
    {
        if (Enemy == null)
        {
            Enemy = GetComponentInParent<Enemy>();
        }

        _renderers = GetComponentsInChildren<Renderer>(true);
    }

    private void HandleEnemyDied(Enemy _)
    {
        StartDissolve();
    }

    private void ApplyDissolveAmount(float amount)
    {
        if (_renderers == null || _propertyBlock == null)
        {
            return;
        }

        for (int i = 0; i < _renderers.Length; i++)
        {
            Renderer r = _renderers[i];
            if (r == null)
            {
                continue;
            }

            r.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetFloat(DissolveAmountId, amount);
            r.SetPropertyBlock(_propertyBlock);
        }
    }
    #endregion
}
