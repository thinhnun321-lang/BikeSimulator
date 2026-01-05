using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    public AudioSource audioFX;
    public AudioClip soundCountDownStart;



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
        if (audioFX == null)
        {
            audioFX = gameObject.AddComponent<AudioSource>();
            audioFX.playOnAwake = false;
        }
    }
  
    public void PlaySoundCountDownStart()
    {
        audioFX.PlayOneShot(soundCountDownStart);
        
    }

}
