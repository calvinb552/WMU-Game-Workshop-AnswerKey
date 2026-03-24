using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class enemyMovement : MonoBehaviour
{
    [SerializeField] private float rangeX = 1f;
    [SerializeField] private float rangeY = 0.3f;
    [SerializeField] private float speed = 5;
    public Transform player;
    public Transform playerTarget;
    public Animator _animator;
    public float health = 10;
    private Rigidbody2D rb;
    private enemyCombat enemycombat;

    private bool stun = false;

    void Awake()
    {
        enemycombat = GetComponent<enemyCombat>();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindWithTag("Player").transform;
        playerTarget = GameObject.FindWithTag("PlayerTarget").transform;
    }

    void FixedUpdate()
    {
    stun = enemycombat.isStunned;
    if (enemycombat.isDead) return;

    if (!stun)
    {
    float distX = Mathf.Abs(player.position.x - transform.position.x);
    float distY = Mathf.Abs(player.position.y - transform.position.y);

    if (distX > rangeX || distY > rangeY)
    {
        Vector2 dir = ((Vector2)playerTarget.position - (Vector2)transform.position).normalized;
        rb.velocity = dir * speed;
        if (rb.velocity.x < 0)
        {
            transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);       
        }
        else
        {
            transform.localScale = new Vector3(-0.5f, 0.5f, 0.5f); 
        }
    }
    else
    {
        rb.velocity = Vector2.zero;
        if ((player.position.x - transform.position.x) > 0)
        {
            transform.localScale = new Vector3(-0.5f, 0.5f, 0.5f);   
        }
        else
        {
            transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);    
        }
        _animator.SetBool("isAttacking", true);
    }
    if(rb.velocity != Vector2.zero)
    {
        _animator.SetBool("isWalking", true);
        _animator.SetBool("isAttacking", false);
    }
    if(rb.velocity == Vector2.zero)
    {
        _animator.SetBool("isWalking", false);        
    }
    }
    else
    {
        _animator.SetBool("isWalking", false);
        _animator.SetBool("isAttacking", false);            
    }
    }

    public IEnumerator die()
    {
        _animator.SetTrigger("Die");
        enemycombat.isDead = true;
        yield return new WaitForSeconds(5);
        Destroy(gameObject);
    }
    public void hurt()
    {
        _animator.SetTrigger("hurt");
    }
}
