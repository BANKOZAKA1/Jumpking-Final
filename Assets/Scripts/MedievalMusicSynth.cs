using UnityEngine;

/// <summary>
/// Builds a short original medieval-fantasy loop at runtime. Keeping the
/// composition procedural avoids external music licensing and missing assets.
/// </summary>
public static class MedievalMusicSynth
{
    private const int SampleRate = 44100;
    private const float Tempo = 84f;
    private const int TotalBeats = 24;

    public static AudioClip CreateLoop()
    {
        float secondsPerBeat = 60f / Tempo;
        float duration = TotalBeats * secondsPerBeat;
        int sampleCount = Mathf.CeilToInt(duration * SampleRate);
        float[] samples = new float[sampleCount];

        AddDrone(samples, 50, duration, 0.045f);
        AddDrone(samples, 57, duration, 0.028f);

        int[] chordRoots = { 50, 48, 46, 48, 50, 53, 48, 50 };
        bool[] minorChords = { true, false, false, false, true, false, false, true };
        for (int bar = 0; bar < chordRoots.Length; bar++)
        {
            float barBeat = bar * 3f;
            int root = chordRoots[bar];
            int third = root + (minorChords[bar] ? 3 : 4);

            AddSoftPad(samples, barBeat, 3f, root, third, root + 7, secondsPerBeat, 0.035f);
            AddLute(samples, barBeat, root, secondsPerBeat, 0.16f);
            AddLute(samples, barBeat + 1f, root + 7, secondsPerBeat, 0.13f);
            AddLute(samples, barBeat + 2f, root + 12, secondsPerBeat, 0.12f);
        }

        float[] melodyStarts =
        {
            0f, 1.5f, 3f, 4f, 5f, 6f, 7.5f, 9f,
            10f, 11f, 12f, 13.5f, 15f, 16f, 17f,
            18f, 19.5f, 21f, 22f
        };
        float[] melodyLengths =
        {
            1.25f, 1.25f, 0.8f, 0.8f, 0.8f, 1.25f, 1.25f, 0.8f,
            0.8f, 0.8f, 1.25f, 1.25f, 0.8f, 0.8f, 0.8f,
            1.25f, 1.25f, 0.8f, 0.8f
        };
        int[] melodyNotes =
        {
            74, 77, 81, 79, 77, 76, 74, 72,
            74, 76, 77, 81, 79, 77, 76,
            74, 72, 69, 74
        };

        for (int index = 0; index < melodyNotes.Length; index++)
        {
            AddFlute(
                samples,
                melodyStarts[index],
                melodyLengths[index],
                melodyNotes[index],
                secondsPerBeat,
                0.12f);
        }

        AddBell(samples, 0f, 86, secondsPerBeat, 0.055f);
        AddBell(samples, 12f, 81, secondsPerBeat, 0.045f);
        ApplyMasterFadeAndNormalize(samples);

        AudioClip clip = AudioClip.Create(
            "Wandering Minstrel - Medieval Loop",
            sampleCount,
            1,
            SampleRate,
            false);
        clip.SetData(samples, 0);
        return clip;
    }

    private static void AddDrone(float[] samples, int midiNote, float duration, float gain)
    {
        float frequency = MidiToFrequency(midiNote);
        int count = Mathf.Min(samples.Length, Mathf.CeilToInt(duration * SampleRate));

        for (int index = 0; index < count; index++)
        {
            float time = index / (float)SampleRate;
            float edge = Mathf.Min(time / 1.2f, (duration - time) / 1.2f);
            float envelope = Mathf.Clamp01(edge);
            float wave =
                Mathf.Sin(2f * Mathf.PI * frequency * time) +
                (0.28f * Mathf.Sin(2f * Mathf.PI * frequency * 2f * time));
            samples[index] += wave * envelope * gain;
        }
    }

    private static void AddSoftPad(
        float[] samples,
        float startBeat,
        float lengthBeats,
        int root,
        int third,
        int fifth,
        float secondsPerBeat,
        float gain)
    {
        float startTime = startBeat * secondsPerBeat;
        float duration = lengthBeats * secondsPerBeat;
        int start = Mathf.RoundToInt(startTime * SampleRate);
        int count = Mathf.RoundToInt(duration * SampleRate);
        float rootFrequency = MidiToFrequency(root);
        float thirdFrequency = MidiToFrequency(third);
        float fifthFrequency = MidiToFrequency(fifth);

        for (int local = 0; local < count && start + local < samples.Length; local++)
        {
            float time = local / (float)SampleRate;
            float attack = Mathf.Clamp01(time / 0.35f);
            float release = Mathf.Clamp01((duration - time) / 0.45f);
            float envelope = attack * release;
            float wave =
                Mathf.Sin(2f * Mathf.PI * rootFrequency * time) +
                (0.72f * Mathf.Sin(2f * Mathf.PI * thirdFrequency * time)) +
                (0.58f * Mathf.Sin(2f * Mathf.PI * fifthFrequency * time));
            samples[start + local] += wave * envelope * gain;
        }
    }

    private static void AddLute(
        float[] samples,
        float startBeat,
        int midiNote,
        float secondsPerBeat,
        float gain)
    {
        float startTime = startBeat * secondsPerBeat;
        float duration = secondsPerBeat * 0.92f;
        int start = Mathf.RoundToInt(startTime * SampleRate);
        int count = Mathf.RoundToInt(duration * SampleRate);
        float frequency = MidiToFrequency(midiNote);

        for (int local = 0; local < count && start + local < samples.Length; local++)
        {
            float time = local / (float)SampleRate;
            float envelope = Mathf.Exp(-5.2f * time / duration);
            float wave =
                Mathf.Sin(2f * Mathf.PI * frequency * time) +
                (0.52f * Mathf.Sin(2f * Mathf.PI * frequency * 2f * time)) +
                (0.22f * Mathf.Sin(2f * Mathf.PI * frequency * 3f * time)) +
                (0.08f * Mathf.Sin(2f * Mathf.PI * frequency * 7f * time));
            samples[start + local] += wave * envelope * gain;
        }
    }

    private static void AddFlute(
        float[] samples,
        float startBeat,
        float lengthBeats,
        int midiNote,
        float secondsPerBeat,
        float gain)
    {
        float startTime = startBeat * secondsPerBeat;
        float duration = lengthBeats * secondsPerBeat;
        int start = Mathf.RoundToInt(startTime * SampleRate);
        int count = Mathf.RoundToInt(duration * SampleRate);
        float frequency = MidiToFrequency(midiNote);
        float phase = 0f;

        for (int local = 0; local < count && start + local < samples.Length; local++)
        {
            float time = local / (float)SampleRate;
            float attack = Mathf.Clamp01(time / 0.09f);
            float release = Mathf.Clamp01((duration - time) / 0.20f);
            float envelope = attack * release;
            float vibrato = 1f + (0.0035f * Mathf.Sin(2f * Mathf.PI * 5.1f * time));
            phase += 2f * Mathf.PI * frequency * vibrato / SampleRate;
            float breath = Mathf.Sin(2f * Mathf.PI * 13.7f * time) * 0.015f;
            float wave =
                Mathf.Sin(phase) +
                (0.18f * Mathf.Sin(phase * 2f)) +
                (0.055f * Mathf.Sin(phase * 3f)) +
                breath;
            samples[start + local] += wave * envelope * gain;
        }
    }

    private static void AddBell(
        float[] samples,
        float startBeat,
        int midiNote,
        float secondsPerBeat,
        float gain)
    {
        float startTime = startBeat * secondsPerBeat;
        float duration = secondsPerBeat * 2.4f;
        int start = Mathf.RoundToInt(startTime * SampleRate);
        int count = Mathf.RoundToInt(duration * SampleRate);
        float frequency = MidiToFrequency(midiNote);

        for (int local = 0; local < count && start + local < samples.Length; local++)
        {
            float time = local / (float)SampleRate;
            float envelope = Mathf.Exp(-4.8f * time / duration);
            float wave =
                Mathf.Sin(2f * Mathf.PI * frequency * time) +
                (0.42f * Mathf.Sin(2f * Mathf.PI * frequency * 2.71f * time)) +
                (0.18f * Mathf.Sin(2f * Mathf.PI * frequency * 4.12f * time));
            samples[start + local] += wave * envelope * gain;
        }
    }

    private static void ApplyMasterFadeAndNormalize(float[] samples)
    {
        int fadeSamples = Mathf.RoundToInt(0.08f * SampleRate);
        float peak = 0f;

        for (int index = 0; index < samples.Length; index++)
        {
            float fadeIn = Mathf.Clamp01(index / (float)fadeSamples);
            float fadeOut = Mathf.Clamp01((samples.Length - 1 - index) / (float)fadeSamples);
            samples[index] *= Mathf.Min(fadeIn, fadeOut);
            peak = Mathf.Max(peak, Mathf.Abs(samples[index]));
        }

        if (peak <= 0.0001f)
            return;

        float scale = 0.78f / peak;
        for (int index = 0; index < samples.Length; index++)
            samples[index] *= scale;
    }

    private static float MidiToFrequency(int midiNote)
    {
        return 440f * Mathf.Pow(2f, (midiNote - 69) / 12f);
    }
}
