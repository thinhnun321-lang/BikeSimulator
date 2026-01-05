using UnityEngine;

public class MusicManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static MusicManager Instance;

    public AudioSource audioFXM;
    public AudioClip musicBG;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(Instance);
        }
        else
        {
            Destroy(this);
        }
    }
    private void OnValidate()
    {
        if (audioFXM == null)
        {
            audioFXM = gameObject.AddComponent<AudioSource>();
            audioFXM.playOnAwake = false;
        }
    }

    public void OnPlayMusic()
    {
        audioFXM.PlayOneShot(musicBG);
        audioFXM.playOnAwake = true;
        audioFXM.loop = true;
    }
}
