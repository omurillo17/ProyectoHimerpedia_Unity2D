using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance{get; private set;}
    public EventHandler MuerteJugador;
    public AudioClip soundDamage;
    public HUD hud;
    // Start is called before the first frame update
    public int AllPoints{get {return allPoints;}}
    private int allPoints;
    private int vidas = 3;
    public Canvas canva;
    public AudioClip soundDefeat;
    public AudioSource audioSourceToStop;

    
    void Awake(){
        if(Instance == null){
            Instance = this;
        }else{
            Debug.Log("Mas de un GameManager en escena");
        }
    }
    public void Score(int moreScore){
        allPoints += moreScore;
        hud.ActualizarPuntos(moreScore);
    }

    public void PerderVida(){
        AudioManager.Instance.playSound(soundDamage);
        vidas -= 1;
        hud.DesactivarVida(vidas);
        //SceneManager.LoadScene(0);
        if(vidas == 0){
            //SceneManager.LoadScene(2);
            if (audioSourceToStop != null && audioSourceToStop.isPlaying)
            {
                audioSourceToStop.Stop();
            }
            canva.gameObject.SetActive(true);
            AudioManager.Instance.playSound(soundDefeat);
            Time.timeScale = 0f;
            //MuerteJugador?.Invoke(this, EventArgs.Empty);
            //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        
    }

    public bool RecuperarVida(){
        if(vidas == 3){
            return false;
        }
        AudioManager.Instance.playSound(soundDamage);
        hud.ActivarVida(vidas);
        vidas += 1;
        return true;
    }
}