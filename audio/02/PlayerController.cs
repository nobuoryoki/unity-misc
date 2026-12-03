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
            audioSource.PlayOneShot(audioClips[0]);
        }

        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            audioSource.PlayOneShot(audioClips[1]);
        }

        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            audioSource.PlayOneShot(audioClips[2]);
        }

        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            audioSource.Stop();
        }
    }
}