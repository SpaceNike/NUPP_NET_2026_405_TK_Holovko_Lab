namespace ParcelPoint.Demo;

/// <summary>
/// Приклади використання примітивів синхронізації на задачах пункту видачі.
/// </summary>
public static class SyncPrimitivesDemo
{
    private static readonly object CounterLock = new();

    public static void RunAll()
    {
        LockDemo();
        SemaphoreDemo();
        AutoResetEventDemo();
        ManualResetEventSlimDemo();
        InterlockedDemo();
    }

    // lock (Monitor): 8 потоків видають посилки зі спільного лічильника
    private static void LockDemo()
    {
        int parcelsOnShelf = 1000, issuedUnsafe = 0, issuedSafe = 0;
        var threads = Enumerable.Range(0, 8).Select(_ => new Thread(() =>
        {
            for (int i = 0; i < 125; i++)
            {
                issuedUnsafe++; // без синхронізації можлива втрата оновлень
                lock (CounterLock)
                {
                    parcelsOnShelf--;
                    issuedSafe++;
                }
            }
        })).ToList();
        threads.ForEach(t => t.Start());
        threads.ForEach(t => t.Join());
        Console.WriteLine($"lock: видано {issuedSafe} посилок, на полиці лишилось {parcelsOnShelf} (без lock лічильник показав {issuedUnsafe})");
    }

    // Semaphore: у пункті лише 3 вікна видачі, 10 клієнтів чекають своєї черги
    private static void SemaphoreDemo()
    {
        using var windows = new Semaphore(3, 3);
        int inside = 0, maxInside = 0;
        var tasks = Enumerable.Range(1, 10).Select(n => Task.Run(() =>
        {
            windows.WaitOne();
            try
            {
                var now = Interlocked.Increment(ref inside);
                InterlockedMax(ref maxInside, now);
                Thread.Sleep(30);
                Interlocked.Decrement(ref inside);
            }
            finally
            {
                windows.Release();
            }
        })).ToArray();
        Task.WaitAll(tasks);
        Console.WriteLine($"Semaphore(3): обслужено 10 клієнтів, одночасно біля вікон було не більше {maxInside}");
    }

    // AutoResetEvent: кур'єр сигналізує оператору про кожну розвантажену посилку
    private static void AutoResetEventDemo()
    {
        using var unloaded = new AutoResetEvent(false);
        using var accepted = new AutoResetEvent(false);
        var log = new List<string>();
        var operatorThread = new Thread(() =>
        {
            for (int i = 1; i <= 3; i++)
            {
                unloaded.WaitOne();
                log.Add($"оператор прийняв посилку {i}");
                accepted.Set();
            }
        });
        operatorThread.Start();
        for (int i = 1; i <= 3; i++)
        {
            log.Add($"кур'єр розвантажив посилку {i}");
            unloaded.Set();
            accepted.WaitOne();
        }
        operatorThread.Join();
        Console.WriteLine("AutoResetEvent: " + string.Join(" -> ", log));
    }

    // ManualResetEventSlim: усі оператори чекають відкриття пункту о 9:00
    private static void ManualResetEventSlimDemo()
    {
        using var opened = new ManualResetEventSlim(false);
        int started = 0;
        var workers = Enumerable.Range(0, 4).Select(_ => Task.Run(() =>
        {
            opened.Wait();
            Interlocked.Increment(ref started);
        })).ToArray();
        Thread.Sleep(50);
        var beforeOpen = Volatile.Read(ref started);
        opened.Set();
        Task.WaitAll(workers);
        Console.WriteLine($"ManualResetEventSlim: до відкриття працювало {beforeOpen} операторів, після сигналу {started}");
    }

    // Interlocked: атомарний підрахунок ваги без lock
    private static void InterlockedDemo()
    {
        long totalGrams = 0;
        Parallel.For(0, 10_000, _ => Interlocked.Add(ref totalGrams, 250));
        Console.WriteLine($"Interlocked: 10000 посилок по 250 г = {totalGrams / 1000} кг");
    }

    private static void InterlockedMax(ref int target, int value)
    {
        int current;
        while ((current = Volatile.Read(ref target)) < value &&
               Interlocked.CompareExchange(ref target, value, current) != current) { }
    }
}
