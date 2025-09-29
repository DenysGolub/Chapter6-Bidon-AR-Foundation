using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class CharacterSetup : MonoBehaviour
{
    public AudioSource backgroundSource;
    public GameObject characterPrefab;  
    
    private Animator animator;
    private AudioSource sfxSource;

    
    void Start()
    {
        animator = GetComponent<Animator>();
        sfxSource = GetComponent<AudioSource>();
        
        sfxSource.Play();
    }

    void OnEnable()
    {
        UIManager.onPauseClicked += StopAnimation;
        UIManager.onResumeClicked += ResumeAnimation;
    }

    void OnDisable()
    {
        UIManager.onPauseClicked -= StopAnimation;
        UIManager.onResumeClicked -= ResumeAnimation;
    }

    private void StopAnimation() => animator.enabled = false;
    private void ResumeAnimation() => animator.enabled = true;
}