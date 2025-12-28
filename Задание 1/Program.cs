// Что это такое - я не знаю, оно само появилось
using Microsoft.VisualBasic.FileIO;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Runtime.InteropServices;

// Спрашиваем у пользователя диапазон в котором будем генерировать рандомные числа
Console.Write("Lower bound of random: ");
double lower_bound = Convert.ToDouble(Console.ReadLine());
Console.Write("Upper bound of random: ");
double upper_bound = Convert.ToDouble(Console.ReadLine());

// Создаем две матрицы, которые заполняем рандомными чмслами
MyMatrix A = new MyMatrix(3, 3, lower_bound, upper_bound);
MyMatrix B = new MyMatrix(3, 3, lower_bound, upper_bound);

// Выводим матрицы на экран
Console.WriteLine("Matrix A:");
A.print();
Console.WriteLine("\nMatrix B:");
B.print();
// А затем различные операции с матрицами
Console.WriteLine("\nA+B:");
(A + B).print();
Console.WriteLine("\nA-B:");
(A - B).print();
Console.WriteLine("\nA*B:");
(A * B).print();
Console.WriteLine("\nB*A:");
(B * A).print();
Console.WriteLine("\nA*3,14");
(A * 3.14).print();
// И пробуем достать какой-нибудь элемент
Console.WriteLine("\nA[1][1]: {0:f2}", A[1, 1]);

// класс матрицы
class MyMatrix
{
    double[][] matrix;  // Двумерный массив в котором храним числа
    int m, n;           // Высота и ширина матрицы

    // Конструктор для использования врутри класса (не тратит время на инициализацию ячеек матрицы)
    private MyMatrix(int m, int n)
    {
        // Записываем размеры
        this.m = m;
        this.n = n;
        // Инициализируем матрицу (массив указателей)
        matrix = new double[m][];   // delete делать не надо, потому что есть сборщик мусора
        for (int i = 0; i < m; i++)
        {
            // Инициализируем строчки матрицы (массив чисел)
            matrix[i] = new double[n];
        }
    }
    // Публичный конструктор задающий рандомные числа
    public MyMatrix(int m, int n, double lower_bound, double upper_bound)
    {
        // Записываем размеры
        this.m = m;
        this.n = n;
        // Инициализируем матрицу
        matrix = new double[m][];
        // Делаем генератор случайных чисел
        Random random = new Random();
        // Проходимся по матрице
        for (int i = 0; i < m; i++)
        {
            // Инициализируем строчки и заполняем их случайными числами
            matrix[i] = new double[n];
            for (int j = 0; j < n; j++)
            {
                matrix[i][j] = lower_bound + random.NextDouble() * (upper_bound - lower_bound);
            }
        }
    }
    // Перегружаем оператор сложения
    public static MyMatrix operator +(MyMatrix a, MyMatrix b)
    {
        // Если размеры матриц совпали
        if (a.m == b.m && a.n == b.n) {
            // Создаем новую матрицу
            MyMatrix result_matrix = new MyMatrix(a.m, a.n);
            // Проходимся по ее ячейкам
            for (int i = 0; i < a.m; i++)
            {
                for (int j = 0; j < a.n; j++)
                {
                    // И записываем сюда сумму. Обратить внимание - двойное индексирование пишется через запятую, а не [i][j] (именно в MyMatrix, в обычных типах - как обычно)
                    result_matrix[i, j] = a[i, j] + b[i, j];
                }
            }
            return result_matrix;
        }
        // Если размеры матриц не совпали, то возвращаем пустую матрицу
        return new MyMatrix(0, 0, 0, 0);
    }
    // Аналогично реализуем разность
    public static MyMatrix operator -(MyMatrix a, MyMatrix b)
    {
        if (a.m == b.m && a.n == b.n)
        {
            MyMatrix result_matrix = new MyMatrix(a.m, a.n);
            for (int i = 0; i < a.m; i++)
            {
                for (int j = 0; j < a.n; j++)
                {
                    result_matrix[i, j] = a[i, j] - b[i, j];
                }
            }
            return result_matrix;
        }
        return new MyMatrix(0, 0, 0, 0);
    }
    // Умножение матриц
    public static MyMatrix operator *(MyMatrix a, MyMatrix b)
    {
        // Если ширина левой матрицы равна высоте правой матрицы
        if (a.n == b.m)
        {
            // Создаем новую матрицу. Обратить внимание на размер матрицы!
            MyMatrix result_matrix = new MyMatrix(a.m, b.n);
            // Проходимся по ячейкам матрицы
            for (int i = 0; i < a.m; i++)
            {
                for (int j = 0; j < b.n; j++)
                {
                    // И по формуле для умножения матриц складываем (https://wikimedia.org/api/rest_v1/media/math/render/svg/53586d189af97841e3214e4b1f38d4545e6655fc)
                    result_matrix[i, j] = 0;
                    // Проходимся по строчке матрицы A и по столбцу матрицы B (их размеры совпадают)
                    for (int k = 0; k < a.n; k++)
                    {
                        result_matrix[i, j] += a[i, k] * b[k, j];
                    }
                }
            }
            return result_matrix;
        }
        // Если размеры матриц не подходят друг другу, возвращаем пустую матрицу
        return new MyMatrix(0, 0, 0, 0);
    }
    // Умножение матрицы на число вида A*2 (аналогично сложению)
    public static MyMatrix operator *(MyMatrix a, double num)
    {
        MyMatrix result_matrix = new MyMatrix(a.m, a.n);
        for (int i = 0; i < a.m; i++)
        {
            for (int j = 0; j < a.n; j++)
            {
                result_matrix[i, j] = a[i, j] * num;
            }
        }
        return result_matrix;
    }
    // Умножение матрицы на число вида 2*A (вызывает предыдущий оператор😉)
    public static MyMatrix operator *(double num, MyMatrix a)
    {
        return a * num;
    }
    // Деление матрицы на число (аналогично умножению на число)
    public static MyMatrix operator /(MyMatrix a, double num)
    {
        if (num != 0)
        {
            MyMatrix result_matrix = new MyMatrix(a.m, a.n);
            for (int i = 0; i < a.m; i++)
            {
                for (int j = 0; j < a.n; j++)
                {
                    result_matrix[i, j] = a[i, j] / num;
                }
            }
            return result_matrix;
            // Еще тут можно было вместо всего этого блока
            // return a * (1.0 / num)
        }
        // Если попытались поделить на ноль - возвращаем пустую матрицу
        return new MyMatrix(0, 0, 0, 0);
    }
    
    // Индексатор (позволяет писать matrix[i, j])
    public double this[int index1, int index2]
    {
        get => matrix[index1][index2];
        set => matrix[index1][index2] = value;
    }
    // Метод вывода матрицы на экран
    public void print()
    {
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write("{0:f2}\t", matrix[i][j]);
            }
            Console.WriteLine();
        }
    }
}