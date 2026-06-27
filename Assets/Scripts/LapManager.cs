using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LapManager : MonoBehaviour
{
    [SerializeField] private int currentLap = 0;
    [SerializeField] private int totalLaps = 63;
    [SerializeField] private Text lapText;
    [SerializeField] private Text totalLapsText;

    private void Start()
    {
        totalLapsText.text = "/" + totalLaps.ToString();
    }
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {  
            currentLap++;
            lapText.text = currentLap.ToString();
        }
    }

}
