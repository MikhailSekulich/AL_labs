// Создаем три машины
Car car1 = new Car("Toyota", "2JZ", 280);
Car car2 = new Car("Tesla", "P100D", 250);
Car car3 = new Car("Volkswagen", "AKL", 180);
// Собираем из этих машин гараж
CarsCatalog catalog = new CarsCatalog(car1, car2, car3);

// Проверяем работу операторов сравнения и метод ToString
Console.WriteLine("Is {0} same to {1}? {2}", car1.ToString(), car2.ToString(), car1 == car2);
Console.WriteLine("Is {0} same to {1}? {2}", car1.ToString(), car1.ToString(), car1 == car1);
Console.WriteLine("Is {0} not same to {1}? {2}", car1.ToString(), car2.ToString(), car1 != car2);

// Выводим на экран все машины из гаража
Console.WriteLine("\nCars in catalog");
for (int i = 0; i < catalog.Length; i++)
{
    Console.WriteLine("{0}", catalog[i]);
}

// Интерфейс IEquatable. Тут мы заранее описываем те методы, с помощью которых будем сравнивать объекты класса T
public interface IEquatable<T>
{
    bool Equals(T other);
}

// Класс для машины
class Car : IEquatable<Car>
{
    // Внутренние поля
    string Name, Engine;
    int MaxSpeed;
    // Простой конструктор
    public Car(string Name, string Engine, int MaxSpeed)
    {
        this.Name = Name;
        this.Engine = Engine;
        this.MaxSpeed = MaxSpeed;
    }
    // Перегружаем метод ToString, и из-за перегрузки пишем override
    public override string ToString()
    {
        return Name;
    }
    public string GetName() { return Name; }
    public string GetEngine() { return Engine; }
    // Equals было определено внутри IEquatable
    public bool Equals(Car car)
    {
        return (Name == car.Name) && (Engine == car.Engine) && (MaxSpeed == car.MaxSpeed);
    }
    // И перегрузка операторов == и !=
    public static bool operator == (Car a, Car b)
    {
        return a.Equals(b);
    }
    public static bool operator != (Car a, Car b)
    {
        return !(a.Equals(b));
    }
}

// Класс для гаража
class CarsCatalog
{
    Car[] cars; // Массив машин в гараже
    public int Length { get => cars.Length; } // Чтобы можно было узнать количество машин в гараже
    // Конструктор суперпростой, params для перечисления любого числа машин через запятую
    public CarsCatalog(params Car[] cars)
    {
        this.cars = cars;
    }
    // А это индексатор! Он пишется не совсем как оператор, в названии ничего не менять
    public string this[int index]
    {
        // get для получения элемента, типа catalog[i]
        get
        {
            return "Car: " + cars[index].GetName() + "\n\tEngine: " + cars[index].GetEngine();
        }
        // set для изменения элемента, если нужно catalog[i] = 3. Но нам не надо, и этого болка нет
    }
}