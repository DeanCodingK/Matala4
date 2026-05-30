using System;
using System.Collections.Generic;
using System.Text;

namespace matala_4
{
    public class Vehicle
    {
        private int id;
        protected string driverName;

        public Vehicle(int id, string driverName)
        {
            this.id = id;
            this.driverName = driverName;
        }
        public virtual string PrintDetails()
        {
            return $"Driver Name: {driverName}";
        }
    }
}