// Создаем 4 объекта разных классов, все их можем привести к типу Venicle
Venicle bike = new Venicle(150, 20, 2020);
Venicle plane = new Plane(1_000_000, 650, 2006, 10_000, 5);
Venicle car = new Car(10_000, 220, 2013);
Venicle ship = new Ship(5_000_000, 40, 2000, 35, "Portland");

// Печатаем данные о транспортных средствах
bike.Print();
plane.Print();  // Обратим свое внимание на то, что здесь сработает метод класса Plane, а не Venicle
car.Print();
ship.Print();

// Класс Venicle - наш базовый класс, от которого будем наследоваться
class Venicle
{
    int price, speed, year; // Приватные поля (в производных классах их будет больше)
    // Конструктор для определения полей
    public Venicle(int price, int speed, int year)
    {
        this.price = price;
        this.speed = speed;
        this.year = year;
    }
    // Print определен с ключевым словом virtual чтобы работало переопределение
    public virtual void Print()
    {
        Console.WriteLine("\tPrice: {0}\n\tSpeed: {1}\n\tYear: {2}", price, speed, year);
    }
}

// Произодный класс Plane от класса Venicle
class Plane : Venicle
{
    int height, passangers; // Поля, добавляющиеся к price, speed, year
    // В конструкторе с помощью base вызываем конструктор Venicle и передаем ему параметры
    public Plane(int price, int speed, int year, int height, int passangers) : base(price, speed, year)
    {
        // Добавочные поля должны заполнить сами, base нам тут не поможет
        this.height = height;
        this.passangers = passangers;
    }
    // Переопределенный метод Print определяем с ключевым словом override, чтобы работал именно он, а не Print из Venicle
    public override void Print()
    {
        Console.WriteLine("Plane");
        base.Print();
        Console.WriteLine("\tHeight: {0}\n\tPassangers: {1}", height, passangers);
    }
}
// И тд по аналогии
class Car : Venicle
{
    // Здесь дополнительных полей нет, поэтому и конструктор просто вызывает конструктор Venicle с помощью base
    public Car(int price, int speed, int year) : base(price, speed, year) { }
    public override void Print()
    {
        Console.WriteLine("Car");
        base.Print();
    }
}
class Ship : Venicle
{
    int passangers;
    string port;
    public Ship(int price, int speed, int year, int passangers, string port) : base(price, speed, year)
    {
        this.passangers = passangers;
        this.port = port;
    }
    public override void Print()
    {
        Console.WriteLine("Ship");
        base.Print();
        Console.WriteLine("\tPassangers: {0}\n\tPort: {1}", passangers, port);
    }
}