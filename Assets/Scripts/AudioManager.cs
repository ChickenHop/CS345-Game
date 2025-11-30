using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] public AudioSource audioSource;
    public static AudioManager instance;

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
        AudioManager.instance.PlaySound(clip,nolue);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
