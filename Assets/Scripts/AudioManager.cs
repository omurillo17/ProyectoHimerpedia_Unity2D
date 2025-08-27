using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditorInternal;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    //public static AudioManager Instance;
    public static AudioManager Instance{get ;private set;}
    private AudioSource audioSource;
    
    private void Awake(){
        if(Instance == null){
            Instance = this;
        }else{
            Debug.Log("2 AudioManager");
        }
    }
    void Start(){
        audioSource = GetComponent<AudioSource>();
    }

    public void playSound(AudioClip sound){
        audioSource.PlayOneShot(sound);
    }
}
