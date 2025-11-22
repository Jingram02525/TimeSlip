using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Obstacle_V2 : MonoBehaviour
{
    public float speed = 3f;
    [Range(0f, 1f)]
    public float minHorizontalFraction = 0.4f;  // how "sideways" it must be after hitting a wall

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("Obstacle_V2: Missing Rigidbody2D on " + gameObject.name, this);
            enabled = false;
            return;
        }

        // Random initial direction
        Vector2 dir = Random.insideUnitCircle.normalized;
        rb.linearVelocity = dir * speed;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Extra safety checks to avoid NullReference
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                Debug.LogError("Obstacle_V2: Rigidbody2D still null on collision for " + gameObject.name, this);
                return;
            }
        }

        if (collision == null)
        {
            Debug.LogWarning("Obstacle_V2: Collision2D was null on " + gameObject.name, this);
            return;
        }

        if (collision.contactCount <= 0 || collision.contacts == null || collision.contacts.Length == 0)
        {
            // No usable contact info, just ignore this collision
            return;
        }

        Vector2 normal = collision.contacts[0].normal;
        Vector2 v = rb.linearVelocity;

        // Decide whether we hit a vertical or horizontal surface
        if (Mathf.Abs(normal.x) > Mathf.Abs(normal.y))
        {
            // VERTICAL surface (side wall / side of obstacle): bounce back INTO the lane

            // Flip X
            v.x = -v.x;

            // Enforce a minimum horizontal component so it doesn't "stick" to the wall
            float minHorizontal = minHorizontalFraction * speed;

            if (Mathf.Abs(v.x) < minHorizontal)
            {
                float sign = Mathf.Sign(v.x);
                if (Mathf.Abs(sign) < 0.1f)
                {
                    // If velocity was almost vertical, use the wall normal to choose direction
                    sign = -Mathf.Sign(normal.x);
                }

                v.x = sign * minHorizontal;
            }

            // Slightly reduce vertical so it doesn't just slide along the wall
            v.y *= 0.8f;
        }
        else
        {
            // HORIZONTAL surface (top/bottom) → flip Y
            v.y = -v.y;
        }

        // If somehow almost stopped, give it a fresh random push
        if (v.sqrMagnitude < 0.001f)
        {
            v = Random.insideUnitCircle.normalized * speed;
        }

        rb.linearVelocity = v.normalized * speed;
    }
}
