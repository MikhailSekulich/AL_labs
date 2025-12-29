using Newtonsoft.Json;

SomeProcessor sm_txt = new(new TxtLogger("C:\\Users\\User\\Documents\\МГТУ им Баумана\\семестр 3\\алгоритмические языки\\Лабораторная работа 13\\Задание 2"));
await sm_txt.DoSmt();
await sm_txt.DoSmt();
await sm_txt.DoSmt();
await sm_txt.DoSmt();

Console.WriteLine("\t\t\tSTRINGS:");
foreach (LogEntity log in sm_txt.GetLogs())
{
    Console.WriteLine(log.Message + "\n");
}

SomeProcessor sm_json = new(new JsonLogger("C:\\Users\\User\\Documents\\МГТУ им Баумана\\семестр 3\\алгоритмические языки\\Лабораторная работа 13\\Задание 2"));
await sm_json.DoSmt();
await sm_json.DoSmt();
await sm_json.DoSmt();
await sm_json.DoSmt();

Console.WriteLine("\t\t\tJSON:");
foreach (LogEntity log in sm_json.GetLogs())
{
    Console.WriteLine(log.Message + "\n");
}



public class SomeProcessor
{
    private readonly string _token = File.ReadAllText("C:\\Users\\User\\Documents\\МГТУ им Баумана\\семестр 3\\алгоритмические языки\\Лабораторная работа 13\\Задание 2\\API_token.txt");
    IRepository<LogEntity> _logger;
    public SomeProcessor(IRepository<LogEntity> logger)
    {
        _logger = logger;
    }
    public async Task DoSmt()
    {
        try
        {
            using (HttpClient client = new HttpClient())
            {
                string result = await client.GetStringAsync($"https://api.openweathermap.org/data/2.5/weather?lat=52.58&lon=82.54&appid={_token}&lang=ru&units=metric");
                _logger.SaveLogEntity(new LogEntity() { Message = result });
            }
        }
        catch (Exception ex)
        {
            _logger.SaveLogEntity(new LogEntity() { Message = "Exception: " + ex.Message });
        }
        finally
        {
            Thread.Sleep(1000);
        }
    }
    public IEnumerable<LogEntity> GetLogs()
    {
        return _logger.GetAllLogs();
    }
}

public class LogEntity
{
    public string Message { get; set; } = string.Empty;
}

public interface IRepository<T>
    where T : class
{
    void SaveLogEntity(T ent);
    IEnumerable<T> GetAllLogs();
}

class TxtLogger : IRepository<LogEntity>
{
    private readonly string _directory_path;
    public TxtLogger(string directory_path)
    {
        _directory_path = directory_path + "\\logs_txt";
        if (!Directory.Exists(_directory_path)) Directory.CreateDirectory(_directory_path);
    }

    public void SaveLogEntity(LogEntity ent)
    {
        string log_file_path = _directory_path + "\\log_" + DateTime.Now.ToString("HH-mm-ss_dd-MM-yyyy") + ".txt";
        File.WriteAllText(log_file_path, ent.Message);
    }

    IEnumerable<LogEntity> IRepository<LogEntity>.GetAllLogs()
    {
        List<LogEntity> logs = new List<LogEntity>();
        foreach (string file in Directory.GetFiles(_directory_path))
        {
            logs.Add(new LogEntity() { Message = File.ReadAllText(file) });
        }
        return logs;
    }
}

class JsonLogger : IRepository<LogEntity>
{
    private readonly string _directory_path;
    public JsonLogger(string directory_path)
    {
        _directory_path = directory_path + "\\logs_json";
        if (!Directory.Exists(_directory_path)) Directory.CreateDirectory(_directory_path);
    }

    public void SaveLogEntity(LogEntity ent)
    {
        var deserialized = JsonConvert.DeserializeObject(ent.Message);
        string log_file_path = _directory_path + "\\log_" + DateTime.Now.ToString("HH-mm-ss_dd-MM-yyyy") + ".json";
        File.WriteAllText(log_file_path, JsonConvert.SerializeObject(deserialized, Newtonsoft.Json.Formatting.Indented));
    }

    IEnumerable<LogEntity> IRepository<LogEntity>.GetAllLogs()
    {
        List<LogEntity> logs = new List<LogEntity>();
        foreach (string file in Directory.GetFiles(_directory_path))
        {
            logs.Add(new LogEntity() { Message = File.ReadAllText(file)});
        }
        return logs;
    }
}