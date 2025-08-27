using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Enemy : MonoBehaviour
{
   public GameObject objetoAmover;

    public Transform startPoint;
    public Transform endPoint;

    public float Velocidad;

    private Vector3 MoverHacia;

    // Start is called before the first frame update
    void Start()
    {
        MoverHacia = endPoint.position;
    }

    // Update is called once per frame
    void Update()
    {
        objetoAmover.transform.position = Vector3.MoveTowards(objetoAmover.transform.position, MoverHacia, Velocidad * Time.deltaTime);

        if (objetoAmover.transform.position == endPoint.position)
        {
            MoverHacia = startPoint.position;
            GirarImagenHorizontalmente();
        }

        if (objetoAmover.transform.position == startPoint.position)
        {
            MoverHacia = endPoint.position;
            GirarImagenHorizontalmente();
        }
    }

    private void GirarImagenHorizontalmente()
    {
        Vector3 scale = objetoAmover.transform.localScale;
        scale.x *= -1; // Invierte la escala en el eje x para girar horizontalmente
        objetoAmover.transform.localScale = scale;
    }
    
    private void OnCollisionEnter2D(Collision2D other){
        if(other.gameObject.CompareTag("Player")){
            GameManager.Instance.PerderVida();
        }
    }
}
