using UnityEngine;

public class ObstacleSpawner : MonoBehaviour {
    public GameObject[] fencePrefabs;

    public float spawnRate = 1.5f; // gap between obstacles
    public float minSpawnRate = 0.5f;
    public float spawnAccel = 0.01f; //how fast spawn rate decreases

    private float timer;
    public float moveSpeed = 5f; // starting speed
    public float speedAccel = 0.05f; // how fast speed increases
    public float maxMoveSpeed = 14f; // speed cap

    public float groundY = -3.0f;

    void Update() {
        timer += Time.deltaTime; // spawn timer

        if (timer >= spawnRate) {
            SpawnObstacle();
            timer = 0f;
        }

        moveSpeed = Mathf.Min(maxMoveSpeed, moveSpeed + speedAccel * Time.deltaTime);
        spawnRate = Mathf.Max(minSpawnRate, spawnRate - spawnAccel * Time.deltaTime); // gradually increase of difficulty
    }

    void SpawnObstacle() {
        int i = Random.Range(0, fencePrefabs.Length);
        Vector3 spawnPos = new Vector3(10f, groundY, 0f); // Spawn fences on the ground
        GameObject obs = Instantiate(fencePrefabs[i], spawnPos, Quaternion.identity);

        Rigidbody2D rb = obs.GetComponent<Rigidbody2D>();
        if (rb != null) {
            rb.velocity = Vector2.left * moveSpeed;
        } else {
            Debug.LogWarning("Missing Rigidbody2D on " + obs.name);
        }
    }
}
