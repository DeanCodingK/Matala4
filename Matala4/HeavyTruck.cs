using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace matala_4
{
    public class HeavyTruck : Truck
    {
        private string hazardousMatrial;

        public HeavyTruck(int id, string driverName, double maxWeight, string hazardousMatrial) : base(id, driverName, maxWeight)
        {
            this.hazardousMatrial = hazardousMatrial;
        }

        public override string PrintDetails()
        {
            return $" Driver's Name: {driverName}, Max Weight: {maxWeight} kg , Type Of Matirial: {hazardousMatrial} ";
        }


        public void UpdateWeight(double weight)
        {
            this.maxWeight = weight;
        }

        public void UpdateWeight()
        {
            this.maxWeight = this.maxWeight * 1.10;
        }
    }
}