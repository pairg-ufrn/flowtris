using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
   [SerializeField] AudioSource calmMusicSource; //the source of calm background music played
   [SerializeField] AudioSource hurryMusicSource; //the source of hurry background music played
   [SerializeField] AudioSource sfxSource;
   [SerializeField] AudioSource gameOverMusicSource;

   [SerializeField] public AudioClip backgroundCalmMusic;
   [SerializeField] public AudioClip backgroundHurryMusic;
   [SerializeField] public AudioClip backgroundGameOverMusic;
   [SerializeField] public AudioClip backgroundSurveyStateMusic;
   [SerializeField] public AudioClip backgroundSurveyDispMusic;
   [SerializeField] public AudioClip backgroundTCLE;
   [SerializeField] public AudioClip backgroundBoringMusic;
   [SerializeField] public AudioClip clearLineSFX;
   [SerializeField] public AudioClip speedUpClip;
   [SerializeField] public AudioClip slowDownClip;
   [SerializeField] public AudioClip errorSFX;
   [SerializeField] public AudioClip misionRingfx;
   [SerializeField] public AudioClip fasterFastestSpeedSFX;
   [SerializeField] public AudioClip progressMissionSFX;
   [SerializeField] public AudioClip clearMissionSFX;






   private void Awake()
   {
          if(!PlayerPrefs.HasKey("difficultyLevel"))
          {
               PlayerPrefs.SetInt("difficultyLevel", 1);// 0 is easy, 1 is balanced, 2 is hard
          }
          int difficultySelected = PlayerPrefs.GetInt("difficultyLevel");
          if(difficultySelected == 0)//boring mode has a boring distinct music
          {
               hurryMusicSource.clip = backgroundGameOverMusic;
               calmMusicSource.clip = backgroundGameOverMusic;
          }
          else{
               hurryMusicSource.clip = backgroundHurryMusic;
               calmMusicSource.clip = backgroundCalmMusic;
          }
          
          gameOverMusicSource.clip = backgroundGameOverMusic;
          hurryMusicSource.Play();
          calmMusicSource.Play();
          gameOverMusicSource.Stop();
          StartCoroutine(Crossfade(hurryMusicSource, calmMusicSource, 0f));
   }

   public void PlaySFX(AudioClip clip)
   {
        sfxSource.PlayOneShot(clip);

   }


   public void ChangeCurrentBGM(bool bgmIsCalmMusic)
   {
     //Debug.Log("AudioManager.ChangeCurrentBGM//bgmiscalmmusic = " + bgmIsCalmMusic);

        if (bgmIsCalmMusic == true && calmMusicSource.isPlaying == true)
     {
          //do nothing, since the musicit's supposed to play is already the right one
     }
     else if(bgmIsCalmMusic == false && hurryMusicSource.isPlaying == true)
     {
          //do nothing, since the musicit's supposed to play is already the right one
     }
     else{
          //in this case, we need to change the music to a new one
          if(bgmIsCalmMusic == true)
          {
               /*hurryMusicSource.Pause();
               calmMusicSource.Play();*/
               calmMusicSource.Play();
               hurryMusicSource.Play();
               StartCoroutine(Crossfade(hurryMusicSource, calmMusicSource, 0.5f));
          }
          else{
               //the BGM is the hurry music. Let's first play SFX saying a warning to the player
               //sfxSource.PlayOneShot(warningClip);
               /*calmMusicSource.Pause();
               hurryMusicSource.Play();*/
               calmMusicSource.Play();
               hurryMusicSource.Play();
               StartCoroutine(Crossfade(calmMusicSource, hurryMusicSource, 0.5f));

          }
     }
   }

    public void ChangeCurrentBGMToBoringMusic()
    {
        hurryMusicSource.Stop();
        calmMusicSource.Stop();

        hurryMusicSource.clip = backgroundBoringMusic;
        calmMusicSource.clip = backgroundBoringMusic;

        calmMusicSource.Play();

    }

    public void ChangeCurrentBGMToStateSurveyMusic()
    {
        Debug.Log("changing music to survey music");
        hurryMusicSource.Stop();
        calmMusicSource.Stop();
        gameOverMusicSource.Stop();

        hurryMusicSource.clip = backgroundSurveyStateMusic;
        calmMusicSource.clip = backgroundSurveyStateMusic;

        calmMusicSource.Play();

        StartCoroutine(Crossfade(hurryMusicSource, calmMusicSource, 0f));
    }

    public void ChangeCurrentBGMToTCLEMusic()
    {
        Debug.Log("changing current bgm to TCLE music");
        hurryMusicSource.Stop();
        calmMusicSource.Stop();
        gameOverMusicSource.Stop();

        hurryMusicSource.clip = backgroundTCLE;
        calmMusicSource.clip = backgroundTCLE;

        calmMusicSource.Play();

        StartCoroutine(Crossfade(hurryMusicSource, calmMusicSource, 0f));
    }

    public void ChangeCurrentBGMToDispMusic()
    {
        Debug.Log("changing current bgm to dispositional music");
        hurryMusicSource.Stop();
        calmMusicSource.Stop();
        gameOverMusicSource.Stop();

        hurryMusicSource.clip = backgroundSurveyDispMusic;
        calmMusicSource.clip = backgroundSurveyDispMusic;

        calmMusicSource.Play();

        StartCoroutine(Crossfade(hurryMusicSource, calmMusicSource, 0f));
    }

    public void ChangeCurrentBGMToNormalMusic()
    {
        hurryMusicSource.Stop();
        calmMusicSource.Stop();
        gameOverMusicSource.Stop();

        hurryMusicSource.clip = backgroundHurryMusic;
        calmMusicSource.clip = backgroundCalmMusic;

        calmMusicSource.Play();

        StartCoroutine(Crossfade(hurryMusicSource, calmMusicSource, 3f));

    }

    private IEnumerator Crossfade(AudioSource fadeOut, AudioSource fadeIn, float duration)
   {
     float timer = 0f;

     while (timer < duration)
     {
          fadeOut.volume = Mathf.Lerp(1f, 0f, timer / duration);
          fadeIn.volume = Mathf.Lerp(0f, 1f, timer / duration);
          timer += Time.deltaTime;
          yield return null;
     }

     fadeOut.Stop();
     fadeIn.volume = 1f;
   }

   public void changeMusicToGameOver()
   {
        hurryMusicSource.Stop();
        calmMusicSource.Stop();
        gameOverMusicSource.Play();
        StartCoroutine(Crossfade(calmMusicSource, gameOverMusicSource, 3f));
        Debug.Log("changed music to game over. audioManagger is playing=" + AudioListener.pause + "; timescale = " + Time.timeScale + "; gameOverMusicSouce is playing:" + gameOverMusicSource.isPlaying);
   }






}
