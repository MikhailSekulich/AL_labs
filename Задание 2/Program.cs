using System.Collections;

// Создаем свой список
MyList<double> my_doubles = new MyList<double>(1, 3.14, 2.718281828459045235360);

// Преобразуем список
my_doubles.Add(-0.6);
my_doubles.Add(15);
my_doubles.Print();
Console.WriteLine(my_doubles[3]);
my_doubles.Resize(2);
my_doubles.Print();

// Класс списка
    // Примечание: наследование от IEnumerable<T> нужно для работы с foreach,
    // для базового решения задачи оно необязательно
    // Примечание 2: по факту мы реализуем аналог vector из C++, а не list
class MyList<T> : IEnumerable<T>
{
    // Данные из списка (можно пользоваться только массивами, указателей нет)
    private T[] data;
    // capacity = размер массива (вместимость списка); capacity удваивается каждый раз, когда в массиве не хватает места
    // size = реальное количество проинициализированных элементов в массиве; size <= capacity
    private int capacity = 1, size = 0;

    // Конструкторы
    public MyList()
    {
        data = new T[capacity];
    }
    public MyList(int capacity)
    {
        this.capacity = capacity;
        data = new T[capacity];
    }
    public MyList(params T[] data)  // Проиницилизированный (пример: MyList<Car> list = new MyList<Car>(car1, car2, car3);)
    {
        size = data.Length;    // Количество элементов = количество параметров на входе
        // Вычисляем минимальную степень двойки, в которую поместятся все элементы
        int tmp = (int)Math.Pow(2, Math.Ceiling(Math.Log2(data.Length)));
        capacity = (tmp > size) ? tmp : size;   // Записываем tmp в capacity (проверка фиктивная, но нужна *на всякий случай*)
        this.data = new T[capacity];            // Выделяем память для массива
        // Проходимся по всем элементам и записываем их в список
        for (int i = 0; i < size; i++) this.data[i] = data[i];
    }

    // Изменение размера массива (работает как для увеличения, так и для уменьшения размера)
    public void Resize(int new_capacity)
    {
        // Выделяем память нового размера
        T[] new_data = new T[new_capacity];
        // Пока есть элементы из старого массива - записываем их в начало нового массива
        for (int i = 0; i < Math.Min(capacity, new_capacity); i++) new_data[i] = data[i];
        // P.s. остальная часть массива не инициализируется для эффективности, а capacity здесь можно заменить на size
        
        // Перезаписываем новые данные
        capacity = new_capacity;
        size = Math.Min(size, new_capacity);
        data = new_data;
    }

    // Просто функция для удваивания размера массива (мне было лень)
    private void Double() => Resize(capacity * 2);

    // Добавление элемента в конец списка
    public void Add(T item)
    {
        if (size == capacity) Double(); // Если места в массиве закончились - удвоить его
        data[size++] = item;            // Записать дополнительный элемент в массив и увеличить размер на единицу
    }

    // Индексатор
    public T this[int index]
    {
        // Получение значения по индексу
        get
        {
            // Если за пределами массива - ошибка
            if (index < 0 || index >= size) throw new ArgumentOutOfRangeException("Wrong indexation.");
            return data[index];     // Иначе возвращаем данные
        }
        // Запись в массив по индексу
        set
        {
            // Если за пределами массива - ошибка
            if (index < 0 || index >= size) throw new ArgumentOutOfRangeException("Wrong indexation.");
            data[index] = value;    // Иначе записываем данные
        }
    }
    
    // Просто свойство для получения длины. Изменять нельзя, set не пишем (надо по ТЗ)
    public int Length { get => size; }

    /// НЕОБЯЗАТЕЛЬНАЯ ЧАСТЬ, КОТОРАЯ НЕМНОГО УПРОЩАЕТ ЖИЗНЬ
    /// Функции, необходимые для работы foreach
    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < size; i++) yield return data[i];
    }
    IEnumerator<T> IEnumerable<T>.GetEnumerator() => GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    // Вывод на экран 
    public void Print()
    {
        // Проходимся по всем элементам массива
            // Примечание: замена this на data в этом случае приведет к выводу на экран непроинициализированных данных
        foreach (T item in this)
        {
            // Пробуем вывести на экран, если нет такого варианта - ошибка, печатайте сами
            try
            {
                Console.Write($"{item} ");  // Элементы через пробел
            } catch {
                throw new Exception("Don't know how to print :3");
            }
        }
        Console.WriteLine("\n");    // Разделитель
    }
}