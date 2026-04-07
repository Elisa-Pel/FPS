using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    CharacterController cc;

    public float speed = 12f;
    public float gravity = -9.8f;
    public float jumpHeight = 1.0f;

    Vector3 velocity;
    bool groundedPlayer;


    Vector3 knockbackVelocity;
    public float knockbackDecay = 10f;

    void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        Move();
    }

    private void Move()
    {
        groundedPlayer = cc.isGrounded;

        if (groundedPlayer && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        if (Input.GetButtonDown("Jump") && groundedPlayer)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -3.0f * gravity);
        }


        velocity.y += gravity * Time.deltaTime;

        knockbackVelocity = Vector3.Lerp(knockbackVelocity, Vector3.zero, knockbackDecay * Time.deltaTime);

        Vector3 horizontalMove = move * speed + new Vector3(knockbackVelocity.x, 0, knockbackVelocity.z);

        Vector3 verticalMove = new Vector3(0, velocity.y, 0);

        cc.Move((horizontalMove + verticalMove) * Time.deltaTime);
    }


    public void ApplyKnockback(Vector3 direction, float force)
    {
       
        knockbackVelocity = direction.normalized * force;
        direction.y = 0f;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Vector3 direction = transform.position - other.transform.position;

            ApplyKnockback(direction, 50f);
        }
    }
}
