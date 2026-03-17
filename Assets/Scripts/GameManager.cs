using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem.EnhancedTouch;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject cloud;
    public GameObject gameOverPanel;
    public GameObject player;
    private Player playerScript;
    public GameObject missile;
    public GameObject scorePrefab;

    private GameObject scoreInstance;
    [Range(0f, 1f)] public float density;
    private float missileTime = 0f;
    public float missileTimer = 3f;
    private static bool _hasReloaded = false;
    void Awake()
    {
        EnhancedTouchSupport.Enable(); // Enable new input system's touch
    }
    void Start()
    {
        if (!_hasReloaded)
        {
            _hasReloaded = true;
            StartCoroutine(LoadSceneAgain());
        }
        /*int targetWidth = 720;
        int targetHeight = 1560;

        Screen.SetResolution(targetWidth, targetHeight, true);
        */
        Application.targetFrameRate = 120;
        QualitySettings.vSyncCount = 0;
        gameOverPanel.SetActive(false);
        playerScript = player.GetComponent<Player>();
        for (int i = -100; i < 100; i++)
        {
            for (int j = -100; j < 100; j++)
            {
                if (Random.value < density)
                {
                    GameObject cloudInstance = Instantiate(cloud, new Vector3(i, j, 1), Quaternion.identity);
                    float scale = (float)Random.Range(1, 10) / 2f;
                    cloudInstance.transform.localScale = new Vector3(scale, scale, 9);
                    cloudInstance.GetComponent<ParallaxLayer>().parallaxFactor = 0.5f - scale / 10f;
                }
            }
        }
        Vector3 spawnPosition = new Vector3(player.transform.position.x, player.transform.position.y + 10, -1);
        scoreInstance = Instantiate(scorePrefab, spawnPosition, Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null)
        {
            /*if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.JoystickButton9) ||
            Input.GetKeyDown(KeyCode.JoystickButton0) || Input.GetKeyDown(KeyCode.JoystickButton1) ||
            Input.GetKeyDown(KeyCode.JoystickButton2) || Input.GetKeyDown(KeyCode.JoystickButton3))
            {
                Debug.Log("Restarting game");
                Restart();
                return;
            }*/
            //Debug.Log("Player dead");
            gameOverPanel.SetActive(true);
            return;
        }
        if (scoreInstance == null)
        {
            float x = player.transform.position.x;
            float y = player.transform.position.y;
            float offsetX = 11;
            float offsetY = 11;
            List<Vector3> positions = new List<Vector3> {
                new Vector3(x - offsetX, y + offsetY, -1),
                new Vector3(x + offsetX, y + offsetY, -1),
                new Vector3(x - offsetX, y - offsetY, -1),
                new Vector3(x + offsetX, y - offsetY, -1),
            };
            Vector3 spawnPosition = positions[Random.Range(0, positions.Count)];
            if (spawnPosition.x > 100) spawnPosition.x = x - offsetX;
            if (spawnPosition.x < -100) spawnPosition.x = x + offsetX;
            if (spawnPosition.y > 100) spawnPosition.y = y - offsetY;
            if (spawnPosition.y < -100) spawnPosition.y = y + offsetY;
            scoreInstance = Instantiate(scorePrefab, spawnPosition, Quaternion.identity);
            Debug.Log("Score prefab spawned at: " + spawnPosition);
        }
        if (playerScript.score == 0) return;
        missileTime += Time.deltaTime;
        if (missileTime > missileTimer)
        {
            float x = player.transform.position.x;
            float y = player.transform.position.y;
            float offsetX = 11;
            float offsetY = 22;
            List<Vector3> positions = new List<Vector3> {
                new Vector3(x - offsetX, y + offsetY, -1),
                new Vector3(x + offsetX, y + offsetY, -1),
                new Vector3(x - offsetX, y - offsetY, -1),
                new Vector3(x + offsetX, y - offsetY, -1),
            };
            Vector3 spawnPosition = positions[Random.Range(0, positions.Count)];
            if (spawnPosition.x > 100) spawnPosition.x = x - offsetX;
            if (spawnPosition.x < -100) spawnPosition.x = x + offsetX;
            if (spawnPosition.y > 100) spawnPosition.y = y - offsetY;
            if (spawnPosition.y < -100) spawnPosition.y = y + offsetY;
            Instantiate(missile, spawnPosition, Quaternion.identity);
            missileTime = 0f;
        }
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    IEnumerator LoadSceneAgain()
    {
        yield return null;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
