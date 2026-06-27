using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DriversClass{
        [System.Serializable]
    public class Driver
    {
        [SerializeField] private string driverName = "PlaceHolder";
        [SerializeField] private string driverTeam = "Team";
        [SerializeField] private int driverNumber = 0;
        [SerializeField] private string driverInitial = "PH";

        //Tires
        [SerializeField] private string tireCompound = "Soft"; //Tire Compound
        [SerializeField] private int tireLapUsage = 0; //How many laps the tires has drove.

        //Statistics
        [SerializeField] private int driverSpeed = 0; //Pure RaceCraft (Speed)
        [SerializeField] private int driverExperience = 0; //How many GrandPrix they've done (Speed)
        [SerializeField] private int driverAwareness = 0; //Crashing into other cars (Events)
        [SerializeField] private int driverConsistency = 0; //How often they make mistakes (Events)

        //Race Statistics
        [SerializeField] private float lapTime = 0; //LapTime of the current Lap
        [SerializeField] private float gapTime = 0; //Gap Time to the leader

        
        //Constructor
        public Driver(string name, string team, int number, int speed, int experience, int awareness, int consistency)
        {
            driverName = name;
            driverTeam = team;
            driverNumber = number;
        
            driverInitial = name.Split(' ')[1].Substring(0, 3).ToUpper();
            
            
            driverSpeed = speed;
            driverExperience = experience;
            driverAwareness = awareness;
            driverConsistency = consistency;
        }

        //Setter
        public void setLapTime(float time)
        {
            lapTime = time;
        }
        public void setGapTime(float time)
        {
            gapTime = time;
        }
        public void setTire(string tire)
        {
            tireCompound = tire;
            tireLapUsage = 0;
        }

        //Getter
        public string getDriverName()
        {
            return driverName;
        }
        public string getDriverIntial()
        {
            return driverInitial;
        }
        public string getDriverTeam()
        {
            return driverTeam;
        }
        public float getLapTime()
        {
            return lapTime;
        }
        public float getGapTime()
        {
            return gapTime;
        }
        public string getTire()
        {
            return tireCompound;
        }
        public int getTireLap()
        {
            return tireLapUsage;
        }

        //Statistics
        public int getDriverSpeed()
        {
            return driverSpeed;
        }
        public int getDriverAwareness()
        {
            return driverAwareness;
        }
        public int getDriverExperience()
        {
            return driverExperience;
        }
        public int getDriverConsistency()
        {
            return driverConsistency;
        }

        //Tires
        public void addTireUsage()
        {
            tireLapUsage++;
        }


    }
}




