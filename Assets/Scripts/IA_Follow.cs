using System.Collections;
using System.Collections.Generic;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.UIElements;

public class IA_Follow : MonoBehaviour
{
    private Transform player;
    private Rigidbody2D rb;
    public float minDistance, speed;
    private bool direction = true;
    void Start(){
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindWithTag("Player").transform;

        if (player != null)
        {
            Update();
        }
        else
        {
            Debug.LogError("No se pudo encontrar el jugador (Player) en la escena.");
        }
    }
    void Update()
    {
        Follow();
    }

    private void Follow(){
        if(Vector2.Distance(transform.position, player.position) > minDistance){
            transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        }
        bool isPlayerRight = transform.position.x < player.transform.position.x;
        Orientation(isPlayerRight);
    }
    private void OnCollisionEnter2D(Collision2D collision){
        if(collision.gameObject.CompareTag("Player")){
            GameManager.Instance.PerderVida();
            //transform.position = spawnPoint; //Borrar para mas bonito
            collision.gameObject.GetComponent<Controles>().AplicarGolpe();
        }
    }
    private void Orientation(bool isPlayerRight){
        if((direction && !isPlayerRight) || (!direction && isPlayerRight)){
            direction = !direction;
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }
}
