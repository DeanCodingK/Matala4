using System;
using System.Collections.Generic;
using System.Text;

namespace matala_4
{
    public class Truck : Vehicle
    {
        protected double maxWeight;

        public Truck(int id, string driverName, double maxWeight) : base(id, driverName)
        {
            this.maxWeight = maxWeight;
        }

        public override string PrintDetails()
        {
            return $"Driver's Name: {driverName}, Max Weight: {maxWeight} kg";
        }
    }
}
