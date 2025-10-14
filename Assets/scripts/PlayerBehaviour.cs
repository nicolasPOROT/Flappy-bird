using UnityEngine;

public class PlayerBehaviour : MonoBehaviour
{   
    private Rigidbody2D rb;
    public float jumpForce;
    private bool jumpPressed = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)){
            jumpPressed = true;
        }
    }
    
    private void FixedUpdate(){
        if (jumpPressed){
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(Vector2.up * jumpForce);
            jumpPressed = false;
        }
    }
}
