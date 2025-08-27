using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Controles : MonoBehaviour {
    public float speed, force;
    public float fuerzaGolpe;
    public LayerMask layerFloor;
    public float maxJumps;
    private Rigidbody2D rb;
    private bool direction = true;
    private BoxCollider2D boxCollider;
    private float remainJumps;
    private Animator anim;
    private bool canMove = true;
    public AudioClip soundJump;

    void Start(){
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        remainJumps=maxJumps;
        anim = GetComponent<Animator>();
    }

    void Update(){
        Movement();
        ProcessJump();
    }

    bool isFloor(){
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, new Vector2(boxCollider.bounds.size.x, boxCollider.bounds.size.y), 0f, Vector2.down, 0.2f, layerFloor);
        return raycastHit.collider != null;
    }
    void ProcessJump(){
        //if(!boxCollider.IsTouchingLayers(LayerMask.GetMask("Suelo"))){return;};

        if(isFloor()){
            remainJumps = maxJumps;
            anim.SetBool("Jump?", false);
        }
        if(Input.GetKeyDown(KeyCode.Space) && remainJumps > 0){
            anim.SetBool("Jump?", true);
            remainJumps--;
            rb.velocity = new Vector2(rb.velocity.x, 0f);
            rb.AddForce(Vector2.up * force, ForceMode2D.Impulse);
            AudioManager.Instance.playSound(soundJump);
        }
    }
    void Movement(){
        if(!canMove) return;
        float checkMovement = Input.GetAxis("Horizontal");
        
        if(checkMovement != 0f){
            anim.SetBool("Run?", true);
        }else{
            anim.SetBool("Run?", false);
        }

        rb.velocity = new Vector2(checkMovement * speed, rb.velocity.y);
        Orientation(checkMovement);
    }

    void Orientation(float checkMovement){
        if((direction == true && checkMovement <0) || (direction == false && checkMovement > 0 )){
            direction = !direction;
            transform.localScale = new Vector2(-transform.localScale.x, transform.localScale.y);
        }
    }

    public void AplicarGolpe(){
        canMove = false;
        Vector2 direccionGolpe;
        if(rb.velocity.x > 0){
            direccionGolpe = new Vector2(-1,1);
        }else{
            direccionGolpe = new Vector2(1,1);
        }
        rb.AddForce(direccionGolpe * fuerzaGolpe);
        StartCoroutine(EsperarYActivarMovimiento());
    }
    IEnumerator EsperarYActivarMovimiento(){
        yield return new WaitForSeconds(0.1f);
        
        while(!isFloor()){
            yield return null;
        }
        canMove = true;
    }
}

