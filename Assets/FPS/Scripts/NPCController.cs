using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class NPCController : MonoBehaviour
{
    public GameObject buletPrefab;
    public Transform player;
    public float bulletSpeed;
    [SerializeField] Healthbar healthBar;
    [SerializeField] float health, maxHealth = 2f;
    [SerializeField] private float timer = 5;
    private float bulletTime;
    public Transform spawnPoint;


    void Start()
    {
        health = maxHealth;
        healthBar.UpdateHealthBar(health, maxHealth);
        player = GameObject.Find("Player").transform;
       
    }

    void ShootPlayer()
    {
        bulletTime -= Time.deltaTime;
        if (bulletTime > 0) return;
        bulletTime = timer;
        GameObject bulletObj = Instantiate(buletPrefab, spawnPoint.transform.position,spawnPoint.transform.rotation) as GameObject;

    }

    private void Awake()
    {
        healthBar = GetComponentInChildren<Healthbar>();
    }

    public void Update()
    {
        ShootPlayer();
    }
    private float Distance()
    {
        return Vector3.Distance(player.position, spawnPoint.position);
    }


    void FixedUpdate()
    {
        Vector3 deltaToPlayer = (player.position - spawnPoint.position).normalized;
        Vector3 releaseSpeed = deltaToPlayer * bulletSpeed;
        //Debug.DrawRay(transform.position, releaseSpeed, Color.magenta);

        if (Distance() < 5f)
        {
            ShootPlayer();
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Bullet"))
        {
            maxHealth--;
            UpdateHealth();
            if (maxHealth <= 0)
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
      Destroy(gameObject);
    }
 
}


