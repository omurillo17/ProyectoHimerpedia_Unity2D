using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatafromaMovil : MonoBehaviour
{
    [SerializeField] private Transform[] pointsMovement;
    public float speedMovement;
    private int nexPlatform = 1;
    private bool orderPlatforms = true;
    private void Update(){
        if(orderPlatforms && nexPlatform + 1 >= pointsMovement.Length){
            orderPlatforms = false;
        }
        if(!orderPlatforms && nexPlatform <= 0){
            orderPlatforms = true;
        }
        if(Vector2.Distance(transform.position, pointsMovement[nexPlatform].position) < 0.1f){
            if(orderPlatforms){
                nexPlatform += 1;
            }else{
                nexPlatform -= 1;
            }
        }
        transform.position = Vector2.MoveTowards(transform.position, pointsMovement[nexPlatform].position, speedMovement * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D player){
        if(player.gameObject.CompareTag("Player")){
            player.transform.SetParent(this.transform);
        }
    }

    private void OnCollisionExit2D(Collision2D player){
        if(player.gameObject.CompareTag("Player")){
            player.transform.SetParent(null);
        }
    }
}
