using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoSingleton<SoundManager>
{
    #region Fields & Properties
    [field: Header("Settings")]
    [field: SerializeField, Range(0f, 1f)] public float MasterVolume { get; private set; } = 1f;
    [field: SerializeField] public bool PlayBgmOnStart { get; private set; } = true;
    [field: SerializeField] public SoundType InitialBgm { get; private set; } = SoundType.BackgroundForest;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource _bgmSource;
    [SerializeField] private AudioSource _sfxSource;

    [Header("Sound Library")]
    [SerializeField] private List<SoundEntry> _sounds = new List<SoundEntry>();

    private const float MinVolume = 0f;
    private const float MaxVolume = 1f;
    private const float DefaultPitch = 1f;
    private const float ZeroPitchVariance = 0f;

    private readonly Dictionary<SoundType, SoundEntry> _soundLookup = new Dictionary<SoundType, SoundEntry>();
    #endregion

    #region Unity Lifecycle
    protected override void Awake()
    {
        base.Awake();
        EnsureAudioSources();
        BuildLookup();
    }

    private void Start()
    {
        if (PlayBgmOnStart)
        {
            PlayBGM(InitialBgm);
        }
    }
    #endregion

    #region Public Methods
    public void Play(SoundType type)
    {
        if (!TryGetSoundEntry(type, out SoundEntry entry) || _sfxSource == null)
        {
            return;
        }

        AudioClip clip = entry.GetClip();
        if (clip == null)
        {
            return;
        }

        _sfxSource.pitch = ComputePitch(entry.PitchVariance);
        _sfxSource.PlayOneShot(clip, entry.Volume * MasterVolume);
    }

    public void PlayAtPosition(SoundType type, Vector3 position)
    {
        if (!TryGetSoundEntry(type, out SoundEntry entry))
        {
            return;
        }

        AudioClip clip = entry.GetClip();
        if (clip == null)
        {
            return;
        }

        AudioSource.PlayClipAtPoint(clip, position, entry.Volume * MasterVolume);
    }

    public void PlayBGM(SoundType type)
    {
        if (!TryGetSoundEntry(type, out SoundEntry entry) || _bgmSource == null)
        {
            return;
        }

        AudioClip clip = entry.GetClip();
        if (clip == null)
        {
            return;
        }

        _bgmSource.clip = clip;
        _bgmSource.volume = entry.Volume * MasterVolume;
        _bgmSource.loop = true;
        _bgmSource.pitch = DefaultPitch;
        _bgmSource.Play();
    }

    public void StopBGM()
    {
        if (_bgmSource != null)
        {
            _bgmSource.Stop();
        }
    }

    public void SetMasterVolume(float volume)
    {
        MasterVolume = Mathf.Clamp(volume, MinVolume, MaxVolume);
        if (_bgmSource != null && _bgmSource.isPlaying && TryGetSoundEntry(InitialBgm, out SoundEntry entry))
        {
            _bgmSource.volume = entry.Volume * MasterVolume;
        }
    }
    #endregion

    #region Private Methods
    private void EnsureAudioSources()
    {
        if (_bgmSource == null)
        {
            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.playOnAwake = false;
            _bgmSource.loop = true;
        }

        if (_sfxSource == null)
        {
            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;
            _sfxSource.loop = false;
        }
    }

    private void BuildLookup()
    {
        _soundLookup.Clear();
        for (int i = 0; i < _sounds.Count; i++)
        {
            SoundEntry entry = _sounds[i];
            if (entry != null && entry.HasAnyClip())
            {
                _soundLookup[entry.Type] = entry;
            }
        }
    }

    private bool TryGetSoundEntry(SoundType type, out SoundEntry entry)
    {
        if (_soundLookup.Count == 0 && _sounds.Count > 0)
        {
            BuildLookup();
        }

        return _soundLookup.TryGetValue(type, out entry) && entry.HasAnyClip();
    }

    private static float ComputePitch(float variance)
    {
        return variance > ZeroPitchVariance
            ? DefaultPitch + Random.Range(-variance, variance)
            : DefaultPitch;
    }
    #endregion
}
