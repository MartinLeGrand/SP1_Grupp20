using System;
using UnityEngine;
using UnityEngine.Audio;

public class MusicManager : MonoBehaviour
{
    public enum MusicState
    {
        None, 
        Menu,
        Game, 
        Shop,
        Dialogue
    }

    [Serializable]
    public class MusicPreset
    {
        public MusicState state;
        [Range(0f, 1f)] public float[] layerVolumes = new float[3];
        public float fadeSeconds = 3.5f;
    }

    [SerializeField] private AudioClip[] layers;        // same length, same sample count
    [SerializeField] private MusicPreset[] presets;
    [SerializeField] private MusicState startState = MusicState.None;
    [SerializeField] private AudioMixerGroup mixerGroup;
    [SerializeField] private float globalVolumeMultiplier = 0.3f;
    [SerializeField] private float globalPitch = 1f;

    private AudioSource[] _sources;
    private float[] _levels;
    private float[] _targets;
    private float _fadeSpeed = 0.6f;

    private void Awake()
    {
        _sources = new AudioSource[layers.Length];
        _targets = new float[layers.Length];
        _levels = new float[layers.Length];

        for (int i = 0; i < layers.Length; i++)
        {
            var src = gameObject.AddComponent<AudioSource>();
            src.outputAudioMixerGroup = mixerGroup;
            src.clip = layers[i];
            src.loop = true;
            src.playOnAwake = false;
            src.spatialBlend = 0f;
            src.volume = 0f;
            src.pitch = globalPitch;
            _sources[i] = src;
        }
    }

    private void Start()
    {
        // Small lead so all three are scheduled before the start time arrives
        double startTime = AudioSettings.dspTime + 0.2;
        foreach (var src in _sources)
            src.PlayScheduled(startTime);

        SetState(startState);
    }

    public void SetState(MusicState state)
    {
        foreach (var preset in presets)
        {
            if (preset.state != state) continue;

            for (int i = 0; i < _targets.Length && i < preset.layerVolumes.Length; i++)
                _targets[i] = preset.layerVolumes[i];

            _fadeSpeed = 1f / Mathf.Max(0.01f, preset.fadeSeconds);
            return;
        }
        Debug.LogWarning($"No music preset for {state}", this);
    }
    
    public void SetStateFromInt(int stateIndex)
    {
        SetState((MusicState)stateIndex);
    }

    private void Update()
    {
        for (int i = 0; i < _sources.Length; i++)
        {
            _levels[i] = Mathf.MoveTowards(_levels[i], _targets[i], _fadeSpeed * Time.unscaledDeltaTime);
            _sources[i].volume = _levels[i] * globalVolumeMultiplier;
            _sources[i].pitch = globalPitch;
        }
    }
}