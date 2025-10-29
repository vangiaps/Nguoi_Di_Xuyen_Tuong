using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    //[SerializeField] private GameObject homeGUI;

    [SerializeField] private CountdownManager countdownManager;
    //[SerializeField] private GameObject gameManager;

    void Start()
    {
        Time.timeScale = 1f;
        countdownManager.Go();
    }

    //private void Awake()
    //{
    //    Time.timeScale = 0f;
    //}

    //public void StarGame()
    //{
    //    homeGUI.SetActive(false);
    //    Time.timeScale = 1f;
    //    countdownManager.Go();
    //}
}
