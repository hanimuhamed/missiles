using UnityEngine;

public class Missile : MonoBehaviour
{
    private Rigidbody2D rb;
    public Transform target; // Target to follow, can be set in the inspector or dynamically
    public float thrustForce = 500f;
    public float turnForce = 300f;
    public float maxSpeed = 15f;
    public GameObject blast;
    private GameObject trail;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Initial forward thrust
        //rb.AddForce(transform.up * thrustForce * 0.1f);
        target = GameObject.FindGameObjectWithTag("Player").transform; // Find player by tag
    }

    void FixedUpdate()
    {
        if (target != null)
        {
            FollowTarget();
        }
        else
        {
            // Move forward if no target
            rb.AddForce(transform.up * thrustForce * Time.fixedDeltaTime);
        }

        // Cap maximum speed
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }

        // Rotate to face target if available, otherwise face movement direction
        if (target != null)
        {
            Vector2 directionToTarget = (target.position - transform.position).normalized;
            float angle = Mathf.Atan2(directionToTarget.x, directionToTarget.y) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.AngleAxis(-angle, Vector3.forward), Time.fixedDeltaTime * 8f);
        }
        else if (rb.linearVelocity.magnitude > 0.1f)
        {
            float angle = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.AngleAxis(angle, Vector3.forward), Time.fixedDeltaTime * 8f);
        }
    }

    void FollowTarget()
    {
        // Calculate direction to target
        Vector2 directionToTarget = (target.position - transform.position).normalized;

        // Apply thrust towards target
        rb.AddForce(directionToTarget * thrustForce * Time.fixedDeltaTime);

        // Calculate turn force for more realistic missile behavior
        Vector2 currentDirection = transform.up;
        Vector2 turnDirection = Vector2.Perpendicular(currentDirection);
        float dot = Vector2.Dot(directionToTarget, turnDirection);

        // Apply turning force
        rb.AddForce(turnDirection * dot * turnForce * Time.fixedDeltaTime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        TrailRenderer trail = GetComponentInChildren<TrailRenderer>();
        // Handle collision logic here, e.g., destroy missile or apply damage
        Instantiate(blast, transform.position, Quaternion.identity);
        if (trail != null)
        {
            trail.transform.parent = null; // Detach trail from missile before destroying
            trail.emitting = false; // Stop trail emission if applicable

            Destroy(trail, trail.time);
        }
        Destroy(gameObject);
    }
}
