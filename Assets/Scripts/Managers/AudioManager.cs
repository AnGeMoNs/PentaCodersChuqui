using UnityEngine;

// Maneja la musica de fondo, el viento ambiental y los efectos de sonido
public sealed class AudioManager : GenericSingleton<AudioManager>
{
    public AudioClip soundtrack;
    public AudioClip wind;
    private AudioSource music;
    private AudioSource effects;
    public float CurrentVolume => AudioListener.volume;

    protected override void Initialization()
    {
        AudioListener.volume = PlayerPrefs.GetFloat("MasterVolume", .85f);
        music = gameObject.AddComponent<AudioSource>();
        effects = gameObject.AddComponent<AudioSource>();
        PlayMusic(soundtrack);

        // Capa de viento en loop para rellenar silencios del hospital
        var ambient = gameObject.AddComponent<AudioSource>();
        ambient.clip = wind;
        ambient.loop = true;
        ambient.volume = .26f;
        ambient.Play();
    }

    public void PlayMusic(AudioClip clip, float volume = .34f)
    {
        if (!clip) return;
        music.volume = volume;
        if (music.clip == clip && music.isPlaying) return;
        music.clip = clip;
        music.loop = true;
        music.Play();
    }

    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip) effects.PlayOneShot(clip, volume);
    }

    public void SetMasterVolume(float volume)
    {
        AudioListener.volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("MasterVolume", CurrentVolume);
    }
}
