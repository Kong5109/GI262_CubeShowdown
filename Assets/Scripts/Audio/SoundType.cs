using System;
using System.Collections.Generic;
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
    [field: SerializeField] public List<AudioClip> RandomClips { get; private set; } = new List<AudioClip>();
    [field: SerializeField, Range(0f, 1f)] public float Volume { get; private set; } = 1f;
    [field: SerializeField, Range(0f, 0.5f)] public float PitchVariance { get; private set; }
    [field: SerializeField] public bool Loop { get; private set; }

    public bool HasAnyClip()
    {
        if (RandomClips != null && RandomClips.Count > 0)
        {
            for (int i = 0; i < RandomClips.Count; i++)
            {
                if (RandomClips[i] != null)
                {
                    return true;
                }
            }
        }

        return Clip != null;
    }

    public AudioClip GetClip()
    {
        if (RandomClips != null && RandomClips.Count > 0)
        {
            int index = UnityEngine.Random.Range(0, RandomClips.Count);
            AudioClip selected = RandomClips[index];
            if (selected != null)
            {
                return selected;
            }
        }

        return Clip;
    }
}
