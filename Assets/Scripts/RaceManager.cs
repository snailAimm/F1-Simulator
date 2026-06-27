using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//My Classes
using DriversClass;


public class RaceManager : MonoBehaviour
{
    [SerializeField] public Driver[] drivers = new Driver[20];
    [SerializeField] private LeaderBoardManager[] leaderBoards = new LeaderBoardManager[20];
    [SerializeField] private string[] tires = {"Soft", "Medium", "Hard"};

    //End of Local Variables


    private void setStartingGrid()
    {
       
        for(int i = 0; i < drivers.Length; i++)
        {
           
            calculateLapTime(drivers[i]); //Calculate Lap Time
            drivers[i].setTire(tires[Random.Range(0,3)]); //Give the Drivers Random Tires
            drivers[i].setLapTime(drivers[i].getLapTime()); //Set Lap Time
        }

        // Sort the drivers by their lap times in ascending order
        System.Array.Sort(drivers, (driver1, driver2) => driver1.getLapTime().CompareTo(driver2.getLapTime()));

    }

    //Leaderboard Related
    private LeaderBoardManager[] setLeaderBoards()
    {
        //Change to 20 later
        LeaderBoardManager[] leaderBoards = new LeaderBoardManager[10];

        for(int i = 0; i < leaderBoards.Length; i++)
        {
            leaderBoards[i] = transform.GetChild(i).GetComponent<LeaderBoardManager>();
        }
        return leaderBoards;
    }
    private void updateLeaderBoards(Driver[] drivers)
    {
        for(int i = 0; i < 10; i++)
        {
            leaderBoards[i].updateLeaderBoard(drivers[i], i + 1);
            
        }
    }

    //Driver Related [Generation]
    public Driver[] setDrivers()
    {
        Driver[] drivers = new Driver[20];
        drivers[0] = new Driver("Max Verstappen", "Red Bull Racing", 1, 96, 87, 86, 96);
        drivers[1] = new Driver("Sergio Perez", "Red Bull Racing", 11, 89, 85, 88, 93);

        //Ferrari
        drivers[2] = new Driver("Charles Leclerc", "Ferrari", 16, 94, 81, 93, 90);
        drivers[3] = new Driver("Carlos Sainz", "Ferrari", 55, 89, 89, 85, 91);

        //Mclaren
        drivers[4] = new Driver("Lando Norris", "Mclaren", 4, 90, 81, 82, 94);
        drivers[5] = new Driver("Oscar Piastri", "Mclaren", 81, 92, 71, 88, 87);
        
        //Mercedes
        drivers[6] = new Driver("George Russell", "Mercedes", 63, 92, 81, 85, 90);
        drivers[7] = new Driver("Lewis Hamilton", "Mercedes", 44, 91, 98, 93, 87);

        //Aston Martin
        drivers[8] = new Driver("Fernando Alonso", "Aston Martin", 14, 90, 99, 81, 87);
        drivers[9] = new Driver("Lance Stroll", "Aston Martin", 18, 79, 82, 78, 77);

        //Alpine
        drivers[10] = new Driver("Esteban Ocon", "Alpine", 31, 87, 81, 78, 85);
        drivers[11] = new Driver("Pierre Gasly", "Alpine", 10, 88, 82, 79, 86);

        //Williams
        drivers[12] = new Driver("Alexander Albon", "Williams", 23, 82, 81, 80, 86);
        drivers[13] = new Driver("Logan Sargeant", "Williams", 2, 78, 71, 73, 68);

        //Haas  
        drivers[14] = new Driver("Nico Hulkenberg", "Haas", 27, 86, 87, 85, 82);
        drivers[15] = new Driver("Kevin Magnussen", "Haas", 32, 83, 85, 75, 82);

        //Stake
        drivers[16] = new Driver("Valtteri Bottas", "Stake", 77, 92, 74, 97, 84);
        drivers[17] = new Driver("Guanyu Zhou", "Stake", 24, 85, 79, 83, 79);


        //VCarb
        drivers[18] = new Driver("Daniel Ricciardo", "VCarb", 3, 84, 91, 85, 81);
        drivers[19] = new Driver("Yuki Tsunoda", "VCarb", 22, 83, 76, 77, 84);
        return drivers;
    }

    private void calculateLapTime(Driver driver)
    {
        float averageTrackLapTime = 110; //Average Lap Time 
        //Calculate the Lap Time
        //Lap Time = Random Number between 120 and 130 - (Driver Speed * Random Number between -0.5 and 0.5) + (Driver Experience * Random Number between -0.2 and 0.3) + Average Track Lap Time

        float lapTime = (float)Random.Range(averageTrackLapTime, averageTrackLapTime + 4) - ((Random.Range(70, driver.getDriverSpeed()) + Random.Range(70, driver.getDriverExperience())) /31);
        

        driver.setLapTime(lapTime);
    }

    public void calculateGapTime(Driver[] drivers)
    {
        
        for(int i = 1; i < drivers.Length; i++)
        {
            //Gap Time = Driver's Original Gap Time + (Previous Driver's Lap Time - Current Driver's Lap Time)
            drivers[i].setGapTime(drivers[i].getGapTime() + ((drivers[i].getLapTime() - drivers[i-1].getLapTime())));
        }
    }

    //Overtaking
    /*
    Overtaking is a key part of Formula 1. It is the act of one driver passing another driver on the track.

    */
    public Driver[] overtake(Driver[] drivers)
    {
        //Do this again but with the whole array
        for(int i = 1; i < drivers.Length; i++)
        {
            //If the gap time is less than 0.5 seconds, the driver can overtake
            if(drivers[i].getGapTime() > 0f)
            {
                //Swap the drivers
                Driver temp = drivers[i];
                drivers[i] = drivers[i-1];
                drivers[i-1] = temp;
                drivers[i-1].setGapTime(drivers[i].getGapTime());
                drivers[i].setGapTime(Random.Range(-0.5f, -1.5f));
            }
        }

        return drivers;
 
    }

    //PitStops
    /*
    PitStops are essential so cars drive efficiently. Tires get used up. with 3 different thicknesses, thicker 
    tires last longer but slower due to weight, and thinner tires are faster but does not last long. 
    -----------------------------------------------------------------------------------------------------------------
    Juggling between tires are important to efficiently use pitstops, pitstops add onto a driver's laptime, allowing drivers to overtake the pitstopped driver.

    */

    /*Notes
    Simply it ADDS onto the driver's Laptime, so I could get the average length of a laptime. then Randomly generate time?
    */

    public void driverPitstop(Driver[] drivers)
    {
        for(int i = 0; i < drivers.Length; i++)
        {
            if(drivers[i].getTire() == "Hard" && drivers[i].getTireLap() >= Random.Range(41,47))
            {
                drivers[i].setTire(tires[Random.Range(0,2)]);
                drivers[i].setLapTime(drivers[i].getLapTime() + 22);
                Debug.Log(drivers[i].getDriverName() + " Pitted");
            }
            else if(drivers[i].getTire() == "Medium" && drivers[i].getTireLap() >= Random.Range(31,37))
            {
                if(Random.Range(0,2) >= 1)
                {
                    drivers[i].setTire("Soft");
                }
                else
                {
                    drivers[i].setTire("Hard");
                }
                drivers[i].setLapTime(drivers[i].getLapTime() + 22);
                Debug.Log(drivers[i].getDriverName() + " Pitted");
            }
            else if(drivers[i].getTire() == "Soft" && drivers[i].getTireLap() >= Random.Range(21,27))
            {
                drivers[i].setTire(tires[Random.Range(0,2)]);
                drivers[i].setLapTime(drivers[i].getLapTime() + 22);
                Debug.Log(drivers[i].getDriverName() + " Pitted");
            }
        }
    }


    //End of Pitstops

    //Game Loop
    private void Start() 
    {
        //Store all the Drivers
        
        drivers = setDrivers();

        //Set the Starting Grid
        setStartingGrid();
        leaderBoards = setLeaderBoards();
        drivers[0].setGapTime(0);

        for(int i = 1; i < drivers.Length; i++)
        {
            drivers[i].setGapTime(drivers[i-1].getLapTime() - drivers[i].getLapTime());
        }
        
        updateLeaderBoards(drivers);
    }

    public void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            
            for(int i = 0; i < drivers.Length; i++)
            {
                calculateLapTime(drivers[i]);
                drivers[i].addTireUsage();
            }

            driverPitstop(drivers);

            calculateGapTime(drivers);

            drivers = overtake(drivers);

            updateLeaderBoards(drivers);
        }
    }
}
