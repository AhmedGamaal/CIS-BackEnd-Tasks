using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("IceCity Heating System");
        Console.Write("Enter Owner Name: ");
        string owner = Console.ReadLine();
        double[] heaters = new double[30];
        int[] hours = new int[30];

        // heater values
        for (int i = 0; i < 30; i++)
        {
            Console.Write("Heater value for day " + (i + 1) + ": ");
            double value = Convert.ToDouble(Console.ReadLine());
            while (value <= 0)
            {
                Console.WriteLine("Heater value must be positive.");
                Console.Write("Enter again: ");
                value = Convert.ToDouble(Console.ReadLine());
            }
            heaters[i] = value;
        }
        // working hours
        for (int i = 0; i < 30; i++)
        {
            Console.Write("Working hours for day " + (i + 1) + ": ");
            int h = Convert.ToInt32(Console.ReadLine());
            while (h < 0 || h > 24)
            {
                Console.WriteLine("Hours must be between 0 and 24.");
                Console.Write("Enter again: ");
                h = Convert.ToInt32(Console.ReadLine());
            }
            hours[i] = h;
        }

        int totalTime = GetWorkingTime(hours);
        double medianValue = GetMedian(heaters);
        double finalCost = GetAverageCost(medianValue, totalTime);
        Console.WriteLine("Owner: " + owner);
        Console.WriteLine("Monthly Average Cost: " + finalCost);
    }

    static int GetWorkingTime(int[] arr)
    {
        int sum = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            sum += arr[i];}
        return sum;
    }
    static double GetMedian(double[] arr)
    {
        // bubble sort
        for (int i = 0; i < arr.Length - 1; i++)
        {
            for (int j = 0; j < arr.Length - i - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    double temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }

        int mid = arr.Length / 2;
        return arr[mid];
    }
    static double GetAverageCost(double median, int workingTime)
    {
        double ratio = (double)workingTime / (24 * 30);
        double result = median * ratio;
        return result;
    }
}
