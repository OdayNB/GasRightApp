using System;

namespace GasRightApp
{
    public class FuelRecord
    {
        public string Vin { get; set; }
        public string OwnerName { get; set; }
        public string Profession { get; set; }
        public double WeeklyLimit { get; set; }
        public DateTime LastFillDate { get; set; }
        public double RemainingLiters { get; set; }

        public FuelRecord()
        {
            Vin = "";
            OwnerName = "";
            Profession = "";
            LastFillDate = DateTime.Today;
        }

        public FuelRecord(string vin, string ownerName, string profession, double weeklyLimit, DateTime lastFillDate, double remainingLiters)
        {
            Vin = vin;
            OwnerName = ownerName;
            Profession = profession;
            WeeklyLimit = weeklyLimit;
            LastFillDate = lastFillDate;
            RemainingLiters = remainingLiters;
        }

        public static double GetDefaultLimit(string profession)
        {
            if (profession == "Emergency Responder")
                return 100;
            if (profession == "Teacher")
                return 40;
            if (profession == "Delivery / Driver")
                return 60;
            return 30;
        }

        public override string ToString()
        {
            return Vin + " | " + OwnerName + " | " + Profession + " | Limit: " + WeeklyLimit + "L | Left: " + RemainingLiters + "L | Last: " + LastFillDate.ToShortDateString();
        }
    }
}