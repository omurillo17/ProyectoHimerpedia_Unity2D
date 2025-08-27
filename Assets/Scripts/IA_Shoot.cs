using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class IA_Shoot : MonoBehaviour
{
    public GameObject projectil;
     public AudioClip soundShoot; 
    public float timeShoot;
    void Start()
    {
        StartCoroutine(Shoot());
    }
    IEnumerator Shoot(){
        while(true){
            yield return new WaitForSeconds(timeShoot);
            Instantiate(projectil, transform.position, Quaternion.identity);
            AudioManager.Instance.playSound(soundShoot);
        }
    }
}
