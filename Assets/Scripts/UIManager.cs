using System;
using NUnit.Framework.Internal.Commands;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static event Action onPauseClicked;
    public static event Action onResumeClicked;
    public int secondsToSwitch = 5;
    public AudioSource musicSource;
   
    public void PauseClick() 
    {
        onPauseClicked?.Invoke();
    }

    public void ResumeClick()
    {
        onResumeClicked?.Invoke();
    }
    public void ForwardMusic()  => Skip(secondsToSwitch);
    public void BackwardMusic() => Skip(-secondsToSwitch);

    private void Skip(float delta)
    {
      float newTime = musicSource.time + delta;

      if (newTime < 0f)
          newTime = 0f;
      else if (newTime >= musicSource.clip.length)
          newTime = 0f; 

      musicSource.time = newTime;
    }

}
