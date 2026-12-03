using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private AudioClip[] audioClips;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            audioSource.clip = audioClips[0];
            audioSource.Play();
        }

        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            audioSource.clip = audioClips[1];
            audioSource.Play();
        }

        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            audioSource.clip = audioClips[2];
            audioSource.Play();
        }

        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            audioSource.Stop();
        }
    }
}