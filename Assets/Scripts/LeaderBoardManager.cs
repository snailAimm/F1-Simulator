using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

using DriversClass;


public class LeaderBoardManager : MonoBehaviour
{
    [SerializeField] private Text positionText;
    [SerializeField] private Text driverInitialText;
    [SerializeField] private Image driverTeamImage;
    [SerializeField] private Text driverInterval;
    [SerializeField] private Text driverTire;
    
    [SerializeField] private Sprite[] teamImages = new Sprite[10];
    //0 = Redbull
    //1 = Mercedes
    //2 = Ferrari
    //3 = Mclaren
    //4 = Alpine
    //5 = Aston Martin
    //6 = Vcarb
    //7 = Williams
    //8 = Haas
    //9 = Stake
    

    // Start is called before the first frame update
    void Start()
    {

        positionText = transform.GetChild(0).GetComponent<Text>();
        driverTeamImage = transform.GetChild(1).GetComponent<Image>();
        driverInitialText = transform.GetChild(2).GetComponent<Text>();
        driverInterval = transform.GetChild(3).GetComponent<Text>();
        driverTire = transform.GetChild(4).GetComponent<Text>();

    }

    public void updateLeaderBoard(Driver drivers, int position)
    {
        //Update Positions
        positionText.text = position.ToString();

        //Update Driver Initial
        driverInitialText.text = drivers.getDriverIntial();

        //Update Team Image
        driverTeamImage.sprite = setTeamImages(drivers);

        //Update GapTimes
        if(position == 1)
        {
            driverInterval.text = "Leader";
        }
        else
        {
            driverInterval.text = drivers.getGapTime().ToString("F3");

        }
        
        if(drivers.getTire() == "Soft")
        {
            driverTire.text = "S";
            driverTire.color = Color.red;
        }
        else if(drivers.getTire() == "Medium")
        {
            driverTire.text = "M";
            driverTire.color = Color.yellow;
        }
        else if(drivers.getTire() == "Hard")
        {
            driverTire.text = "H";
            driverTire.color = Color.white;
        }
        
        
    }

 

    public Sprite setTeamImages(Driver drivers)
    {
        Sprite teamImage = null;
        switch(drivers.getDriverTeam())
        {
            case "Red Bull Racing":
                teamImage = teamImages[0];
                break;
            case "Mercedes":
                teamImage = teamImages[1];
                break;
            case "Ferrari":
                teamImage = teamImages[2];
                break;
            case "Mclaren":
                teamImage = teamImages[3];
                break;
            case "Alpine":
                teamImage = teamImages[4];
                break;
            case "Aston Martin":
                teamImage = teamImages[5];
                break;
            case "VCarb":
                teamImage = teamImages[6];
                break;
            case "Williams":
                teamImage = teamImages[7];
                break;
            case "Haas":
                teamImage = teamImages[8];
                break;
            case "Stake":
                teamImage = teamImages[9];
                break;
        }
        return teamImage;
    }
    
}
