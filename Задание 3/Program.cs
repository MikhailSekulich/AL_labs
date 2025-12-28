// СОбираем гараж из трех машин
CarCatalog my_cars = new CarCatalog(new Car[] {
    new Car("Toyota", 1990, 280),
    new Car("Tesla", 2020, 250),
    new Car("Volkswagen", 2016, 180)
});

// Выводим на экран все машины
Console.WriteLine("All the cars:");
foreach (var car in my_cars) car.Print();

// В обратном порядке
Console.WriteLine("\n\nCars reversed:");
foreach (var car in my_cars.ReverseEnumerator()) car.Print();

// Фильтр по максимальной скорости
Console.WriteLine("\n\nCars with max speed of 280");
foreach (var car in my_cars.FilterBySpeed(280)) car.Print();

// Фильтр по году производства
Console.WriteLine("\n\nCars produced in 2016");
foreach (var car in my_cars.FilterByYear(2016)) car.Print();

// Класс для гаража
class CarCatalog
{
    Car[] cars; // Массив машин
    // Конструктор
    public CarCatalog(params Car[] cars)
    {
        this.cars = cars;
    }
    // Обычный итератор (вовзращает все элементы в прямом порядке)
    public IEnumerator<Car> GetEnumerator()
    {
        // Проходимся по всем элементам массива и "выкрикиваем" их, то есть делаем return, а из функции не выходим
        for (int i = 0; i < cars.Length; i++) yield return cars[i];
    }
    // Итератор в обратном направлении (берет элементы с конца)
    public IEnumerable<Car> ReverseEnumerator()
    {
        for (int i = 1; i <= cars.Length; i++) yield return cars[cars.Length - i];
    }
    // Фильтр по году производства (возвращает только совпадения)
    public IEnumerable<Car> FilterByYear(int year)
    {
        for (int i = 0; i < cars.Length; i++)
        {
            if (cars[i].ProductionYear == year) yield return cars[i];
        }
    }
    // Фильтр по скорости (аналогично)
    public IEnumerable<Car> FilterBySpeed(int speed)
    {
        for (int i = 0; i < cars.Length; i++)
        {
            if (cars[i].MaxSpeed == speed) yield return cars[i];
        }
    }
}