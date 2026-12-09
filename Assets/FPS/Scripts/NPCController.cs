using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class NPCController : MonoBehaviour
{
    public static event Action<NPCController> OnEnemyKilled;
    public GameObject buletPrefab;
    public Transform firePoint;
    public Transform player;
    public float bulletSpeed;
    [SerializeField] Healthbar healthBar;
    [SerializeField] float health, maxHealth = 2f;
    [SerializeField] private float timer = 5;
    private float bulletTime;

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
        GameObject bulletObj = Instantiate(buletPrefab) as GameObject;
    }

    private void Awake()
    {
        healthBar = GetComponentInChildren<Healthbar>();
    }

    public void Update()
    {
        ShootPlayer();
    }

    public void FixedUpdate()
    {
        Vector3 deltaToPlayer = (player.position - firePoint.position).normalized;
        Vector3 releaseSpeed = deltaToPlayer * bulletSpeed;
        //Debug.DrawRay(transform.position, releaseSpeed, Color.magenta);
    }

    public void TakeDamage(float damageAmount)
    {
        health -= damageAmount;
        healthBar.UpdateHealthBar(health, maxHealth);
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }
   
}


