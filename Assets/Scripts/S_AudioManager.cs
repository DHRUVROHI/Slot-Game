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
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>(); // adding audio source if audio source is not present in the game object
        }
    }

    public void playGambleroll()
    {
      
        audioSource.clip = Gamblescrolling;
        audioSource.volume = 1f;

        audioSource.loop = true;
        audioSource.Play();
    }

    public void stopGambleroll()
    {
      
        audioSource.loop = false;
        audioSource.Stop();
    }

    public void playGamblerollend()
    {
        audioSource.volume = 1f;

        audioSource.PlayOneShot(Gamblestop);
    }

    public void playLeverPullSound()
    {
        audioSource.volume = 1f;
        audioSource.PlayOneShot(LeverPull);
    }

    public void playbuttonSound()
    {
        audioSource.volume = 0.7f;

        audioSource.PlayOneShot(buttonPress);
    }

    public void playjackpotSound()
    {
        audioSource.volume = 1f;

        audioSource.PlayOneShot(jackpot);
       
    }

    public void playCreditsSound()
    {

       
        audioSource.clip = jackpotMusic;
        audioSource.loop = true;
        audioSource.volume = 0.7f;
        audioSource.Play();

    }

    public void stopCreditsSound()
    {
        audioSource.loop = false;
        audioSource.Stop();
     
    }
   
    




}
