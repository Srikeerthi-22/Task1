using System;
namespace DeviceMonitor
{
    class TemperatureModule
    {
        public static void Main(string[] args)
        {
                string trans_id = "CB1234567";
                decimal amount = 300000;
                bool IsInternational = true;
                decimal customer = 3.2M;
                int RewardPoints = 200000;
                //Console.WriteLine("if the transaction made in india : ");
                Console.WriteLine($"The transaction id :{trans_id}");
                Console.WriteLine($"The Amount:{amount}");
                Console.WriteLine($"IsInternational:{IsInternational}");
                Console.WriteLine($"Customer Rating:{customer}");
                Console.WriteLine($"The Reward points:{RewardPoints}");
                Console.WriteLine("Inside the Temperature Module");
                VibrationModule.run();
        }
    }
    class VibrationModule
    {
        public static void run()
        {
            Console.WriteLine("RUNNING Vibration Module");
        }
    }
}