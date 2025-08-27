using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zaphire : MonoBehaviour
{
   public int value = 1;
    public AudioClip soundGem;
    private void OnTriggerEnter2D(Collider2D collision){
        if(collision.CompareTag("Player")){
            GameManager.Instance.Score(value);
            AudioManager.Instance.playSound(soundGem);
            Destroy(this.gameObject);
        }

    }
}
