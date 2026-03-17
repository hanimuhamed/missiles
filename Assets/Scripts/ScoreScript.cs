using UnityEngine;
using System.Collections;
using UnityEngine.Rendering.Universal;
public class ScoreScript : MonoBehaviour
{
    private Light2D scoreLight;
    public float glowUpRate = 1f; // Rate at which the light intensity increases
    public float maxIntensity = 5f; // Maximum intensity of the light
    //private float intensity = 0f; // Current intensity of the light
    public float freezeDuration = 0.05f;
    
    // Array of bright colors to choose from
    private Color[] brightColors = new Color[]
    {
        new Color(1f, 0.7f, 0.7f), // Bright red
        new Color(0.7f, 1f, 0.7f), // Bright green
        new Color(0.7f, 0.7f, 1f), // Bright blue
        new Color(1f, 1f, 0.7f), // Bright yellow
        new Color(1f, 0.7f, 1f), // Bright magenta
        new Color(0.7f, 1f, 1f), // Bright cyan
        new Color(1f, 0.8f, 0.6f), // Bright orange
        new Color(0.8f, 1f, 0.6f), // Bright lime green
        new Color(1f, 0.6f, 0.8f), // Bright hot pink
        new Color(0.6f, 1f, 0.8f)  // Bright aqua
    };

    public GameObject player;
    private Animator animator;
    public Animator joystickAnimator; // Animator for joystick
    private Animator textAnimator; // Animator for score text\
    private bool isCollected;
    void Start()
    {
        isCollected = false; // Initialize collected state
        scoreLight = GetComponent<Light2D>();
        if (scoreLight != null)
        {
            scoreLight.intensity = 0f; // Start with no light
            scoreLight.color = brightColors[Random.Range(0, brightColors.Length)];
        }
        player = GameObject.FindGameObjectWithTag("Player");
        joystickAnimator = GameObject.Find("Joystick").GetComponent<Animator>();
        GetComponent<Rigidbody2D>().angularVelocity = 90f;
        animator = GetComponent<Animator>();
        textAnimator = GameObject.Find("Score Text").GetComponent<Animator>();
        textAnimator.SetBool("IsCollected", false);
         // Assuming the score text has an Animator component
    }

    /*void Update()
    {
        if (scoreLight != null)
        {
            //intensity = Mathf.Min(Vector3.Distance(player.transform.position, transform.position) / 10f, maxIntensity);
            // Gradually increase light intensity
            scoreLight.intensity = Mathf.Min(scoreLight.intensity + Time.deltaTime * glowUpRate, maxIntensity);
        }
    }*/
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isCollected)
        {
            Player playerScript = other.GetComponent<Player>();
            if (playerScript != null)
            {
                playerScript.IncreaseScore(1);
            }

            // Flash the light effect with random bright color
            //scoreLight.color = Color.white;
            //scoreLight.intensity = 100f;
            //scoreLight.pointLightOuterRadius = 100f;

            // Trigger hit pause before destroying
            //StartCoroutine(DoHitPause());
            animator.SetBool("IsCollected", true);
            joystickAnimator.SetBool("IsCollected", true); // Trigger joystick animation
            textAnimator.SetBool("IsCollected", true);
            isCollected = true; // Set the collected state to true
            Destroy(gameObject, 2f);
            
        }
    }

    IEnumerator DoHitPause()
    {
        Time.timeScale = 0f;
        float pauseEndTime = Time.realtimeSinceStartup + freezeDuration;

        while (Time.realtimeSinceStartup < pauseEndTime)
        {
            yield return null;
        }

        Time.timeScale = 1f;
    }
}
