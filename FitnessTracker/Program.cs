using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static FitnessTracker.FitTrack;

namespace FitnessTracker
{

    internal class Program
    {
        static void Main(string[] args)
        {
            var fitnessTracker = new FitTrackPro("Test");

            fitnessTracker.TrackSteps(170000);

            Running running = new Running("Morning Run", 30);
            running.CalculateCalories();
            Cycling cycling = new Cycling("Morning Cycle", 30);
            cycling.CalculateCalories();



        }
    }
}
