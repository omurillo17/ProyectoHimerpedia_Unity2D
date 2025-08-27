using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Winner : MonoBehaviour
{
    public Canvas Canva;
    public AudioClip soundWin;
    public AudioSource audioSourceToStop;

    private void OnTriggerEnter2D(Collider2D col){
        if(col.CompareTag("Player")){
            if (audioSourceToStop != null && audioSourceToStop.isPlaying)
            {
                audioSourceToStop.Stop();
            }
            Canva.gameObject.SetActive(true);
            AudioManager.Instance.playSound(soundWin);
            Time.timeScale = 0f;
        }
    }
}
