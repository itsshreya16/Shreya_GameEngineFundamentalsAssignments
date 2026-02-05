using UnityEngine;
using System.Collections;

public class CountdownChallenge : MonoBehaviour
{
        

    private float timer = 0f;
    private float waitTime = 1f;
    private int currentTime;

    public int startSeconds = 10;
    public GameObject targetCube;

    void Start()
    {
        currentTime = startSeconds;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= waitTime)
        {
            Debug.Log("Time left: " + currentTime);

            
            if (targetCube != null)
            {
                targetCube.SetActive(!targetCube.activeSelf);
            }

            timer -= waitTime;
            currentTime--;

            if (currentTime < 0)
            {
                Debug.Log("TIMES UP");
                enabled = false; 
            }
        }
    }
}

