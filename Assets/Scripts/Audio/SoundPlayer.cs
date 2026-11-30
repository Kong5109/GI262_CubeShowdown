using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
    #region Fields & Properties
    [field: Header("Sound Settings")]
    [field: SerializeField] public SoundType DefaultSound { get; private set; } = SoundType.UISelectDefault;
    [field: SerializeField] public bool PlayOnEnable { get; private set; } = false;
    [field: SerializeField] public bool Use3DPosition { get; private set; } = false;
    #endregion

    #region Unity Lifecycle
    private void OnEnable()
    {
        if (PlayOnEnable)
        {
            Play();
        }
    }
    #endregion

    #region Public Methods
    public void Play()
    {
        PlaySound(DefaultSound);
    }

    public void PlayAtSelfPosition()
    {
        SoundManager.Instance?.PlayAtPosition(DefaultSound, transform.position);
    }

    public void PlaySound(SoundType type)
    {
        if (Use3DPosition)
        {
            SoundManager.Instance?.PlayAtPosition(type, transform.position);
            return;
        }

        SoundManager.Instance?.Play(type);
    }
    #endregion

    #region Private Methods
    #endregion
}
