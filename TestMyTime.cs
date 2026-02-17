namespace MyTime;

public class TestMyTime
{

    public static void Main(string[] args)
    {
        MyTime time = new MyTime(25, 50, 28);
        Console.WriteLine("Initial time: ");
        Console.WriteLine(time.ToString());
        Console.WriteLine();
        Console.WriteLine("Set new Time: ");
        Console.WriteLine("Enter Hours: ");
        time.SetHours(Convert.ToInt32(Console.ReadLine()));
        Console.WriteLine("Enter Minutes: ");
        time.SetMinutes(Convert.ToInt32(Console.ReadLine()));
        Console.WriteLine("Enter Seconds: ");
        time.SetSeconds(Convert.ToInt32(Console.ReadLine()));
        Console.WriteLine("New time: ");
        Console.WriteLine(time.ToString());
        Console.WriteLine("Previous minute: ");
        time.PreviousMinute();
        Console.WriteLine(time.ToString());
        time.NextSecond();
        Console.WriteLine("Next seconds: ");
        Console.WriteLine(time.ToString());
        time.NextMinute();
        Console.WriteLine("Next minute: ");
        Console.WriteLine(time.ToString());
        time.NextHour();
        Console.WriteLine("Next hour: ");
        Console.WriteLine(time.ToString());
        time.PreviousSecond();
        Console.WriteLine("Previous second: ");
        Console.WriteLine(time.ToString());
    }
    
}