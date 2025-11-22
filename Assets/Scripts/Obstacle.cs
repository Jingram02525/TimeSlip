using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Obstacle : MonoBehaviour
{
    public float speed = 3f;

    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Random initial direction
        Vector2 dir = Random.insideUnitCircle.normalized;
        rb.linearVelocity = dir * speed;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Obstacle hit: " + collision.collider.name);
        
        // Current velocity
        Vector2 v = rb.linearVelocity;

        // Make sure we always have some horizontal component
        if (Mathf.Abs(v.x) < 0.1f)
        {
            // Give it a small horizontal push in a random direction
            v.x = (Random.value < 0.5f ? -1f : 1f) * 0.5f;
        }

        // Flip horizontal direction (bounce off vertical wall)
        v.x = -v.x;

        // Keep speed constant
        rb.linearVelocity = v.normalized * speed;
    }
}
