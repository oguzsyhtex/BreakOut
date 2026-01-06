using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallController : MonoBehaviour
{
    private Rigidbody2D rb;

    [SerializeField]private float speed;

    [SerializeField] private LevelManager levelManager;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    private void Start()
    {
        var random = Random.value > 0.5f ? 1 : -1;
        var force = new Vector2(random, -1);
        rb.AddForce(force.normalized*speed);
    }

    private void OnCollisionEnter2D(Collision2D other )
    {
        if (other.transform.CompareTag("Breakable"))
        {
            other.gameObject.SetActive(false);
            if (levelManager.CheckWin())
            {
                Time.timeScale = 0;
            }
        }
        if (other.transform.CompareTag("GameOver"))
        {
            Destroy(this.gameObject);
            Time.timeScale = 0;
            
        }
    }




}
