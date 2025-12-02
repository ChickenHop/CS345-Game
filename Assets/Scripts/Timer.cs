using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    private TextMeshProUGUI timetaken;
    [SerializeField] private int timelimit = 60;
    [SerializeField] private TextMeshProUGUI timer;
    
    void Start()
    {
        StartCoroutine(TimerCountDown());
    }

    // Update is called once per frame
    void OnEnable()
    {
        StartCoroutine(TimerCountDown());
    }
    private IEnumerator  TimerCountDown()
    {
        while (true)
        {
            timelimit--;
            int minutes = Mathf.FloorToInt(timelimit / 60);
            int seconds = Mathf.FloorToInt(timelimit % 60);
            timer.text = string.Format("{0:00}:{1:00}", minutes, seconds);
            yield return new WaitForSeconds(1f);

            if (timelimit <= 0)
            {
                GameManager.instance.Win();
            }
        }
	    
    }
}
