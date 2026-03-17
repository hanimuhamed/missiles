using UnityEngine;
using UnityEngine.Rendering.Universal;
using TMPro;
using UnityEngine.UI;
using Unity.Cinemachine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 5f;
    public float maxVelocity = 7.5f;
    public float forceMultiplier = 500f;
    public float stretchFactor = 0.1f;
    public float minScale = 1f;
    public float maxScale = 2f;
    public int score = 0;
    private Vector2 inputVector;
    private Light2D playerLight;
    public Light2D wingLight;
    public float glowRadius = 0.5f; // Radius for the light effect based on velocity
    public GameObject blast;
    public TextMeshProUGUI scoreText;
    //public Cinemachine virtualCamera;
    public bl_Joystick Joystick;
    public Light2D globalLight; // Reference to the Light2D component for the player
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerLight = GetComponent<Light2D>();
        scoreText.text = score.ToString();
    }

    void Update()
    {
        HandleInput();
    }

    void FixedUpdate()
    {
        ApplyMovementForce();
    }

    void HandleInput()
    {
        // Get input from left joystick (or WASD/Arrow keys)
        inputVector = Vector2.zero;

        // Check for gamepad input first
        /*var gamepad = Gamepad.current;
        if (gamepad != null)
        {
            inputVector = gamepad.leftStick.ReadValue();
        }*/

        // Fallback to keyboard input if no gamepad input
        if (inputVector.magnitude < 0.1f)
        {
            inputVector.x = Joystick.Horizontal; 
            inputVector.y = Joystick.Vertical;
        }
    }

    void ApplyMovementForce()
    {
        if (inputVector.magnitude > 0.1f)
        {
            // Apply force based on input
            Vector2 force = inputVector * forceMultiplier * Time.fixedDeltaTime;
            rb.AddForce(force);

            // Cap the velocity to maximum speed
            if (rb.linearVelocity.magnitude >= maxVelocity)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxVelocity;
            }
        }

        // Rotate sprite towards actual movement direction
        if (rb.linearVelocity.magnitude > 0.1f)
        {
            float angle = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.AngleAxis(angle, Vector3.forward), Time.fixedDeltaTime * 10f);
        }

        // Apply stretching based on velocity
        //ApplyStretch();

        playerLight.pointLightOuterRadius = Mathf.Max(rb.linearVelocity.magnitude * glowRadius, transform.localScale.x / 2); // Adjust light intensity based on input magnitude

        // Modify wing light based on velocity
        ModifyWingLight();
    }

    void ApplyStretch()
    {
        // Calculate stretch based on current velocity
        //float currentSpeed = rb.linearVelocity.magnitude;
        //float stretchAmount = 1f + (currentSpeed * stretchFactor);
        float inputIntensity = inputVector.magnitude;
        float stretchAmount = 1f + (inputIntensity * stretchFactor);

        // Clamp the stretch between min and max scale
        stretchAmount = Mathf.Clamp(stretchAmount, minScale, maxScale);

        // Apply stretch to x-axis and compress y-axis (inverse relationship)
        float yScale = 1f / stretchAmount; // Inverse scaling for y-axis
        Vector3 newScale = new Vector3(stretchAmount, yScale, 1f);
        transform.localScale = Vector3.Lerp(transform.localScale, newScale, Time.fixedDeltaTime * 8f);
    }

    void ModifyWingLight()
    {
        if (wingLight != null)
        {
            // Calculate values based on velocity magnitude
            float velocityRatio = rb.linearVelocity.magnitude / maxVelocity;

            // Increase outer spot angle (minimum = 200)
            float targetSpotAngle = 200f + (velocityRatio * 100f); // 200 to 300 range
            wingLight.pointLightOuterAngle = Mathf.Lerp(wingLight.pointLightOuterAngle, targetSpotAngle, Time.fixedDeltaTime * 5f);

            // Increase outer radius (min = 0.5, max = 1)
            float targetRadius = 0.3f + (velocityRatio * 0.3f); // 0.5 to 1.0 range
            wingLight.pointLightOuterRadius = Mathf.Lerp(wingLight.pointLightOuterRadius, targetRadius, Time.fixedDeltaTime * 5f);
        }
    }

    public void IncreaseScore(int amount)
    {
        score += amount;
        //Debug.Log("Score: " + score);
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
        if (score == 1)
        {
            globalLight.intensity = 1f;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Instantiate(blast, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
    
}
