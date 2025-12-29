public class SingleRandomizer
{
    private static SingleRandomizer _instance;
    private static readonly object _sync = new object();
    private readonly Random _random;

    private SingleRandomizer()
    {
        _random = new Random();
    }

    public static SingleRandomizer Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_sync) _instance = new SingleRandomizer();
            }
            return _instance;
        }
    }

    public int Next(int minValue, int maxValue)
    {
        lock (_sync) return _random.Next(minValue, maxValue);

    }
}

public class Program
{
    public static void Main()
    {

        Thread thread1 = new Thread(() => PrintRandomNumbers("Th1"));
        Thread thread2 = new Thread(() => PrintRandomNumbers("Th2"));

        thread1.Start();
        thread2.Start();

        thread1.Join();
        thread2.Join();
    }
    private static void PrintRandomNumbers(string threadname)
    {
        for (int i = 0; i < 5; i++)
        {
            int randomValue = SingleRandomizer.Instance.Next(1, 100);
            Console.WriteLine($"{threadname}:{randomValue}");

        }
    }
}
