using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Escenas : MonoBehaviour
{
    public int Escena;
    private void OnTriggerEnter2D(Collider2D col){
        if(col.CompareTag("Player")){
            SceneManager.LoadScene(Escena);
        }
    }
}
