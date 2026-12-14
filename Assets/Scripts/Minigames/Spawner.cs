using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Spawner : MonoBehaviour {


    [SerializeField] private Transform spawnedObjectPrefab;
    [SerializeField] private float minSpawnTime = 1.5f;
    [SerializeField] private float spawnTime = 3f;
    [SerializeField] private float spawnTimeVariation = 0.5f;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private float difficultyScalar = 0.01f;


    private float spawnTimer;
    private List<Transform> spawnedObstacles;
    private float difficulty;


    private void Awake() {
        spawnedObstacles = new List<Transform>();
    }

    private void Update() {
        if (spawnTimer <= 0f) {
            Transform spawnedTransform = Instantiate(spawnedObjectPrefab, transform.position, Quaternion.identity);
            spawnedObstacles.Add(spawnedTransform);
            if (spawnedTransform.TryGetComponent(out MovingObstacle obstacle)) {
                obstacle.speed = 5f + difficulty;
                obstacle.scoreText = scoreText;
            }
            float spawnMin = Mathf.Max(spawnTime - difficulty, minSpawnTime);
            float spawnVariation = Mathf.Max(spawnTimeVariation - difficulty, 0f);
            spawnTimer = Random.Range(spawnMin, spawnMin + spawnVariation);
        } else {
            spawnTimer -= Time.deltaTime;
        }

        difficulty += difficultyScalar * Time.deltaTime;
    }

    public void Disable() {
        foreach (Transform t in spawnedObstacles) {
            if (t != null) {
                Destroy(t.gameObject);
            }
        }
        Destroy(gameObject);
    }

}
