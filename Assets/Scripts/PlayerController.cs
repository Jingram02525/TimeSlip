using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    private Vector2 moveInput;
    
    // Update is called once per frame
    void Update()
    {
        // Move based on input
        transform.Translate(moveInput * speed * Time.deltaTime);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Hazard"))
        {
            Debug.Log("GAME OVER: hit" + collision.collider.name);

            // Destroy the ship
            Destroy(gameObject);

            // Freeze the game so everything stops
            Time.timeScale = 0f;
        }
    }
}
