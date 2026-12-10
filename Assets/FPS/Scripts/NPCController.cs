using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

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
    public int Score = 0;
    public int Health = 5;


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

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Hazard"))
        {
            //take damage
            Health--;
            //check to see if health is 0 or lower
            UpdateHealth();
            if (Health <= 0)
            {
                //Run your 'you lose' function!
                Die();
            }
        }
    }  

        public void UpdateScore()
    {
        ScoreText.text = "Score: " + Score;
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


