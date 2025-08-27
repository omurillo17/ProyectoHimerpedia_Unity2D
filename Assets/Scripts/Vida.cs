using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vida : MonoBehaviour
{
    public AudioClip soundVida;
    private void OnTriggerEnter2D(Collider2D collision){
        if(collision.gameObject.CompareTag("Player")){
            bool vidaRecuperada = GameManager.Instance.RecuperarVida();
            if(vidaRecuperada){
                AudioManager.Instance.playSound(soundVida);
                Destroy(this.gameObject);
            }
        }
    }
}
