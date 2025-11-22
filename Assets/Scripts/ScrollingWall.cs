using UnityEngine;

public class ScrollingWall : MonoBehaviour
{
    public float speed = 3f;

    private float spriteHeight;

    void Awake()
    {
        // Get the height of the sprite in world units
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        spriteHeight = sr.bounds.size.y;
    }

    void Update()
    {
        // Move down over time
        transform.Translate(Vector2.down * speed * Time.deltaTime);

        // If this wall has moved completely off the bottom of the screen,
        //move it up by two sprite heights to loop behind the other one.
        if (transform.position.y <= -spriteHeight)
        {
            transform.position += new Vector3(0f, spriteHeight * 2f, 0f);
        }
    }
}
