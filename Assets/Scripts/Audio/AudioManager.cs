using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    public void PlaySFX(AudioClip clip) //Plays an audio clip
    {
        audioSource.PlayOneShot(clip);
    }
}
