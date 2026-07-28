using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[DefaultExecutionOrder(-50)]
public sealed class JumpKingAudio : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip musicClip;
    public AudioClip chargeClip;
    public AudioClip jumpClip;

    [Header("Volume")]
    [Range(0f, 1f)] public float musicVolume = 0.22f;
    [Range(0f, 1f)] public float chargeVolume = 0.34f;
    [Range(0f, 1f)] public float jumpVolume = 0.72f;
    [Range(0f, 1f)] public float victoryVolume = 0.72f;

    [Header("Charge Feedback")]
    [Range(0.1f, 2f)] public float minimumChargePitch = 0.72f;
    [Range(0.1f, 2f)] public float maximumChargePitch = 1.45f;
    [Range(100f, 22000f)] public float minimumChargeCutoff = 650f;
    [Range(100f, 22000f)] public float maximumChargeCutoff = 5200f;

    private AudioSource musicSource;
    private AudioSource chargeSource;
    private AudioSource jumpSource;
    private AudioSource victorySource;
    private AudioLowPassFilter chargeFilter;
    private AudioClip generatedMusicClip;
    private AudioClip generatedVictoryClip;
    private Coroutine victoryFadeRoutine;

    private void Awake()
    {
        generatedMusicClip = MedievalMusicSynth.CreateLoop();
        AudioClip selectedMusic = generatedMusicClip != null ? generatedMusicClip : musicClip;
        musicSource = CreateSource("Music Audio", selectedMusic, true, musicVolume);

        generatedVictoryClip = VictoryFanfareSynth.CreateClip();
        victorySource = CreateSource("Victory Audio", generatedVictoryClip, false, victoryVolume);

        GameObject chargeObject = new GameObject("Charge Audio");
        chargeObject.transform.SetParent(transform, false);
        chargeSource = ConfigureSource(chargeObject.AddComponent<AudioSource>(), chargeClip, true, 0f);
        chargeFilter = chargeObject.AddComponent<AudioLowPassFilter>();
        chargeFilter.cutoffFrequency = minimumChargeCutoff;

        jumpSource = CreateSource("Jump Audio", jumpClip, false, jumpVolume);
    }

    private void OnDestroy()
    {
        if (generatedMusicClip != null)
            Destroy(generatedMusicClip);

        if (generatedVictoryClip != null)
            Destroy(generatedVictoryClip);
    }

    private void Start()
    {
        if (musicSource.clip != null && !musicSource.isPlaying)
            musicSource.Play();
    }

    public void BeginCharge()
    {
        if (chargeSource == null || chargeClip == null)
            return;

        chargeSource.clip = chargeClip;
        chargeSource.time = 0f;
        chargeSource.pitch = minimumChargePitch;
        chargeSource.volume = chargeVolume * 0.35f;
        chargeFilter.cutoffFrequency = minimumChargeCutoff;
        chargeSource.Play();
    }

    public void UpdateCharge(float chargeRatio)
    {
        if (chargeSource == null || chargeClip == null)
            return;

        float ratio = Mathf.Clamp01(chargeRatio);
        if (!chargeSource.isPlaying)
            BeginCharge();

        chargeSource.pitch = Mathf.Lerp(minimumChargePitch, maximumChargePitch, ratio);
        chargeSource.volume = Mathf.Lerp(chargeVolume * 0.35f, chargeVolume, ratio);
        chargeFilter.cutoffFrequency = Mathf.Lerp(minimumChargeCutoff, maximumChargeCutoff, ratio);
    }

    public void CancelCharge()
    {
        if (chargeSource == null)
            return;

        chargeSource.volume = 0f;
        chargeSource.Stop();
    }

    public void PlayJump(float chargeRatio)
    {
        CancelCharge();

        if (jumpSource == null || jumpClip == null)
            return;

        float ratio = Mathf.Clamp01(chargeRatio);
        jumpSource.pitch = Mathf.Lerp(0.88f, 1.12f, ratio);
        jumpSource.volume = Mathf.Lerp(jumpVolume * 0.75f, jumpVolume, ratio);
        jumpSource.PlayOneShot(jumpClip);
    }

    public void BeginVictory(float fadeDuration = 1.25f)
    {
        CancelCharge();

        if (victorySource != null && victorySource.clip != null)
        {
            victorySource.Stop();
            victorySource.time = 0f;
            victorySource.volume = victoryVolume;
            victorySource.PlayDelayed(0.14f);
        }

        if (victoryFadeRoutine != null)
            StopCoroutine(victoryFadeRoutine);

        victoryFadeRoutine = StartCoroutine(FadeOutMusic(fadeDuration));
    }

    private IEnumerator FadeOutMusic(float duration)
    {
        if (musicSource == null || !musicSource.isPlaying)
        {
            victoryFadeRoutine = null;
            yield break;
        }

        float startVolume = musicSource.volume;
        float elapsed = 0f;
        float safeDuration = Mathf.Max(0.05f, duration);

        while (elapsed < safeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float ratio = Mathf.Clamp01(elapsed / safeDuration);
            musicSource.volume = Mathf.Lerp(startVolume, 0f, ratio * ratio);
            yield return null;
        }

        musicSource.Stop();
        musicSource.volume = startVolume;
        victoryFadeRoutine = null;
    }

    private AudioSource CreateSource(string objectName, AudioClip clip, bool loop, float volume)
    {
        GameObject sourceObject = new GameObject(objectName);
        sourceObject.transform.SetParent(transform, false);
        return ConfigureSource(sourceObject.AddComponent<AudioSource>(), clip, loop, volume);
    }

    private static AudioSource ConfigureSource(AudioSource source, AudioClip clip, bool loop, float volume)
    {
        source.playOnAwake = false;
        source.loop = loop;
        source.clip = clip;
        source.volume = volume;
        source.spatialBlend = 0f;
        source.dopplerLevel = 0f;
        source.rolloffMode = AudioRolloffMode.Linear;
        return source;
    }
}
