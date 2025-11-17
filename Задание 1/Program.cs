using System.ComponentModel.DataAnnotations;

// Основная часть программы
// Создаем матрицу 3 строки, 5 столбцов, заполняем числами от 4 до 12
MyMatrix mat = new MyMatrix(3, 5, 4, 12);

// Преобразования
mat.Show();
mat.Fill();
mat.Show();
mat.ChangeSize(5, 2);
mat.Show();
mat[1, 1] = 19;
mat.Show();
mat.ShowPartially(1, 4, 0, 2);

// Класс матрицы
class MyMatrix
{
    private int m=0, n=0;       // Размеры матрицы
    private int lower, upper;   // Границы, в которых генерируем числа
    private int[][] matrix;     // Данные внутри матрицы

    // Конструктор
    public MyMatrix(int m, int n, int lower, int upper)
    {
        this.lower = lower;     // Задаем границы генерации
        this.upper = upper;
        ChangeSize(m, n);       // Выделяем память и заполняем случайными числами
    }

    // Перезаполнение матрицы случайными числами
    public void Fill()
    {
        Random random = new Random();   // Генератор случайных чисел
        // Проходимся по всем строкам и столбцам
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                matrix[i][j] = random.Next(lower, upper + 1);   // И генерируем числа
            }
        }
    }

    // Изменение размера матрицы
        // Примечание: если до этого матрица имела размеры 0*0 (т. е. не существовала), то
        // ChangeSize(m, n) выделит память для матрицы m*n и проинициализирует ее случайными значениями
    public void ChangeSize(int m, int n)
    {
        // Выделяем память для матрицы нового размера
        int[][] new_matrix = new int[m][];  // Количество строк
        for (int i = 0; i < m; i++) new_matrix[i] = new int[n]; // И в каждой строке количество столбцов

        Random random = new Random();   // Генератор случайных чисел
        // Проходимся по всем строкам и столбцам
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (i < this.m && j < this.n)   // Если находимся в той области, где есть данные из старой матрицы
                {
                    new_matrix[i][j] = matrix[i][j];    // Переносим их
                }
                else                            // Иначе, если за пределами старой матрицы
                {
                    new_matrix[i][j] = random.Next(lower, upper+1); // Генерируем случайные числа
                }
            }
        }

        // Перезаписываем новые данные
        matrix = new_matrix;
        this.m = m;
        this.n = n;
    }

    // Частичный вывод на экран (rows - строки, columns - столбцы)
    public void ShowPartially(int rows_from, int rows_to, int columns_from, int columns_to)
    {
        // Если хотим вывести больше, чем есть в таблице - то не будем выводить вовсе
        if ((columns_from < 0) || (columns_to > n) || (rows_from < 0) || (rows_to > m)) return;

        // Проход по всем *заданным* строкам и столбцам
        for (int i = rows_from; i < rows_to; i++)
        {
            for (int j = columns_from; j < columns_to; j++)
            {
                Console.Write($"{matrix[i][j]} ");  // Вывод на экран элементов внутри одной строки через пробел
            }
            Console.WriteLine();    // Переход к новой строке
        }
        Console.WriteLine("\n");    // Разделитель
    }

    // Полный вывод = частичный вывод всех строк и всех столбцов
    public void Show() => ShowPartially(0, m, 0, n);

    // Индексатор
    public int this[int index1, int index2] {
        // Получение значения из матрицы
        get
        {
            // Если за пределами матрицы - ошибка
            if ((index1 < 0) || (index1 >= m) || (index2 < 0) || (index2 >= n)) throw new ArgumentOutOfRangeException("Wrong indexation.");
            return matrix[index1][index2];  // Иначе вернет значение
        }
        // Установка значения в матрице (по индексу)
        set
        {
            // Если за пределами матрицы - ошибка
            if ((index1 < 0) || (index1 >= m) || (index2 < 0) || (index2 >= n)) throw new ArgumentOutOfRangeException("Wrong indexation.");
            matrix[index1][index2] = value; // Иначе изменяем матрицу
        }
    } 
}