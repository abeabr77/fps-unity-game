using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private CameraLook cameraLook;
    public Rigidbody rb;
    private Vector2 moveInput;

    [SerializeField] private float impulseStrength = 40f;
    [SerializeField] private float gravityMultiplier = 2;
    [SerializeField] private float airControl = 3f;
    [SerializeField] private float maxAirSpeed = 16f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(rb);
        // Rigid body somehow set in editor without serialize
    }

    // Update is called once per frame
    void Update()
    {
        moveInput.x = Input.GetAxis("Horizontal");
        //moveInput.y = Input.GetAxis("Vertical");

    }

    void FixedUpdate()
    {
        if (!Physics.Raycast(transform.position, Vector3.down, 2f)) // Check if Player is not on the ground
        {
            //Debug.Log(Physics.Raycast(transform.position, Vector3.down, 2f));

            // If not on ground, allow air strafing
            AirMovement();

            if (rb.linearVelocity.y < 0) // Increase gravity when falling
            {
                rb.AddForce(Physics.gravity * gravityMultiplier, ForceMode.Acceleration);
            }
        }

        //Debug.Log(rb.linearVelocity);
    }

    public void AirMovement() // Air Strafing
    {
        // Get movement input on x axis only.
        Vector3 airDirection = cameraLook.transform.right * moveInput.x; 
        airDirection.y = 0;

        // Find how much speed is already going in the desired direction
        float currentSpeed =
            Vector3.Dot(rb.linearVelocity, airDirection.normalized);

        if (currentSpeed < maxAirSpeed)
        {
            float acceleration = airControl * (maxAirSpeed - currentSpeed);

            rb.AddForce(
                airDirection.normalized * acceleration,
                ForceMode.Acceleration
            );
        }
    }

    public void ShotgunBlast()
    {
        //Debug.Log("Shotgun blast");
        rb.AddForce(-cameraLook.transform.forward * impulseStrength, ForceMode.Impulse);
    }
}
