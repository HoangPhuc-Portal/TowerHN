using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [Header("Audio Source")]
    public AudioSource aus;

    [Header("Click Sound")]
    public AudioClip clickClip;

    [Header("Move Sound")]
    public AudioClip diskMoveClip;

    [Header("YouWin Sound")]
    public AudioClip youwinClip;

    [Header("Collision Sound")]
    public AudioClip diskHitClip;
    private void Awake()
    {
        Instance = this;
    }
    // âm click UI
    public void PlayClickSound()
    {
        PlayOneShot(clickClip);
    }

    // âm ??a bay
    public void PlayMoveSound()
    {
        PlayOneShot(diskMoveClip);
    }

    // âm ??a va ch?m
    public void PlayHitSound()
    {
        PlayOneShot(diskHitClip);
    }

    public void YouWin()
    {
        PlayOneShot(youwinClip);
    }

    private void PlayOneShot(AudioClip clip)
    {
        if (clip == null) return;

        AudioSource a = gameObject.AddComponent<AudioSource>();
        a.playOnAwake = false;
        a.spatialBlend = 0f;
        a.volume = 1f;

        a.PlayOneShot(clip);

        Destroy(a, clip.length);
    }

    //public void PlayClickSound()
    //{
    //    if (clickClip == null)
    //    {
    //        Debug.LogError("ClickClip ch?a gán!");
    //        return;
    //    }

    //    AudioSource a = gameObject.AddComponent<AudioSource>();
    //    a.playOnAwake = false;
    //    a.spatialBlend = 0f;
    //    a.volume = 1f;

    //    a.PlayOneShot(clickClip);

    //    Destroy(a, clickClip.length);
    //}
   
}
