using UnityEngine;

// Every sound effect in the game, played flat (not 3D) through one AudioSource.
// Each list holds variations of the same sound; one is picked at random.
public class Sound : MonoBehaviour
{
    public AudioClip[] empty, switchGun, bulletHitsWall;
    public AudioClip[] zombieHit, zombieDies, zombieGroan, playerHurt;
    public AudioClip[] pickupAmmo, pickupWood, build, barricadeHit, barricadeBreaks;
    public AudioClip[] nightFalls, dayBreaks, win, lose;
    public AudioClip[] footsteps, woodSteps;
    public AudioClip[] explosion;

    AudioSource source;

    void Awake() => source = GetComponent<AudioSource>();

    public void Play(AudioClip[] clips, float volume = 1f)
    {
        if (clips == null || clips.Length == 0) return;
        source.PlayOneShot(clips[Random.Range(0, clips.Length)], volume);
    }
}
