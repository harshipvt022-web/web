using System;
using System.Collections.Generic;

namespace TurboDrift.Data
{
    [Serializable]
    public class PlayerData
    {
        public int Coins;
        public List<string> UnlockedCars;
        public Dictionary<string, float> BestLapTimes; // TrackID -> Time

        public PlayerData()
        {
            Coins = 0;
            UnlockedCars = new List<string>() { "Car_Starter" };
            BestLapTimes = new Dictionary<string, float>();
        }
    }
}
