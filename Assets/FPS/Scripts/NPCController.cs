using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class NPCController : MonoBehaviour
{
    public GameObject EnemyBullet;
    public Transform player;
    public Transform Enemy;
    public float bulletSpeed;
    [SerializeField] Healthbar healthBar;
    [SerializeField] float health, maxHealth = 2f;
    [SerializeField] private float timer = 5;
    private float bulletTime;
    public Transform spawnPoint;
    public int pointsWorth = 10;
    public float shootRange = 15f;

    private void Awake()
    {
        healthBar = GetComponentInChildren<Healthbar>();
    }

    void Start()
    {
        health = maxHealth;
        healthBar.UpdateHealthBar(health, maxHealth);
        player = GameObject.Find("Player").transform;
       
    }

    public void Update()
    {
        ShootPlayer();
    }

    void ShootPlayer()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        if (distanceToPlayer > shootRange) return;

        bulletTime -= Time.deltaTime;
        if (bulletTime > 0) return;
        bulletTime = timer;

        if (EnemyBullet == null || spawnPoint == null || player == null) return;

        Vector3 direction = (player.position - spawnPoint.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(direction);

        GameObject bulletObj = Instantiate(EnemyBullet, spawnPoint.position, lookRotation);
        Rigidbody bulletRig = bulletObj.GetComponent<Rigidbody>();
        if (bulletRig != null)
        {
            bulletRig.AddForce(direction * bulletSpeed, ForceMode.Impulse);
        }

        Destroy(bulletObj, 20f);
    }

    void FixedUpdate()
    {
        if (player == null) return;

        Vector3 deltaToPlayer = (player.position - Enemy.position).normalized;
        Vector3 releaseSpeed = deltaToPlayer * bulletSpeed;
        //Debug.DrawRay(transform.position, releaseSpeed, Color.magenta);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Bullet"))
        {
            health--;
            UpdateHealth();
            healthBar.UpdateHealthBar(health, maxHealth);
            if (health <= 0)
            {
                Die();
            }
        }
    }

    public void UpdateHealth()
    {
        healthBar.UpdateHealthBar(health, maxHealth);
    }

    void Die()
    {
        if (Score.instance != null)
        {
            Score.instance.AddScore(pointsWorth);
        }

        Destroy(gameObject);
    }
 
}


