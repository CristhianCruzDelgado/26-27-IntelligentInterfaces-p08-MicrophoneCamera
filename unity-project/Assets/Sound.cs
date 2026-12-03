using UnityEngine;

public class Sound : MonoBehaviour
{
    public AudioClip cubeSound;
    public AudioClip knightSound;
    public AudioClip villainSound;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnCollisionEnter(Collision other)
    {
        AudioClip clip = ClipFor(other.gameObject);
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    private AudioClip ClipFor(GameObject arrived)
    {
        if (arrived.CompareTag("Cube")) return cubeSound;
        if (arrived.CompareTag("Knight")) return knightSound;
        if (arrived.CompareTag("Villain")) return villainSound;
        return null;
    }
}