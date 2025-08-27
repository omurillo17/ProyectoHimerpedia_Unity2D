using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Proyectil : MonoBehaviour
{
    public float speed;
    private Rigidbody2D rb;
    private Transform player;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindWithTag("Player").transform;

        if (player != null)
        {
            launchProjectile();
        }
        else
        {
            Debug.LogError("No se pudo encontrar el jugador (Player) en la escena.");
        }
    }

    private void launchProjectile(){
        Vector2 directionToPlayer = (player.position - transform.position).normalized;
        rb.velocity = directionToPlayer * speed;

        // Calcular la rotación para que el proyectil mire hacia la dirección del movimiento
        float angle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        transform.rotation = rotation;

        StartCoroutine(destroyProjectile());
    }

    IEnumerator destroyProjectile()
    {
        float destroyTime = 5f;
        yield return new WaitForSeconds(destroyTime);
        Destroy(gameObject);
    }

    private void OnCollisionEnter2D()
    {
        GameManager.Instance.PerderVida();
        Destroy(gameObject);
    }
}

