using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Move : MonoBehaviour
{
    [SerializeField] private float speed = 2;

    [SerializeField] private GameController gameController;
    [SerializeField] private GameObject game_controler;

    [SerializeField] public bool touch;
    [SerializeField] private Transform pointCheck;

    [SerializeField] private CountdownManager countdownManager;
    [SerializeField] private GameObject gameManager;

    private bool canMove = true;
    private void Start()
    {
        game_controler = GameObject.FindWithTag("GameController");
        gameController = game_controler.GetComponent<GameController>();
        pointCheck = GameObject.FindWithTag("PointCheck").transform;

        gameManager = GameObject.FindWithTag("GameManager");
        countdownManager = gameManager.GetComponent<CountdownManager>();
    }
    private void Update()
    {
        CheckCollision();
    }
    private void FixedUpdate()
    {
        if (canMove && countdownManager.isGameActive == true)
        {
            MoveMent();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        gameController.lose = true;
        this.canMove = false;
    }
    private void MoveMent()
    {
        float step = speed * Time.fixedDeltaTime;
        transform.position = Vector3.MoveTowards(transform.position, pointCheck.position, step);
    }
    private void CheckCollision()
    {
        float distance;
        distance = Vector3.Distance(transform.position, pointCheck.position);
        if (distance < 0.1f)
        {
            Debug.Log("qua");
            gameController.score += 1;
            Debug.Log(gameController.score);
            Destroy(gameObject);
            gameController.canSpawn = true;
        }
    }
}
