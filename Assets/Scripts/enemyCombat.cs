using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyCombat : MonoBehaviour
{
    public float maxHealth = 10;
    public float damage = 100;
    public float damageModifier = 1;
    public float knockbackForce = 5;
    public float stunDuration = 1;
    public bool isStunned = false;
    public bool isDead = false;

    private float health = 0;
    [SerializeField] private GameObject player;
    private enemyMovement enemymovement;
    private playerCombat playercombat;
    

    [SerializeField] private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enemymovement = GetComponent<enemyMovement>();
        health = maxHealth;
    }

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        playercombat = player.GetComponentInChildren<playerCombat>();
    }

    public void attack()
    {
        playercombat.takeDamage(damage);
    }

    public void onAttacked(float damage, bool knockback, Vector2 direction)
    {
        if (isDead) return;

        health -= damage;
        enemymovement.hurt();
        if (health <= 0)
        {
            isDead = true;
            StartCoroutine(enemymovement.die());
        }
        if (knockback)
        {
            this.knockback(direction);
        }
    }

    public void knockback(Vector2 direction)
    {
    StartCoroutine(ApplyKnockback(direction)); 
    }
    IEnumerator ApplyKnockback(Vector2 direction)
{
    isStunned = true; // set BEFORE physics step
    yield return new WaitForFixedUpdate();
    rb.velocity = Vector2.zero;
    rb.AddForce(direction.normalized * knockbackForce, ForceMode2D.Impulse);
    yield return new WaitForSeconds(stunDuration);
    isStunned = false;
}
}
