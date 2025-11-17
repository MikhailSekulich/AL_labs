using System.Collections;

// Создаем свой словарь
MyDictionary<int, string> people = new MyDictionary<int, string>(
    new Node<int, string>(1, "Alice"),
    new Node<int, string>(2, "Bob"),
    new Node<int, string>(3, "Eva")
);

// Преобразуем словарь
people.Add(4, "Charlie");
people[5] = "Diego";
people.Print();

// Класс ячейки словаря - ключ + значение. Сильно упрощает инициализацию словаря
struct Node<TKey, TValue>
{
    public TKey key;
    public TValue value;
    public Node(TKey key, TValue value)
    {
        this.key = key;
        this.value = value;
    }
    public Node()
    {
        this.key = default(TKey);
        this.value = default(TValue);
    }
}

// Класс словаря
    // Примечание: наследование от IEnumerable<T> нужно для работы с foreach,
    // для базового решения задачи оно необязательно
    // Примечание 2: по факту мы реализуем map из C++
class MyDictionary<TKey, TValue> : IEnumerable<Node<TKey, TValue>>
{
    // Данные словаря (можно использовать два массива типа TKey и TValue, но это не так весело)
    private Node<TKey, TValue>[] data;
    // capacity, size - смотри задание 2
    private int capacity = 1, size = 0;

    // Конструкторы - смотри задание 2
    public MyDictionary()
    {
        data = new Node<TKey, TValue>[capacity];
    }
    public MyDictionary(int capacity)
    {
        this.capacity = capacity;
        data = new Node<TKey, TValue>[capacity];
    }
    public MyDictionary(params Node<TKey, TValue>[] data)
    {
        this.size = data.Length;
        int tmp = (int)Math.Pow(2, Math.Ceiling(Math.Log2(data.Length)));
        this.capacity = (tmp > data.Length) ? tmp : data.Length;
        this.data = new Node<TKey, TValue>[capacity];
        for (int i = 0; i < data.Length; i++)
        {
            this.data[i] = data[i];
        }
    }

    // Изменение размера массива - смотри задание 2
    public void Resize(int new_capacity)
    {
        Node<TKey, TValue>[] new_data = new Node<TKey, TValue>[new_capacity];
        for (int i = 0; i < Math.Min(capacity, new_capacity); i++) new_data[i] = data[i];
        capacity = new_capacity;
        size = Math.Min(size, new_capacity);
        data = new_data;
    }
    private void Double() => Resize(capacity * 2);
    
    // Добавление элемента - смотри задание 3
    public void Add(TKey key, TValue value)
    {
        if (size == capacity) Double();
        data[size++] = new Node<TKey, TValue>(key, value);
    }

    // Индексатор (другой)
    public TValue this[TKey key]
    {
        // Получение данных из словаря (по ключу, не по индексу)
        get
        {
            // Проходимся по всему списку, и если нашли такой же ключ, то возвращаем значение ячейки
            foreach (Node<TKey, TValue> node in this) if (key.Equals(node.key)) return node.value;
            // Иначе возвращаем пустое значение
            return default(TValue);
        }
        // Запись в словарь (по ключу, не в конец)
        set
        {
            bool to_add = true; // Флажок (нашли/не нашли элемент с таким же ключом)
            // Проходимся по всему списку, и если нашли такой же ключ, то записываем данные в ячейку
            for (int i = 0; i < size; i++) if (key.Equals(data[i].key)) { data[i].value = value; to_add = false; }
            // Если не нашли такой ключ, то добавляем новый элемент
            if (to_add) Add(key, value);
        }   // P.s. то есть у одного ключа всегда только одно значение
    }
    public int Length { get => size; }

    /// НЕОБЯЗАТЕЛЬНАЯ ЧАСТЬ
    /// Функции для работы foreach
    public IEnumerator<Node<TKey, TValue>> GetEnumerator()
    {
        for (int i = 0; i < size; i++) yield return data[i];
    }
    IEnumerator<Node<TKey, TValue>> IEnumerable<Node<TKey, TValue>>.GetEnumerator() => GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    // Вывод на экран - смотри задание 2
    public void Print()
    {
        foreach (Node<TKey, TValue> node in this)
        {
            try
            {
                Console.WriteLine($"{node.key}, {node.value}");
            }
            catch
            {
                throw new Exception("Don't know how to print :3");
            }
        }
        Console.WriteLine("\n");
    }
}