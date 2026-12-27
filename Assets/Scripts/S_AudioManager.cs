using UnityEngine;

public class S_AudioManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    AudioSource audioSource;
    public static S_AudioManager instance;
    [Header("Audio Clips")]
    
    [SerializeField] AudioClip Gamblescrolling;
    [SerializeField] AudioClip Gamblestop;
    [SerializeField] AudioClip LeverPull;
    [SerializeField] AudioClip buttonPress;
    [SerializeField] AudioClip jackpot;
    [SerializeField] AudioClip jackpotMusic;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    private void OnEnable()
    {
        
    }
    private void OnDisable()
    {
        
    }

    void Start()
    {
       if(audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>(); // adding audio source if audio source is not present in the game object
        }


    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void playGambleroll()
    {
        audioSource.clip = null;
        audioSource.clip = Gamblescrolling;
        audioSource.loop = true;
        audioSource.Play();
    }

    public void stopGambleroll()
    {
        audioSource.clip = null;
        audioSource.loop = false;
        audioSource.Stop();
    }

    public void playGamblerollend()
    {
  
        audioSource.PlayOneShot(Gamblestop);
    }

    public void playLeverPullSound()
    {
  
        audioSource.PlayOneShot(LeverPull);
    }

    public void playbuttonSound()
    {
  
        audioSource.PlayOneShot(buttonPress);
    }

    public void playjackpotSound()
    {
  
        audioSource.PlayOneShot(jackpot);
       
    }

    public void playCreditsSound()
    {

        audioSource.clip = null;
        audioSource.clip = jackpotMusic;
        audioSource.loop = true;
        audioSource.Play();

    }

    public void stopCreditsSound()
    {
        audioSource.loop = false;
        audioSource.Stop();
        audioSource.clip = null;
    }
   
    




}
