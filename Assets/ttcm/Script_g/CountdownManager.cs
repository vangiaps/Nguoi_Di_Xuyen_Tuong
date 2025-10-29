using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CountdownManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI countdownText;

    private float countDownTime = 3f;
    public bool isGameActive = false;

    public void Go()
    {
        StartCoroutine(CountDownToStart());

    }

    public IEnumerator CountDownToStart()
    {
        while (countDownTime > 0)
        {
            countdownText.text = Mathf.Ceil(countDownTime).ToString();
            yield return new WaitForSeconds(1f);
            countDownTime--;
        }

        countdownText.text = "Go!";
        isGameActive = true;
        yield return new WaitForSeconds(0.5f);
        countdownText.gameObject.SetActive(false);
    }
}
