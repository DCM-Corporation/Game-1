using UnityEngine;

public class player : MonoBehaviour
{
    public float speed = 3;
    private Rigidbody2D rb2d;
    private float move;

    public float jumpForce = 4;
    private bool isGrounded;
    public Transform groundCheck;
    public float groundRound = 0.1f;
    public LayerMask groundLayer;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>(); //para acceder al componente de fisicas en unity
        
    }

    
    void Update()
    {
        move = Input.GetAxisRaw("Horizontal");
        rb2d.linearVelocity = new Vector2(move*speed, rb2d.linearVelocity.y);

        if (move != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(move), 1, 1);
        }
        if(Input.GetButton("Jump") && isGrounded)
        {
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, jumpForce); 
            // si oprime la barra espaciadora y esta tocando el tag "Floor" (o tocando el suelo) ejecutara la fuerza de salto en eje x
        }
        
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRound, groundLayer );
    }
}
