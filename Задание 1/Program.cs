FileWatcher watcher1 = new FileWatcher("1");
FileWatcher watcher2 = new FileWatcher("2");
FileWatcher watcher3 = new FileWatcher("3");
DirectoryWatcher dw = new DirectoryWatcher("C:\\Users\\User\\Pictures\\Сканы\\Домашнее задание МОИ 07.05.2025");
dw.RegisterObserver(watcher1);
dw.RegisterObserver(watcher2);
dw.RegisterObserver(watcher3);
while (true)
{
    dw.UpdateInfo();
    Thread.Sleep(1000);
}

interface IObserver
{
    void Update(Object ob);
}

interface IObservable
{
    void RegisterObserver(IObserver o);
    void RemoveObserver(IObserver o);
    void NotifyObservers(Object ob);
}

class DirectoryWatcher : IObservable
{
    private readonly string _path;
    private Dictionary<string, DateTime> files_access_time;
    private List<IObserver> observers;

    public DirectoryWatcher(string path)
    {
        observers = new List<IObserver>();
        _path = path;
        files_access_time = new Dictionary<string, DateTime>();
        foreach (string file_path in Directory.GetFiles(_path))
        {
            files_access_time.Add(file_path, File.GetLastAccessTime(file_path));
        }
    }

    public void RegisterObserver(IObserver o)
    {
        observers.Add(o);
    }
    public void RemoveObserver(IObserver o)
    {
        observers.Remove(o);
    }
    public void NotifyObservers(Object ob)
    {
        foreach (IObserver o in observers)
        {
            // Передать состояние папки
            o.Update(ob);
        }
    }
    public void UpdateInfo()
    {
        foreach (string file_path in Directory.GetFiles(_path))
        {
            if (!files_access_time.ContainsKey(file_path))
            {
                NotifyObservers("Добавлен файл " + file_path);
                files_access_time.Add(file_path, File.GetLastAccessTime(file_path));
            }
            else
            {
                if (files_access_time[file_path] != File.GetLastAccessTime(file_path))
                {
                    NotifyObservers("Потрогали файл " + file_path);
                }
                files_access_time[file_path] = File.GetLastAccessTime(file_path);
            }
        }
    }
}

class FileWatcher : IObserver
{
    private readonly string _name;
    public FileWatcher(string name)
    {
        _name = name;
    }

    public void Update(Object ob)
    {
        Console.WriteLine("Наблюдатель " + _name + ": " + ob.ToString());
    }
}