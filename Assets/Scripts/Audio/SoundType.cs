using System;
using UnityEngine;

public enum SoundType
{
    BackgroundForest,
    ArrowShoot,
    ArrowHit,
    CoinGet,
    UISelectDefault,
    WalkingForest
}

[Serializable]
public class SoundEntry
{
    [field: SerializeField] public SoundType Type { get; private set; }
    [field: SerializeField] public AudioClip Clip { get; private set; }
    [field: SerializeField, Range(0f, 1f)] public float Volume { get; private set; } = 1f;
    [field: SerializeField, Range(0f, 0.5f)] public float PitchVariance { get; private set; }
    [field: SerializeField] public bool Loop { get; private set; }
}
