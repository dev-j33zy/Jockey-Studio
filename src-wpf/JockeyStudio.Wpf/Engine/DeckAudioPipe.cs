using NAudio.Wave;

namespace JockeyStudio.Wpf.Engine;

/// <summary>Float sample stage mirroring engine.rs DeckAudioPipe: exponential
/// fade-in and final-playthrough fade-out envelopes, a volatile volume target
/// (set from the UI thread), a short audio-thread volume ramp, mute (folds into
/// volume), and an RMS meter used by automix.</summary>
public sealed class DeckAudioPipe : ISampleProvider
{
    private const double VolumeRampDurationMs = 12.0;

    private readonly ISampleProvider _source;
    private readonly LoopingProvider _loop;
    private readonly int _channels;
    private readonly float _sampleRate;
    private readonly object _meterLock = new();

    private volatile float _volume = 1f;
    private volatile float _fadeOutSecs;
    private float _fadeInSecs = 0.05f;
    private double _fadeTau;
    private double _fadeTime;
    private float _fadeGain;
    private bool _fadeActive;

    private float _currentVolume = 1f;
    private float _volumeRampStart = 1f;
    private float _volumeRampTarget = 1f;
    private int _volumeRampPosition;
    private int _volumeRampFrames;
    private bool _volumeInitialized;

    private double _sumSq;
    private long _count;

    public DeckAudioPipe(ISampleProvider source, LoopingProvider loop, float fadeInSecs, float fadeOutSecs)
    {
        _source = source;
        _loop = loop;
        _channels = source.WaveFormat.Channels;
        _sampleRate = source.WaveFormat.SampleRate;
        SetFadeOutDuration(fadeOutSecs);
        ResetFade(fadeInSecs);
    }

    public WaveFormat WaveFormat => _source.WaveFormat;

    public void SetVolume(float v) => _volume = Math.Clamp(v, 0f, 1f);

    public void SetFadeOutDuration(float seconds) => _fadeOutSecs = Math.Max(0f, seconds);

    public float GetVolume() => _volume;

    /// <summary>Restart the exponential fade-in (called at play start and on
    /// each counted-loop playthrough).</summary>
    public void ResetFade(float fadeInSecs)
    {
        _fadeInSecs = Math.Max(0f, fadeInSecs);
        if (_fadeInSecs == 0f)
        {
            _fadeTau = 0;
            _fadeTime = 0;
            _fadeGain = 1f;
            _fadeActive = false;
            return;
        }
        _fadeTau = _fadeInSecs;
        _fadeTime = 0.0;
        _fadeGain = 0f;
        _fadeActive = true;
    }

    /// <summary>Cancel the active fade-in and restore full fade gain.</summary>
    public void CancelFade() { _fadeActive = false; _fadeGain = 1f; }

    /// <summary>Post-gain RMS in dB, resetting the accumulator (one heartbeat).</summary>
    public double CommitRmsDb()
    {
        double sumSq;
        long count;
        lock (_meterLock)
        {
            sumSq = _sumSq;
            count = _count;
            _sumSq = 0;
            _count = 0;
        }
        if (count == 0) return -96.0;
        double rms = Math.Sqrt(Math.Max(0.0, sumSq / count));
        return rms < 1e-6 ? -96.0 : 20.0 * Math.Log10(rms);
    }

    public int Read(float[] buffer, int offset, int count)
    {
        var fadeOutState = _loop.GetFadeOutState();
        float fadeOutSecs = _fadeOutSecs;
        double effectiveFadeOutSecs = Math.Min(fadeOutSecs, fadeOutState.DurationSecs);
        int read = _source.Read(buffer, offset, count);
        if (read <= 0) return read;

        if (_loop.ConsumeWrapReset()) ResetFade(_fadeInSecs);

        bool fadeOutActive = effectiveFadeOutSecs > 0
            && fadeOutState.IsFinalPlaythrough
            && fadeOutState.DurationSecs - fadeOutState.PositionSecs <= effectiveFadeOutSecs;

        float volumeTarget = _volume;
        if (!_volumeInitialized)
        {
            _currentVolume = volumeTarget;
            _volumeRampTarget = volumeTarget;
            _volumeInitialized = true;
        }
        else if (volumeTarget != _volumeRampTarget)
        {
            _volumeRampStart = _currentVolume;
            _volumeRampTarget = volumeTarget;
            _volumeRampPosition = 0;
            _volumeRampFrames = Math.Max(1, (int)Math.Round(
                _sampleRate * VolumeRampDurationMs / 1000.0));
        }

        double sumSq = 0;
        bool plain = !fadeOutActive && !_fadeActive && _volumeRampPosition >= _volumeRampFrames
            && Math.Abs(_currentVolume - 1f) < 0.0001f;

        for (int i = 0, frame = 0; i < read; frame++)
        {
            if (_volumeRampPosition < _volumeRampFrames)
            {
                _volumeRampPosition++;
                float progress = (float)_volumeRampPosition / _volumeRampFrames;
                _currentVolume = _volumeRampStart
                    + (_volumeRampTarget - _volumeRampStart) * progress;
            }

            float g = _fadeGain;
            if (_fadeActive)
            {
                _fadeTime += 1.0 / _sampleRate;
                g = (float)(1.0 - Math.Exp(-_fadeTime / _fadeTau));
                _fadeGain = g;
                if (g >= 0.999f)
                {
                    _fadeGain = 1f;
                    _fadeActive = false;
                }
            }

            if (fadeOutActive)
            {
                double framePosition = fadeOutState.PositionSecs + frame / (double)_sampleRate;
                double remaining = Math.Max(0, fadeOutState.DurationSecs - framePosition);
                g *= (float)Math.Clamp(remaining / effectiveFadeOutSecs, 0.0, 1.0);
            }

            if (plain)
            {
                for (int c = 0; c < _channels && i < read; c++, i++)
                {
                    float s = buffer[offset + i];
                    sumSq += s * (double)s;
                }
            }
            else
            {
                g *= _currentVolume;
                for (int c = 0; c < _channels && i < read; c++, i++)
                {
                    float s = buffer[offset + i] * g;
                    buffer[offset + i] = s;
                    sumSq += s * (double)s;
                }
            }
        }

        lock (_meterLock)
        {
            _sumSq += sumSq;
            _count += read;
        }
        return read;
    }
}