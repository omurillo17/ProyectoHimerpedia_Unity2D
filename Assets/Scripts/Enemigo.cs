using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pruebaEnemigo : MonoBehaviour
{
    public float cooldownAtack;
    private bool canAtack = true;
    private SpriteRenderer sR;
    //Vector2 spawnPoint; //Borrar para mas bonito
    void Start(){
        //spawnPoint = transform.position; //Borrar para mas bonito
        sR = GetComponent<SpriteRenderer>();
    }
    private void OnCollisionEnter2D(Collision2D collision){
        if(collision.gameObject.CompareTag("Player")){
            if(!canAtack) return;
            canAtack = false;
            Color color = sR.color;
            color.a = 0.5f;
            sR.color = color;
            GameManager.Instance.PerderVida();
            collision.gameObject.GetComponent<Controles>().AplicarGolpe();
            Invoke("reactivarAtaque", cooldownAtack);

        }
    }
    void reactivarAtaque(){
        canAtack = true;    
        Color c = sR.color;
        c.a = 1f;
        sR.color = c;
    }
}
