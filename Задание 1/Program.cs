using Newtonsoft.Json.Linq; // Для преобразования ответов от marketdata в JSON

// Файлы с которыми будем работать: список интересующих акций, токен для работы с API, файл для записи цен
const string ticker_file = "C:\\Users\\User\\Documents\\МГТУ им Баумана\\семестр 3\\алгоритмические языки\\Лабораторная работа 9\\Задание 1\\ticker.txt";
const string API_token_file = "C:\\Users\\User\\Documents\\МГТУ им Баумана\\семестр 3\\алгоритмические языки\\Лабораторная работа 9\\Задание 1\\API_token.txt";
const string output_file = "C:\\Users\\User\\Documents\\МГТУ им Баумана\\семестр 3\\алгоритмические языки\\Лабораторная работа 9\\Задание 1\\output.txt";

// Сегодняшняя дата и дата год назад (если поставить -365, то получим ошибку из-за бесплатной подписки: максимум можно получать данные за 364 дня)
string today = DateTime.Now.ToString("yyyy-MM-dd");     // yyyy-MM-dd это год-месяц-день. В таком формате хотим даты
string year_ago = DateTime.Now.AddDays(-364).ToString("yyyy-MM-dd");
Console.WriteLine($"Today: {today}, year ago: {year_ago}");

// Мьютекс для потокобезопасности записи в файл (вспомним, что на этом уровне мы находимся в main-потоке)
Mutex mutex = new Mutex();

// Читаем свой токен из файла
string? token = File.ReadAllText(API_token_file);
if (token is null) return;
Console.WriteLine(token);

// Создаем файл для вывода данных
using (FileStream output = new FileStream(output_file, FileMode.Create));

// Коллекция задач, которые ставим в очередь
List<Task> tasks = new List<Task>();
foreach (string ticker in File.ReadLines(ticker_file))  // Проход по всем акциям
{
    Console.WriteLine(ticker);  // Выводим на экран акцию
    tasks.Add(GetData(mutex, ticker, token, year_ago, today, output_file)); // Добавляем задачу в очередь (никаких await здесь, нам не нужно ждать ее завершения!)
    Thread.Sleep(20);   // Спим некоторое время, чтобы не отправлять слишком много запросов на сайт (ограничения API)
}
await Task.WhenAll(tasks);  // Дожидаемся всех запросов в сеть и записей в файл


// Получение данных из сети
async Task GetData(Mutex mutex, string ticker, string key, string from_date, string to_date, string output_file)
{
    using (HttpClient client = new HttpClient())    // Клиент для запросов в сеть, удалится при выходе из блока (свой у каждого потока)
    {
        try
        {
            // Отправляем запросы в сеть до тех пор, пока не получим ответ
            string? result = null;
            while (result is null) result = await client.GetStringAsync($"https://api.marketdata.app/v1/stocks/candles/D/{ticker}/?from={from_date}&to={to_date}&token={key}");
            // Преобразуем строку в JSON-формат
            JObject parsed_json = JObject.Parse(result);
            if (parsed_json["l"] is null || parsed_json["h"] is null) return;   // Если не получили данные - выходим из программы
            // Считаем среднюю стоимость low (["l"]) и среднюю стоимость high (["h"])
            double average_price = (parsed_json["l"].ToObject<List<double>>().Average() + parsed_json["h"].ToObject<List<double>>().Average()) /2;
            // Записываем полученные данные в файл
            WriteData(mutex, output_file, $"{ticker}: {average_price}");
        } catch (Exception ex) {
            // Если получили ошибку - записываем ее в файл в любом случае
            WriteData(mutex, output_file, $"{ticker}: {ex.Message}");
        }
    }
}

// Потокобезопасная запись данных в файл
async Task WriteData(Mutex mutex, string file, string data)
{
    // Блокируем поток
    mutex.WaitOne();
    try
    {
        // Записываем данные
        using (StreamWriter writer = new StreamWriter(file, true)) await writer.WriteLineAsync(data);
    }
    finally
    {
        // После записи освобождаем поток
        mutex.ReleaseMutex();
    }
}