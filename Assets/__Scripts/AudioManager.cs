using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager S { get; private set; }

    [Header("Inscribed Audio Clips")]
    public AudioClip cardClickClip;
    public AudioClip cardDrawClip;
    public AudioClip winClip;
    public AudioClip loseClip;

    [Header("Settings")]
    [Range(0f, 1f)]
    public float sfxVolume = 1f;

    private AudioSource audioSource;

    private void Awake()
    {
        if (S != null && S != this)
        {
            Debug.LogWarning("Attempt to set AudioManager singleton S again!");
            Destroy(gameObject);
            return;
        }

        S = this;
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    public static void PLAY_CARD_CLICK()
    {
        if (S != null) S.PlayClip(S.cardClickClip);
    }

    public static void PLAY_CARD_DRAW()
    {
        if (S != null) S.PlayClip(S.cardDrawClip);
    }

    public static void PLAY_WIN()
    {
        if (S != null) S.PlayClip(S.winClip);
    }

    public static void PLAY_LOSE()
    {
        if (S != null) S.PlayClip(S.loseClip);
    }

    private void PlayClip(AudioClip clip)
    {
        if (clip == null || audioSource == null)
            return;

        audioSource.PlayOneShot(clip, sfxVolume);
    }
}
