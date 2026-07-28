using UnityEngine;

/// <summary>
/// Generates an original medieval-JRPG victory fanfare at runtime.
/// The melody and arrangement are original so the project does not depend on
/// a copyrighted commercial soundtrack.
/// </summary>
public static class VictoryFanfareSynth
{
    private const int SampleRate = 44100;
    private const float Duration = 6.2f;

    public static AudioClip CreateClip()
    {
        int sampleCount = Mathf.CeilToInt(Duration * SampleRate);
        float[] samples = new float[sampleCount];

        AddDrum(samples, 0.00f, 0.34f);
        AddDrum(samples, 0.42f, 0.22f);
        AddDrum(samples, 0.84f, 0.28f);

        AddBrassChord(samples, 0.05f, 0.72f, 62, 66, 69, 0.20f);
        AddBrassChord(samples, 0.85f, 0.72f, 67, 71, 74, 0.19f);
        AddBrassChord(samples, 1.65f, 0.78f, 69, 73, 76, 0.20f);
        AddBrassChord(samples, 2.48f, 2.75f, 62, 66, 69, 0.24f);

        AddHorn(samples, 0.05f, 0.34f, 74, 0.18f);
        AddHorn(samples, 0.44f, 0.34f, 78, 0.18f);
        AddHorn(samples, 0.85f, 0.50f, 79, 0.19f);
        AddHorn(samples, 1.44f, 0.30f, 76, 0.16f);
        AddHorn(samples, 1.82f, 0.50f, 81, 0.20f);
        AddHorn(samples, 2.48f, 0.45f, 78, 0.18f);
        AddHorn(samples, 2.98f, 1.90f, 86, 0.21f);

        AddBell(samples, 0.05f, 86, 0.08f);
        AddBell(samples, 0.85f, 91, 0.07f);
        AddBell(samples, 1.65f, 93, 0.075f);
        AddBell(samples, 2.48f, 98, 0.10f);
        AddBell(samples, 3.15f, 93, 0.055f);
        AddBell(samples, 3.58f, 90, 0.045f);

        AddLowDrone(samples, 2.42f, 3.3f, 50, 0.055f);
        NormalizeAndFade(samples);

        AudioClip clip = AudioClip.Create(
            "Crown Above the Clouds - Original Victory Fanfare",
            sampleCount,
            1,
            SampleRate,
            false);
        clip.SetData(samples, 0);
        return clip;
    }

    private static void AddBrassChord(
        float[] samples,
        float start,
        float length,
        int root,
        int third,
        int fifth,
        float gain)
    {
        AddHorn(samples, start, length, root, gain);
        AddHorn(samples, start, length, third, gain * 0.80f);
        AddHorn(samples, start, length, fifth, gain * 0.74f);
        AddHorn(samples, start, length, root - 12, gain * 0.68f);
    }

    private static void AddHorn(float[] samples, float start, float length, int note, float gain)
    {
        int first = Mathf.RoundToInt(start * SampleRate);
        int count = Mathf.RoundToInt(length * SampleRate);
        float frequency = MidiToFrequency(note);

        for (int local = 0; local < count && first + local < samples.Length; local++)
        {
            float time = local / (float)SampleRate;
            float attack = Mathf.Clamp01(time / 0.045f);
            float release = Mathf.Clamp01((length - time) / 0.18f);
            float envelope = attack * release;
            float phase = 2f * Mathf.PI * frequency * time;
            float wave =
                Mathf.Sin(phase) +
                (0.48f * Mathf.Sin(phase * 2f)) +
                (0.24f * Mathf.Sin(phase * 3f)) +
                (0.10f * Mathf.Sin(phase * 4f));
            samples[first + local] += wave * envelope * gain;
        }
    }

    private static void AddBell(float[] samples, float start, int note, float gain)
    {
        const float length = 1.8f;
        int first = Mathf.RoundToInt(start * SampleRate);
        int count = Mathf.RoundToInt(length * SampleRate);
        float frequency = MidiToFrequency(note);

        for (int local = 0; local < count && first + local < samples.Length; local++)
        {
            float time = local / (float)SampleRate;
            float envelope = Mathf.Exp(-4.5f * time / length);
            float wave =
                Mathf.Sin(2f * Mathf.PI * frequency * time) +
                (0.40f * Mathf.Sin(2f * Mathf.PI * frequency * 2.71f * time)) +
                (0.16f * Mathf.Sin(2f * Mathf.PI * frequency * 4.08f * time));
            samples[first + local] += wave * envelope * gain;
        }
    }

    private static void AddDrum(float[] samples, float start, float gain)
    {
        const float length = 0.55f;
        int first = Mathf.RoundToInt(start * SampleRate);
        int count = Mathf.RoundToInt(length * SampleRate);

        for (int local = 0; local < count && first + local < samples.Length; local++)
        {
            float time = local / (float)SampleRate;
            float envelope = Mathf.Exp(-8f * time / length);
            float pitch = Mathf.Lerp(98f, 52f, time / length);
            float body = Mathf.Sin(2f * Mathf.PI * pitch * time);
            float noise = Mathf.Sin((local + 1) * 12.9898f) * 0.08f;
            samples[first + local] += (body + noise) * envelope * gain;
        }
    }

    private static void AddLowDrone(
        float[] samples,
        float start,
        float length,
        int note,
        float gain)
    {
        int first = Mathf.RoundToInt(start * SampleRate);
        int count = Mathf.RoundToInt(length * SampleRate);
        float frequency = MidiToFrequency(note);

        for (int local = 0; local < count && first + local < samples.Length; local++)
        {
            float time = local / (float)SampleRate;
            float attack = Mathf.Clamp01(time / 0.5f);
            float release = Mathf.Clamp01((length - time) / 0.8f);
            float phase = 2f * Mathf.PI * frequency * time;
            float wave = Mathf.Sin(phase) + (0.30f * Mathf.Sin(phase * 2f));
            samples[first + local] += wave * attack * release * gain;
        }
    }

    private static void NormalizeAndFade(float[] samples)
    {
        int fadeSamples = Mathf.RoundToInt(0.08f * SampleRate);
        int tailSamples = Mathf.RoundToInt(0.65f * SampleRate);
        float peak = 0f;

        for (int index = 0; index < samples.Length; index++)
        {
            float fadeIn = Mathf.Clamp01(index / (float)fadeSamples);
            float fadeOut = Mathf.Clamp01((samples.Length - 1 - index) / (float)tailSamples);
            samples[index] *= Mathf.Min(fadeIn, fadeOut);
            peak = Mathf.Max(peak, Mathf.Abs(samples[index]));
        }

        if (peak <= 0.0001f)
            return;

        float scale = 0.82f / peak;
        for (int index = 0; index < samples.Length; index++)
            samples[index] *= scale;
    }

    private static float MidiToFrequency(int midiNote)
    {
        return 440f * Mathf.Pow(2f, (midiNote - 69) / 12f);
    }
}
