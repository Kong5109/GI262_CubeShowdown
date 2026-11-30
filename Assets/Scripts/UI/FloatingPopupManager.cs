using UnityEngine;

public class FloatingPopupManager : MonoSingleton<FloatingPopupManager>
{
    #region Fields & Properties
    [field: Header("Prefab")]
    [field: SerializeField] public FloatingPopup PopupPrefab { get; private set; }

    [field: Header("Appearance")]
    [field: SerializeField] public Color DamageColor { get; private set; } = new Color(1f, 0.25f, 0.25f, 1f);
    [field: SerializeField] public Color GoldColor { get; private set; } = new Color(1f, 0.84f, 0.2f, 1f);
    [field: SerializeField] public Vector3 DefaultSpawnOffset { get; private set; } = new Vector3(0f, 1.4f, 0f);
    [field: SerializeField] public Vector3 SpawnRandomRadius { get; private set; } = new Vector3(0.6f, 0.35f, 0.6f);

    private const int MinDisplayAmount = 0;
    private const string DamageFormat = "-{0}";
    private const string GoldFormat = "+{0} G";
    private const string FallbackObjectName = "FloatingPopup";
    private const string FallbackFontName = "LegacyRuntime.ttf";
    private const int FallbackFontSize = 36;
    private const float FallbackWorldScale = 0.02f;
    private const float FallbackCanvasWidth = 240f;
    private const float FallbackCanvasHeight = 80f;
    private const int FallbackSortingOrder = 20;
    #endregion

    #region Unity Lifecycle
    #endregion

    #region Public Methods
    public void ShowDamage(Vector3 worldPosition, int damage)
    {
        if (damage <= MinDisplayAmount)
        {
            return;
        }

        SpawnPopup(worldPosition + DefaultSpawnOffset, string.Format(DamageFormat, damage), DamageColor);
    }

    public void ShowGold(Vector3 worldPosition, int amount)
    {
        if (amount <= MinDisplayAmount)
        {
            return;
        }

        SpawnPopup(worldPosition + DefaultSpawnOffset, string.Format(GoldFormat, amount), GoldColor);
    }
    #endregion

    #region Private Methods
    private void SpawnPopup(Vector3 position, string message, Color color)
    {
        Vector3 spawnPosition = GetRandomizedPosition(position);
        FloatingPopup popup = PopupPrefab != null
            ? Instantiate(PopupPrefab, spawnPosition, Quaternion.identity)
            : CreateFallbackPopup(spawnPosition);

        popup.Setup(message, color);
    }

    private Vector3 GetRandomizedPosition(Vector3 basePosition)
    {
        Vector3 randomOffset = new Vector3(
            Random.Range(-SpawnRandomRadius.x, SpawnRandomRadius.x),
            Random.Range(-SpawnRandomRadius.y, SpawnRandomRadius.y),
            Random.Range(-SpawnRandomRadius.z, SpawnRandomRadius.z));

        return basePosition + randomOffset;
    }

    private static FloatingPopup CreateFallbackPopup(Vector3 position)
    {
        GameObject root = new GameObject(FallbackObjectName, typeof(RectTransform));
        root.transform.position = position;
        root.transform.localScale = Vector3.one * FallbackWorldScale;

        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = FallbackSortingOrder;

        RectTransform rootRect = root.GetComponent<RectTransform>();
        rootRect.sizeDelta = new Vector2(FallbackCanvasWidth, FallbackCanvasHeight);

        root.AddComponent<CanvasGroup>();

        GameObject textObj = new GameObject(FallbackObjectName, typeof(RectTransform));
        textObj.transform.SetParent(root.transform, false);
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        UnityEngine.UI.Text text = textObj.AddComponent<UnityEngine.UI.Text>();
        text.font = Resources.GetBuiltinResource<Font>(FallbackFontName);
        text.fontSize = FallbackFontSize;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        return root.AddComponent<FloatingPopup>();
    }
    #endregion
}
