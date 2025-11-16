using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW2
{
    public class Activity
    {
        string Day { get; }
        int Steps { get; }

        public Activity(string day, int steps)
        {
            Day = day;
            Steps = steps;
        }

        public bool isActiveDay()
        {
            return Steps >= 7000;
        }

        public string PrintInfo()
        {
            return $"Day: {Day}, Steps: {Steps}, Active: {isActiveDay()}";
        }
    }
}
