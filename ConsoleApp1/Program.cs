using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

enum CargoType { Bread, Banana, Clothes }

class Ship
{
    public CargoType Type { get; }
    public int Capacity { get; }

    public Ship(CargoType type, int capacity)
    {
        Type = type;
        Capacity = capacity;
    }
}

class Port
{
    // туннель
    private SemaphoreSlim tunnel = new SemaphoreSlim(5);

    // очереди под каждый тип
    private BlockingCollection<Ship> breadQueue = new BlockingCollection<Ship>();
    private BlockingCollection<Ship> bananaQueue = new BlockingCollection<Ship>();
    private BlockingCollection<Ship> clothesQueue = new BlockingCollection<Ship>();

    private Random rand = new Random();

    public void Start()
    {
        // генератор
        Task.Run(() => GenerateShips());

        // причалы
        Task.Run(() => ProcessPier(CargoType.Bread, breadQueue));
        Task.Run(() => ProcessPier(CargoType.Banana, bananaQueue));
        Task.Run(() => ProcessPier(CargoType.Clothes, clothesQueue));
    }

    private void GenerateShips()
    {
        while (true)
        {
            Thread.Sleep(1000);

            var type = (CargoType)rand.Next(3);
            int capacity = new[] { 10, 50, 100 }[rand.Next(3)];

            var ship = new Ship(type, capacity);

            Console.WriteLine($"[ГЕНЕРАТОР] Корабль: {type}, вместимость {capacity}");

            // ждем вход в туннель
            tunnel.Wait();

            Console.WriteLine($"[ТУННЕЛЬ] Корабль вошёл: {type}");

            // кладем в нужную очередь
            switch (type)
            {
                case CargoType.Bread:
                    breadQueue.Add(ship);
                    break;
                case CargoType.Banana:
                    bananaQueue.Add(ship);
                    break;
                case CargoType.Clothes:
                    clothesQueue.Add(ship);
                    break;
            }
        }
    }

    private void ProcessPier(CargoType type, BlockingCollection<Ship> queue)
    {
        foreach (var ship in queue.GetConsumingEnumerable())
        {
            Console.WriteLine($"[ПРИЧАЛ {type}] Начал загрузку корабля ({ship.Capacity})");

            int seconds = ship.Capacity / 10;

            for (int i = 0; i < seconds; i++)
            {
                Thread.Sleep(1000);
                Console.WriteLine($"[ПРИЧАЛ {type}] Загружено {(i + 1) * 10}/{ship.Capacity}");
            }

            Console.WriteLine($"[ПРИЧАЛ {type}] Загрузка завершена");

            // освобождаем туннель
            tunnel.Release();
            Console.WriteLine($"[ТУННЕЛЬ] Корабль вышел: {type}");
        }
    }
}

class Program
{
    static void Main()
    {
        Port port = new Port();
        port.Start();

        Console.ReadLine();
    }
}