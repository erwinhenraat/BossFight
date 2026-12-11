using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    [SerializeField] private Dictionary<string, AudioClip> auClips = new Dictionary<string, AudioClip>();


    [SerializeField] private List<AudioClip> audioClips = new List<AudioClip>();

    private AudioSource audioSource;


    private void Awake()
    {
        // controleren of er al een ScoreManager bestaat
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        // dit is nu de enige ScoreManager in de scene
        instance = this;
        audioSource = GetComponent<AudioSource>();

        
    }
    public void PlaySound(AudioClip ac) { 
        audioSource.clip = ac;
        audioSource.Play();
    }
}
