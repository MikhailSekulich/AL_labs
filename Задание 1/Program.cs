using Newtonsoft.Json.Linq;     // Нужно для легкого извлечения значения полей из строки с погодой, которую отправляет сайт

// Путь к файлу с ключом
const string key_file_name = "C:\\Users\\User\\Documents\\МГТУ им Баумана\\семестр 3\\алгоритмические языки\\Лабораторная работа 6\\Задание 1\\openweathermap_API_key.txt";

// Читаем ключ из файла
string? key;
using (StreamReader reader = new StreamReader(key_file_name))
{
    key = reader.ReadLine();
    if (key is null) throw new Exception("No key.");
}
// Можно заменить на
// string key = "вот здесь ключ";


List<Weather> weather_in_world = new List<Weather>();   // Список данных о погоде
Random random = new Random();                           // Генератор случайных чисел
HttpClient client = new HttpClient();                   // Клиент для отправки запросов в сеть

int count = 1;

// Заполняем данные о погоде
while (weather_in_world.Count < 50)     // Пока у нас меньше 50 блоков данных
{
    Console.WriteLine($"Request {count++}");
    // Генерируем координаты
    double lat = random.NextDouble() * 180 - 90;
    double lon = random.NextDouble() * 360 - 180;
    // Отправляем запрос в сеть и ждем ответ
    Weather? weather = await GetWeather(client, key, lat, lon);
    if (weather is not null) weather_in_world.Add(weather.Value);   // Если пришли данные - записываем
}

// Выводим на экран все данные
foreach (Weather w in weather_in_world)
{
    Console.WriteLine($"{w.Country} {w.Name} {w.Temp} {w.Description}");
}
Console.WriteLine("\n\n\n");

// Само задание
Weather max_temp_country = weather_in_world.OrderByDescending(t => t.Temp).First(); // Сортируем по убыванию температуры и берем первый элемент
Weather min_temp_country = weather_in_world.OrderBy(t => t.Temp).First();           // Сортируем по возрастанию температуры и берем первый элемент
double average_temp = Math.Round(weather_in_world.Average(t => t.Temp), 2);         // Среднее значение всего списка
int country_count = weather_in_world.DistinctBy(t => t.Country).Count();            // DistinctBy - различные элементы (по стране)
// Ищем первые в списке данные с пометками "clear sky", "rain" и "few clouds"
    // FirstOrDefault вернет блок данных, если есть такая пометка
    // Если пометка не встретилась во всем массиве (данных нет), то вернет пустую структуру Weather
Weather country_clear_sky = weather_in_world.Where(t => t.Description == "clear sky").FirstOrDefault();
Weather country_rain = weather_in_world.Where(t => t.Description == "rain").FirstOrDefault();
Weather country_few_clouds = weather_in_world.Where(t => t.Description == "few clouds").FirstOrDefault();

// Выводим данные о найденных величинах на экран
Console.WriteLine($"Max temp in {max_temp_country.Country}, {max_temp_country.Name}: {max_temp_country.Temp}");
Console.WriteLine($"Min temp in {min_temp_country.Country}, {min_temp_country.Name}: {min_temp_country.Temp}");
Console.WriteLine($"Average temp is {average_temp}");
Console.WriteLine($"Total country count in dataset: {country_count}");
// Если нашли данные с пометками "clear sky", "rain" и "few clouds" то выводим их, иначе - сообщение о том, что таких нет
if (country_clear_sky.Name != default(string))
{
    Console.WriteLine($"First country with 'clear sky' description: {country_clear_sky.Country}, {country_clear_sky.Name}");
} else
{
    Console.WriteLine("No countries with 'clear sky' description");
}
if (country_rain.Name != default(string))
{
    Console.WriteLine($"First country with 'rain' description: {country_rain.Country}, {country_rain.Name}");
} else
{
    Console.WriteLine("No countries with 'rain' description");
}
if (country_few_clouds.Name != default(string))
{
    Console.WriteLine($"First country with 'few clouds' description: {country_few_clouds.Country}, {country_few_clouds.Name}");
} else
{
    Console.WriteLine("No countries with 'few_clouds' description");
}

// ОТПРАВЛЕНИЕ ЗАПРОСА В ИНТЕРНЕТ
static async Task<Weather?> GetWeather(HttpClient client, string key, double lat, double lon)
{
    // Отправляем запрос в интернет - передаем долготу, широту и ключ от API
    string? result = await client.GetStringAsync($"https://api.openweathermap.org/data/2.5/weather?lat={lat}&lon={lon}&appid={key}");
    if (result is null) return null;    // Если данные не пришли (ошибка сети) - возвращаем null

    // Иначе данные пришли, и их нужно спарсить
    JObject parsed_json = JObject.Parse(result);    // Преобразуем строку в JSON
    // Если оказались в море (нет названия страны/города) - возвращаем null
    if ((parsed_json["sys"]["country"] is null) || ((string)parsed_json["name"] == "")) return null;

    // Наконец, если оказались в каком-то городе, то возвращаем значение погоды
    return new Weather
    {
        Country = (string)parsed_json["sys"]["country"],
        Name = (string)parsed_json["name"],
        Temp = Math.Round((double)parsed_json["main"]["temp"] - 273.15, 2),     // -273.15 для перевода из кельвинов в цельсии
        Description = (string)parsed_json["weather"][0]["description"]
    };
}

// Структура данных о погоде
struct Weather
{
    public string Country { get; set; }     // Страна измерения
    public string Name { get; set; }        // Город измерения
    public double Temp {  get; set; }       // Температура
    public string Description { get; set; } // Ясно/облачно/дождь
}