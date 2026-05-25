using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuAudioManager : MonoBehaviour
{
    
   [SerializeField] private AudioClip mainMenuMusic;
   [SerializeField] private AudioSource mainMenuMusicSource;
   [SerializeField] private AudioSource sfxSource;
   [SerializeField] public AudioClip fileDeletedSFX;
    // Start is called before the first frame update
    void Start()
    {
        mainMenuMusicSource.clip = mainMenuMusic;
        mainMenuMusicSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);

    }
}
