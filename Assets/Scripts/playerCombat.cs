using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class playerCombat : MonoBehaviour
{

    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    private Rigidbody2D rb; // Reference to the Rigidbody2D component
private int comboStep = 0;
private float comboTimer = 0f;
private bool attackQueued = false;
private bool waitingForInput = false; // Are we in the grace period after an animation?

[SerializeField] private float comboWindow = 0.6f; // Grace period after animation ends

public float baseDamage = 1;
public float baseDamageModifier = 1;
private float damage = 0;
public float health = 0;
public float maxHealth = 100;
public bool dead = false;
public float critDamageModifier = 1.5f;
public float damageModifier = 1;
public float knockback = 1;
public bool isCrit = false;
public GameObject hitboxCenter;
public Vector2 hitboxSize;
public LayerMask enemyLayer;
private float attackSafetyTimeout = 0f;
private const float MAX_ATTACK_DURATION = 1.0f; // tune to your longest attack clip

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        damage = baseDamage * damageModifier;
        health = maxHealth;

        Debug.Log("Animator is: " + _animator);
    Debug.Log("Animator has controller: " + (_animator != null ? _animator.runtimeAnimatorController?.name : "NULL ANIMATOR"));
    }

    void Update()
{
    if (health <= 0)
    {
        dead = true;
        _animator.SetBool("dead", true);
    }
    if (waitingForInput && !dead)
    {
        _animator.SetTrigger("Idle");
        _animator.SetInteger("ComboStep", 0);

        if (comboStep > 0 && !waitingForInput)
        {
        attackSafetyTimeout -= Time.deltaTime;
        if (attackSafetyTimeout <= 0f)
            ResetCombo();
        }

        comboTimer -= Time.deltaTime;
        if (comboTimer <= 0f)
        {
            // Grace period expired with no input — reset combo
            waitingForInput = false;
            comboStep = 0;
            attackQueued = false;
            _animator.SetInteger("ComboStep", 0);
        }
        else if (attackQueued)
        {
            // Player clicked during grace period, fire next attack
            attackQueued = false;
            waitingForInput = false;
            TriggerAttack();
        }
    }
}

public void Attack(InputAction.CallbackContext context)
{
    if (context.performed && !dead)
    {
        if (comboStep == 0)
            TriggerAttack();          // Start combo fresh
        else
            attackQueued = true;      // Queue it for after animation ends
    }
}

private void TriggerAttack()
{
    DetectHit();
    comboStep++;
    if (comboStep > 3) comboStep = 1;
    attackSafetyTimeout = MAX_ATTACK_DURATION;

    _animator.SetInteger("ComboStep", comboStep);
}

// Called by Animation Event at the end of each attack clip
public void OnAttackAnimationEnd()
{
    waitingForInput = true;       // Start the grace period
    comboTimer = comboWindow;     // Begin countdown
    
}

private void DetectHit()
{
    Collider2D[] hits = Physics2D.OverlapBoxAll(hitboxCenter.transform.position, hitboxSize, 0f, enemyLayer);
    for(int i = 0; i < hits.Length; i++)
    {
        Debug.Log(hits.Length);
        Vector3 direction = (hits[i].transform.position - transform.position).normalized;
        enemyCombat enemycombat = hits[i].gameObject.GetComponentInParent<enemyCombat>();
        enemycombat.onAttacked(damage, true, direction);
    }
}

public void flipHitbox(bool right)
{
    if(!right)
        hitboxCenter.transform.localPosition = new Vector3(0.3f, -0.7f, 0);
    else
        hitboxCenter.transform.localPosition = new Vector3(-1.66f, -0.7f, 0);
}

public void takeDamage(float damage)
{
    if (!dead)
    {
        ResetCombo();
        health -= damage;
        _animator.SetTrigger("hurt");        
    }       
}

public void ResetCombo()
{
    comboStep = 0;
    attackQueued = false;
    waitingForInput = false;
    comboTimer = 0f;
    _animator.SetInteger("ComboStep", 0);
}
}
