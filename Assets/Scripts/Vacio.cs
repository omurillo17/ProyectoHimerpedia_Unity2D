using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vacio : MonoBehaviour
{   
    Vector2 spawnPoint;
    void Start(){
        spawnPoint = transform.position;
    }

    private void OnTriggerEnter2D(Collider2D col){
        if(col.CompareTag("Vacio")){
            transform.position = spawnPoint;
            GameManager.Instance.PerderVida();
        }
    }
}
