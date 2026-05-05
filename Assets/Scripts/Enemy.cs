using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    public Transform player;
    public float speed = 2f;
    public float detectionRadius = 5f;  // how far the sibling can "see"

    private Rigidbody2D rb;
    private bool playerInRange = false;

    void OnTriggerEnter2D(Collider2D other)
{
    Debug.Log("Trigger hit: " + other.gameObject.name); // add this line
    if (other.CompareTag("Player"))
    {
        GameOverManager.Instance.ShowGameOver();
    }
}

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        float distance = Vector2.Distance(transform.position, player.position);
        playerInRange = distance <= detectionRadius;

        if (playerInRange)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            rb.linearVelocity = direction * speed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero; // stop moving if player is far
        }
    }
/*
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameOverManager.Instance.ShowGameOver();
        }
    }
*/
    // Circle Radius WHElper
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}