using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace FitnessTracker
{
    public abstract class FitnessTracker
    {
        public string DeviceName { get; set; }
        public int BatteryLife { get; set; }

        public int TotalSteps { get; set; }

        protected List<string> _users = new List<string>();
        protected const int MaxUsers = 3;
        public IReadOnlyList<string> Users => _users;

        protected FitnessTracker(string deviceName)
        {
            DeviceName = deviceName;
            BatteryLife = 24;
            TotalSteps = 0;
        }

        public abstract void TrackSteps(int trackedSteps);

        public abstract void AddUser(string addUser);

        protected abstract void AddUserToList(string user);

    }

    public abstract class Activity 
    { 

        public string ActivityName { get; set; } 
        public int Duration { get; set; }
        public int CaloriesBurned { get; protected set; }

        protected Activity(string activityName, int duration)
        {
            ActivityName = activityName;
            Duration = duration;
        }

        public abstract void CalculateCalories();
        
    }



    public class FitTrack : FitnessTracker
    {
        public FitTrack(string deviceName) : base(deviceName)
        {
        }

        public override void TrackSteps(int trackedSteps)
        {
            TotalSteps += trackedSteps;

            if ((trackedSteps >= 1) && (trackedSteps <= 50000))
            {
                Console.WriteLine($"Tracked {trackedSteps} steps. Total steps: {TotalSteps}");
                return;
            }

            Console.WriteLine("Invalid number of steps. Please enter a value between 1 and 50,000.");

        }

        public override void AddUser(string addUser)
        {
            AddUserToList(addUser);
        }

        private string user;
        protected override void AddUserToList(string addUser) 
        {
            if (_users.Count >= MaxUsers)
            {
                Console.WriteLine($"Cannot add more users. The limit of {MaxUsers} users has been reached.");
                return;
            }

            _users.Add(user);
            Console.WriteLine($"User {addUser} has been added.");
        }

        public class Running : Activity
        {
            private const int CaloriesPerMinute = 10;
            public Running(string activityName, int duration) : base(activityName, duration)
            {
            }
            public override void CalculateCalories()
            {
                CaloriesBurned = Duration * CaloriesPerMinute;
                Console.WriteLine($"Running '{ActivityName}' burned {CaloriesBurned} calories in {Duration} minutes.");
            }
        }

        public class Cycling : Activity
        {
            private const int CaloriesPerMinute = 8;
            public Cycling(string activityName, int duration) : base(activityName, duration)
            {
            }
            public override void CalculateCalories()
            {
                CaloriesBurned = Duration * CaloriesPerMinute;
                Console.WriteLine($"Cycling '{ActivityName}' burned {CaloriesBurned} calories in {Duration} minutes.");
            }
        }

    }

    public class FitTrackPro : FitnessTracker
    {
        public FitTrackPro(string deviceName) : base(deviceName)
        {
            BatteryLife = 48;
        }

        public override void TrackSteps(int trackedSteps)
        {
            TotalSteps += trackedSteps;

            if ((trackedSteps >= 1) && (trackedSteps <= 100000))
            {
                Console.WriteLine($"Tracked {trackedSteps} steps. Total steps: {TotalSteps}");
                return;
            }

            Console.WriteLine("Invalid number of steps. Please enter a value between 1 and 100,000.");

        }

        public override void AddUser(string addUser)
        {
            AddUserToList(addUser);
        }

        private string user;
        protected override void AddUserToList(string addUser)
        {

            if (_users.Count >= MaxUsers + 2)
            {
                Console.WriteLine($"Cannot add more users. The limit of {MaxUsers + 2} users has been reached.");
                return;
            }

            _users.Add(user);
            Console.WriteLine($"User {addUser} has been added.");
        }

        public class Running : Activity
        {
            private const int CaloriesPerMinute = 10;
            public Running(string activityName, int duration) : base(activityName, duration)
            {
            }
            public override void CalculateCalories()
            {
                CaloriesBurned = Duration * CaloriesPerMinute;
                Console.WriteLine($"Running '{ActivityName}' burned {CaloriesBurned} calories in {Duration} minutes.");
            }
        }

        public class Cycling : Activity
        {
            private const int CaloriesPerMinute = 8;
            public Cycling(string activityName, int duration) : base(activityName, duration)
            {
            }
            public override void CalculateCalories()
            {
                CaloriesBurned = Duration * CaloriesPerMinute;
                Console.WriteLine($"Cycling '{ActivityName}' burned {CaloriesBurned} calories in {Duration} minutes.");
            }
        }

    }

}
