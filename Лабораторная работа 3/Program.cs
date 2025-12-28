// Создаем два вектора
Vector vec1 = new Vector(3, 4, 5);
Vector vec2 = new Vector(1, 2, 3);
// Проверяем работоспособность оператора +
Vector vec3 = vec1 + vec2;
// Выводим все на экран
vec1.print();
vec2.print();
vec3.print();
// Не обязательно сохранять результат операции в переменную, можно сразу вывести на экран
Console.WriteLine(vec1*vec2);   // Тут умножение - скалярное
(2*vec1).print();
(vec1*2).print();
Console.WriteLine(vec1 < vec2);

// Наша структура (по тз именно структура, не класс!)
struct Vector {
    private double x, y, z; // Три координаты
    // Конструктор, в котором передаем значения внутренним полям
    public Vector(double x, double y, double z) {
        this.x = x;
        this.y = y;
        this.z = z;
    }

    // Перегружаем операторы - обязательно public static *** operator ???
    // Вместо *** написать тип возвращаемого значения, вместо ??? - оператор, который перегружаем
    public static Vector operator + (Vector a, Vector b) {
        // Чтобы создать новый вектор из имеющихся двух, используем new
        return new Vector(a.x + b.x, a.y + b.y, a.z + b.z);
    }
    public static double operator * (Vector a, Vector b) {
        return a.x * b.x + a.y * b.y + a.z * b.z;   // Если нужно просто число, можно обойтись без new
    }
    // Продолжаем перегружать операторы
    public static Vector operator * (double num, Vector a) {
        return new Vector(num*a.x, num*a.y, num*a.z);
    }
    public static Vector operator * (Vector a, double num) {
        return new Vector(num*a.x, num*a.y, num*a.z);
    }
    public static bool operator < (Vector a, Vector b) {
        return a.length() < b.length();
    }
    public static bool operator > (Vector a, Vector b) {
        return a.length() > b.length();
    }
    public static bool operator <= (Vector a, Vector b) {
        return a.length() <= b.length();
    }
    public static bool operator >= (Vector a, Vector b) {
        return a.length() >= b.length();
    }
    // Пара методов - для вывода на экран и для получения длины вектора
    public void print() {
        Console.WriteLine("{0}, {1}, {2}", x, y, z);
    }
    public double length() {
        return Math.Sqrt(x*x + y*y + z*z);
    }
}