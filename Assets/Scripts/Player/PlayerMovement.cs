using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public InputActionAsset inputActions;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction dashAction;

    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float dashForce = 10f;
    public float cooldown = 5f;
    public float rotationSpeed;
    private float cooldownTimer = 0f;
    public float rotationSpeed = 100f;
    bool isGrounded = true;

    private void OnEnable()
    {
        inputActions.FindActionMap("Player").Enable();
    }

    private void Awake()
    {
        moveAction = inputActions.FindAction("Move");
        jumpAction = inputActions.FindAction("Jump");
        dashAction = inputActions.FindAction("dash");

        cooldownTimer = cooldown;
    }

    void Update()
    {
        float horizontal = moveAction.ReadValue<Vector2>().x;
        float vertical = moveAction.ReadValue<Vector2>().y;
        float mouseX = Mouse.current.delta.x.ReadValue();
        float mouseY = Mouse.current.delta.y.ReadValue();

        transform.Rotate(Vector3.up, mouseX * Time.deltaTime * rotationSpeed);


        Vector3 movement = new Vector3(horizontal, 0f, vertical);

        transform.Translate(movement * moveSpeed * Time.deltaTime, Space.World);

        if (jumpAction.triggered && isGrounded)
        {
            GetComponent<Rigidbody>().AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }

        if (dashAction.triggered && cooldownTimer <= 0)
        {
            Vector3 dashDirection = new Vector3(horizontal, 0f, vertical).normalized;
            GetComponent<Rigidbody>().AddForce(dashDirection * dashForce, ForceMode.Impulse);
            Debug.Log("dashing");
            cooldownTimer = cooldown;
        }
    }

    void FixedUpdate()
    {
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.fixedDeltaTime;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "floor")
        {
            isGrounded = true;
        }
    }

    private void handleRotation()
    {
        
    }
}
