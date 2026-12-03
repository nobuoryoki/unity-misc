using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            audioSource.Play();
        }

        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            audioSource.Stop();
        }

        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            audioSource.Pause();
        }

        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            audioSource.UnPause();
        }
    }
}