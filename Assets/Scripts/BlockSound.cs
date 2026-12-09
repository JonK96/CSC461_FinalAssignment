
using UnityEngine;

public class BlockButtonSound : MonoBehaviour
{
    public AudioSource audioSource;

    public void PlaySound()
    {
        if (audioSource != null)
        {
            audioSource.Play();
            Debug.Log("BLOCK GRABBED - SOUND PLAYED!");
        }
        else
        {
            Debug.LogWarning("AudioSource not assigned!");
        }
    }
}
