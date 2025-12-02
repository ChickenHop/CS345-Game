using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] public AudioSource audioSource;
    public static AudioManager instance;
    public AudioClip audioClip;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    
    public void PlaySound(AudioClip clip,float volume)
    {
        audioSource.PlayOneShot(clip,volume);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }
    public void Playclick()
    {
        audioSource.PlayOneShot(audioClip);
        Debug.Log("click");
    }
}
