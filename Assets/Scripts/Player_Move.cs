using UnityEngine;
using UnityEngine.InputSystem;

public class playerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f; // Speed of the player movement
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject enemyTarget;
    [SerializeField] private float enemyRange = 1.0f;
    private Rigidbody2D rb; // Reference to the Rigidbody2D component
    private Vector2 movement; // Variable to store movement input
    private playerCombat playercombat;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Get the Rigidbody2D component attached to the player
        playercombat = GetComponentInChildren<playerCombat>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (playercombat.dead) return;
        rb.velocity = movement * speed; // Set the velocity of the Rigidbody2D based on movement input and speed
        if (rb.velocity.x > 0)
        {
            _spriteRenderer.flipX = false;
            playercombat.flipHitbox(false);
            enemyTarget.transform.position = player.transform.position + new Vector3(enemyRange, 0, 0); 
        }
        else if (rb.velocity.x < 0)
        {
            _spriteRenderer.flipX = true;
            playercombat.flipHitbox(true);
            enemyTarget.transform.position = player.transform.position + new Vector3(-1 * enemyRange, 0, 0); 
        }
        if (rb.velocity == Vector2.zero)
        {
            _animator.SetBool("isRunning", false);
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>(); // Update the movement variable with the new direction input
        _animator.SetBool("isRunning", true);
    }
}
