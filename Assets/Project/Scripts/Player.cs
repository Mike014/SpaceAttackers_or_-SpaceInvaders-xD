using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float horizontalLimit = 2.5f;
    public float speed = 1.5f;
    public float firingSpeed = 3f;
    public float firingCooldownDuration = .55f;
    public GameObject explosionPrefab;
    private bool fired;
    private float cooldownTimer;
    private Rigidbody2D _rb;
    public GameObject missilePrefab;

    // Start is called before the first frame update
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {   // Move the player
        _rb.velocity = new Vector2(Input.GetAxis("Horizontal") * speed, 0);

        // Keep the player bounds
        if (transform.position.x > horizontalLimit)
        {
            transform.position = new Vector3(horizontalLimit, transform.position.y, transform.position.z);
            _rb.velocity = Vector2.zero;
        }
        if (transform.position.x < -horizontalLimit)
        {
            transform.position = new Vector3(-horizontalLimit, transform.position.y, transform.position.z);
            _rb.velocity = Vector2.zero;
        }
        // Fire Missiles
        cooldownTimer -= Time.deltaTime;
        if (cooldownTimer <= 0 && Input.GetAxis("Fire1") == 1f)
        {
            if (fired == false)
            {
                fired = true;

                cooldownTimer = firingCooldownDuration;
                // Debug.Log("Fire");
                GameObject missileInstance = Instantiate(missilePrefab);
                missileInstance.transform.SetParent(transform.parent);
                missileInstance.transform.position = transform.position;
                missileInstance.GetComponent<Rigidbody2D>().velocity = new Vector2(0, firingSpeed);
                Destroy(missileInstance, 1.5f);
            }
        }
        else
        {
            fired = false;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "EnemyMissile" || collision.tag == "Enemy")
        {
            GameObject explosionInstance = Instantiate(explosionPrefab);
            explosionInstance.transform.SetParent(this.transform.parent);
            explosionInstance.transform.position = transform.position;
            Destroy(explosionInstance, 1.5f);
            Destroy(this.gameObject);
            Destroy(collision.gameObject);
        }
    }
}
