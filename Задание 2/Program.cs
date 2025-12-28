using System.Collections.Immutable;

// Создаем три машины
Car car1 = new Car("Toyota", 1990, 280);
Car car2 = new Car("Tesla", 2020, 250);
Car car3 = new Car("Volkswagen", 2016, 180);
// И делаем из них массив
Car[] cars = { car1, car2, car3 };

// Сортируем по названию
Console.WriteLine("Cars sorted by name:");
Array.Sort(cars, new CarComparer(CarComparer.SortCriteria.Name));
// И печатаем
for (int i = 0; i < cars.Length; i++)
{
    cars[i].Print();
}

// Сортируем по году производства
Console.WriteLine("\n\nCars sorted by production year:");
Array.Sort(cars, new CarComparer(CarComparer.SortCriteria.ProductionYear));
for (int i = 0; i < cars.Length; i++)
{
    cars[i].Print();
}

// Сортируем по максимальной скорости
Console.WriteLine("\n\nCars sorted by max speed:");
Array.Sort(cars, new CarComparer(CarComparer.SortCriteria.MaxSpeed));
for (int i = 0; i < cars.Length; i++)
{
    cars[i].Print();
}

// Интерфейс IComparer, который по идее нужен для того, чтобы сравнивать машины. Но если его применять - ломается программа
/*
public interface IComparer<Car>
{
    public int Compare(Car? car1, Car? car2);
}
*/

// Класс машины
public class Car
{
    // Автосвойства
    public string Name { get; set; }
    public int ProductionYear { get; set; }
    public int MaxSpeed { get; set; }
    // Конструктор для определения свойств
    public Car(string Name, int ProductionYear, int MaxSpeed)
    {
        this.Name = Name;
        this.ProductionYear = ProductionYear;
        this.MaxSpeed = MaxSpeed;
    }
    // Метод для вывода на экран
    public void Print()
    {
        Console.WriteLine("Car");
        Console.WriteLine("\tName: {0}\n\tProductionYear: {1}\n\tMaxSpeed: {2}", Name, ProductionYear, MaxSpeed);
    }
}

// Класс для сравнения машин (наследуется от встроенного интерфейса)
class CarComparer : IComparer<Car>
{
    // Список параметров, по которым можно сортировать
    public enum SortCriteria { Name, ProductionYear, MaxSpeed };
    // Параметр из списка, по которому будем сортировать
    private SortCriteria _criteria;
    // Конструктор
    public CarComparer(SortCriteria criteria)
    {
        _criteria = criteria;
    }

    // Функция сравнения. Должна возвращать положительное число, если "x < y"; отрицательное, если "x > y"; иначе 0
    public int Compare(Car? x, Car? y)
    {
        // Проверки на существование машины
        if (x is null && y is null) return 0;
        if (x is null) return 1;
        if (y is null) return -1;
        // Проходимся по списку параметров сортировки и применяем тот метод, который нам нужен
        return _criteria switch
        {
            SortCriteria.Name => x.Name.CompareTo(y.Name),
            SortCriteria.ProductionYear => x.ProductionYear.CompareTo(y.ProductionYear),
            SortCriteria.MaxSpeed => x.MaxSpeed.CompareTo(y.MaxSpeed),
            _ => 0
        };
    }
}