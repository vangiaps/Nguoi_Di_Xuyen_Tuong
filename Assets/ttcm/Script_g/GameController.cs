using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class GameController : MonoBehaviour
{
    [SerializeField] private Animator animator;

    [SerializeField] private Transform spawnPos;
    [SerializeField] private GameObject[] wall;

    [SerializeField] private GameUIController uiController;

    private GameObject spawn;

    public bool canSpawn = false;
    public bool lose = false;
    bool start = true;
    private int countWall;
    private int index;
    public int score;

    private void Awake()
    {
        animator.enabled = false;
    }
    private void Start()
    {
        index = 1;
        countWall = wall.Length;
        spawn = Instantiate(wall[0], spawnPos.position, Quaternion.Euler(-90, 0, 0));
    }
    private void Update()
    {
        RandomWall();
        if (lose == true)
        {
            animator.enabled = true;
            LoseGame();
        }
        WinGame();
    }

    private void WinGame()
    {
        if (index == countWall && canSpawn == true)
        {
            Debug.Log("win");
            uiController.ShowEndPanel(true, score);
        }
    }

    private void Spawner(int index)
    {
        spawn = Instantiate(wall[index], spawnPos.position, Quaternion.Euler(-90, 0, 0));
        //Debug.Log(spawn.name);
    }

    private void RandomWall()
    {
        if (canSpawn == true && index < countWall)
        {
            //int index = Random.Range(0, 4);

            score += 1;
            uiController.UpdateCurrentScore(score);

            Spawner(index);
            index += 1;
            canSpawn = false;
        }
    }
    public virtual void LoseGame()
    {
        if (start) // chong_bi_goi_lien_tuc
        {
          Debug.Log("Thua");
            animator.SetTrigger("fall");
            start = false;

            uiController.ShowEndPanel(false, score);
        }
    }

}
