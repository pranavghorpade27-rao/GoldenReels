using UnityEngine;

namespace SlotGame.Runtime
{
    /// <summary>
    /// Small procedural audio layer. Clips are synthesised at runtime so the
    /// project ships with zero audio assets and works in WebGL builds.
    /// </summary>
    public sealed class AudioService : MonoBehaviour
    {
        private const int SampleRate = 44100;

        [SerializeField] private float masterVolume = 0.55f;

        private AudioSource _source;
        private AudioClip _click;
        private AudioClip _spin;
        private AudioClip _reelStop;
        private AudioClip _win;
        private AudioClip _bigWin;
        private AudioClip _scatter;
        private AudioClip _denied;

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
            if (_source == null) _source = gameObject.AddComponent<AudioSource>();

            _source.playOnAwake = false;
            _source.loop = false;
            _source.spatialBlend = 0f;
            _source.volume = 1f;

            _click = BuildTone("sfx_click", 740f, 0.06f, 0.35f, 26f);
            _spin = BuildSweep("sfx_spin", 220f, 0.45f, 0.22f, 900f);
            _reelStop = BuildTone("sfx_reel", 150f, 0.09f, 0.4f, 22f);
            _win = BuildArpeggio("sfx_win", new[] { 523.25f, 659.25f, 783.99f }, 0.09f, 0.32f);
            _bigWin = BuildArpeggio("sfx_bigwin", new[] { 523.25f, 659.25f, 783.99f, 1046.5f, 1318.5f }, 0.1f, 0.36f);
            _scatter = BuildArpeggio("sfx_scatter", new[] { 783.99f, 987.77f, 1174.66f, 1567.98f }, 0.11f, 0.34f);
            _denied = BuildTone("sfx_denied", 180f, 0.14f, 0.3f, 14f);
        }

        public void SetMuted(bool muted)
        {
            if (_source != null) _source.mute = muted;
        }

        public void PlayClick() => Play(_click);
        public void PlaySpin() => Play(_spin);
        public void PlayReelStop() => Play(_reelStop);
        public void PlayWin(bool big) => Play(big ? _bigWin : _win);
        public void PlayScatter() => Play(_scatter);
        public void PlayDenied() => Play(_denied);

        private void Play(AudioClip clip)
        {
            if (clip == null || _source == null) return;
            _source.PlayOneShot(clip, Mathf.Clamp01(masterVolume));
        }

        private static AudioClip BuildTone(string name, float frequency, float duration, float volume, float decay)
        {
            int sampleCount = Mathf.Max(1, Mathf.RoundToInt(SampleRate * duration));
            var data = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / SampleRate;
                float envelope = Mathf.Exp(-decay * t);
                data[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * volume;
            }

            return CreateClip(name, data);
        }

        private static AudioClip BuildSweep(string name, float startFrequency, float duration, float volume, float endFrequency)
        {
            int sampleCount = Mathf.Max(1, Mathf.RoundToInt(SampleRate * duration));
            var data = new float[sampleCount];
            float phase = 0f;

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleCount;
                float frequency = Mathf.Lerp(startFrequency, endFrequency, t);
                phase += 2f * Mathf.PI * frequency / SampleRate;
                float envelope = Mathf.Sin(t * Mathf.PI);
                data[i] = Mathf.Sin(phase) * envelope * volume;
            }

            return CreateClip(name, data);
        }

        private static AudioClip BuildArpeggio(string name, float[] frequencies, float noteDuration, float volume)
        {
            int noteSamples = Mathf.Max(1, Mathf.RoundToInt(SampleRate * noteDuration));
            int sampleCount = noteSamples * frequencies.Length;
            var data = new float[sampleCount];

            for (int note = 0; note < frequencies.Length; note++)
            {
                for (int i = 0; i < noteSamples; i++)
                {
                    float t = (float)i / SampleRate;
                    float envelope = Mathf.Exp(-7f * t) * (1f - (float)i / noteSamples * 0.25f);
                    data[note * noteSamples + i] = Mathf.Sin(2f * Mathf.PI * frequencies[note] * t) * envelope * volume;
                }
            }

            return CreateClip(name, data);
        }

        private static AudioClip CreateClip(string name, float[] data)
        {
            var clip = AudioClip.Create(name, data.Length, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
