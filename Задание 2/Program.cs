// C:\Users\User\Documents\МГТУ им Баумана\семестр 3\алгоритмические языки\Лабораторная работа 8

// Библиотеки
using System.IO.Compression;
using System.Text;

// Спрашиваем у пользователя путь к каталогу и имя файла, который будем искать
Console.Write("Directory path: ");
string? directory_path = Console.ReadLine();
Console.Write("File name: ");
string? file_name = Console.ReadLine();
// Если не ввели данные - выходим из программы
if (directory_path is null || file_name is null) return;

// Перебор всех найденных файлов
Console.WriteLine();
foreach (string file in find_file(directory_path, file_name))
{
    // Открываем файл
    using (FileStream fs = new FileStream(file, FileMode.Open))
    {
        byte[] buffer = new byte[fs.Length];                // Место в оперативной памяти для записи из файла
        fs.Read(buffer, 0, buffer.Length);                  // Записываем данные в оперативную память
        string text = Encoding.Default.GetString(buffer);   // Переделываем в текст
        Console.WriteLine($"\tFound file:\n{file}\n\n\tContent:\n{text}\n");

        // Сжатие файла
        // Даем название сжатому файлу
        string compressed_file = file + ".gz";
        // Создаем файл, в который поместим сжатые данные
        using FileStream target_file = new FileStream(compressed_file, FileMode.Create);
        // Создаем поток для сжатия файлов
        using GZipStream compressor = new GZipStream(target_file, CompressionMode.Compress);
        // Передаем данные из исходного файла в поток для сжатия
        compressor.Write(buffer, 0, buffer.Length);
        // Вывод на экран
        Console.WriteLine($"\tCompressed file successfully\n\n\n");
    }
}

// Коллекция строк - названий файлов
IEnumerable<string> find_file(string directory_path, string file_name)
{
    // Перебираем все файлы в каталоге
    foreach (string file in Directory.EnumerateFiles(directory_path))
    {
        // Если нашли нужный файл - возвращаем его
        if (file == directory_path + "\\" + file_name) yield return file;
    }
    // Перебираем все подкаталоги в каталоге
    foreach (string directory in Directory.EnumerateDirectories(directory_path))
    {
        // Возвращаем все подходящие файлы, найденные в подкаталоге
        foreach(string file in find_file(directory, file_name)) yield return file;
    }
    // Конец последовательности
    yield break;
}