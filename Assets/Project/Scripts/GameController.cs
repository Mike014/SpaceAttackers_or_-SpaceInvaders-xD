using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public Player player;

    [Header("Shooting")]
    public float _shootingInterval = 3f;
    private float _shootingTimer;
    public float shootingSpeed = 2f;
    public GameObject enemyMissilePrefab;
    public GameObject explosionPrefab;

    [Header("Movement")]
    public float maximumMovingInterval = .4f;
    public float minimumMovingInterval = .05f;
    private float _movingInterval;
    public float movingDistance = .1f;
    public float horizontalLimit = 2.5f;
    private float _movingTimer;
    private float movingDirection = 1f;
    public GameObject enemyContainer;

    private int _enemyCount;

    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        _movingInterval = maximumMovingInterval;
        _shootingTimer = _shootingInterval;
        _enemyCount = GetComponentsInChildren<Enemy>().Length;
    }

    void Update()
    {
        HandleShooting();
        HandleMovement();

        int currentEnemyCount = GetComponentsInChildren<Enemy>().Length;
        if (currentEnemyCount == 0 || player == null)
            SceneManager.LoadScene("Game");
    }

    private void HandleShooting()
    {
        _shootingTimer -= Time.deltaTime;
        if (_shootingTimer > 0f) return;

        _shootingTimer = _shootingInterval;

        // Guard: nessun nemico → non sparare
        Enemy[] enemies = GetComponentsInChildren<Enemy>();
        if (enemies.Length == 0) return;

        Enemy randomEnemy = enemies[Random.Range(0, enemies.Length)];

        GameObject missileInstance = Instantiate(enemyMissilePrefab);
        missileInstance.transform.SetParent(this.transform.parent);
        missileInstance.transform.position = randomEnemy.transform.position;
        missileInstance.GetComponent<Rigidbody2D>().velocity = new Vector2(0, -shootingSpeed);
        Destroy(missileInstance, 5f);
    }

    private void HandleMovement()
    {
        _movingTimer -= Time.deltaTime;
        if (_movingTimer > 0f) return;

        Enemy[] enemies = GetComponentsInChildren<Enemy>();
        if (enemies.Length == 0) return;

        float difficulty = 1f - (float)enemies.Length / _enemyCount;
        _movingInterval = maximumMovingInterval - (maximumMovingInterval - minimumMovingInterval) * difficulty;
        _movingTimer = _movingInterval;

        enemyContainer.transform.position = new Vector2(
            enemyContainer.transform.position.x + (movingDistance * movingDirection),
            enemyContainer.transform.position.y
        );

        if (movingDirection > 0)
        {
            float rightmostPosition = 0f;
            foreach (Enemy enemy in enemies)
            {
                if (enemy.transform.position.x > rightmostPosition)
                    rightmostPosition = enemy.transform.position.x;
            }

            if (rightmostPosition > horizontalLimit)
            {
                movingDirection *= -1;
                enemyContainer.transform.position = new Vector2(
                    enemyContainer.transform.position.x,
                    enemyContainer.transform.position.y - movingDistance
                );
            }
        }
        else
        {
            float leftmostPosition = 0f;
            foreach (Enemy enemy in enemies)
            {
                if (enemy.transform.position.x < leftmostPosition)
                    leftmostPosition = enemy.transform.position.x;
            }

            if (leftmostPosition < -horizontalLimit)
            {
                movingDirection *= -1;
                enemyContainer.transform.position = new Vector2(
                    enemyContainer.transform.position.x,
                    enemyContainer.transform.position.y - movingDistance
                );
            }
        }
    }
}