using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;
    private AudioSource audioSource;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            audioSource = GetComponent<AudioSource>();
            if (!audioSource.isPlaying) audioSource.Play();
        }
        else Destroy(gameObject);
    }

    public void SetVolume(float v)
    {
        if (audioSource != null) audioSource.volume = Mathf.Clamp01(v);
    }
}
