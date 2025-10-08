using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public AudioSource audioSource;

    public AudioClip yayClip;

    public AudioClip[] crashClips;

    public int totalCash = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddCash(int amount)
    {
        totalCash += amount;
        Debug.Log("Total cash is now $" + totalCash);
    }


    public void PlaySound(AudioClip clip)
    {
        if (audioSource && clip)
        {
            audioSource.PlayOneShot(clip);
        }
    }
    
    public void PlayRandomCrash()
    {
        if (crashClips == null || crashClips.Length == 0)
            return;

        int index = Random.Range(0, crashClips.Length);
        audioSource.PlayOneShot(crashClips[index]);
    }
}

