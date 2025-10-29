using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float jumpForce = 15f; //how big the jump is
    private Rigidbody2D rb;
    private bool isGrounded; //checks if player is touching the ground
    private int jumpCount;

    private bool allowScore = false; // don't update score until after one jump

    public AudioClip jumpSound;
    public AudioClip hitSound;
    private AudioSource audioSource;

    void Start() {
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = new Vector2(rb.velocity.x, 0f); //start with no speed
    
        audioSource = GetComponent<AudioSource>();
    }

    void Update() {
        if (Input.GetKeyDown(KeyCode.Space)) //jump when spacebar is pressed
            Jump();
    }

    void Jump() {
        if (isGrounded || jumpCount < 2) { //allow jump or double jump if player is on ground
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            jumpCount++;

            if(jumpSound != null && audioSource != null) {
                audioSource.PlayOneShot(jumpSound);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D col) { //detect ground collision
        if (col.gameObject.CompareTag("Ground")) {
            isGrounded = true;
            jumpCount = 0;

            if (allowScore) {
                FindObjectOfType<GameManager>().AddScore();
            }
        }
    }

    private void OnCollisionExit2D(Collision2D col) { //not grounded once player has jumped
        if (col.gameObject.CompareTag("Ground"))
            isGrounded = false;
            allowScore = true; //allow score update after leaving ground once
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Obstacle")) {
            if (hitSound != null) {
                audioSource.PlayOneShot(hitSound);
            }

            FindObjectOfType<GameManager>().GameOver(); // When the player hits fence, end the game
            Debug.Log("Player hit obstacle!");
        }
    }
}
