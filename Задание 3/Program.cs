using System.Numerics;

// Спрашиваем у пользователя курс валют
Console.Write("USD 1 = EUR ");
double usd_to_eur = Convert.ToDouble(Console.ReadLine());
Console.Write("USD 1 = RUB ");
double usd_to_rub = Convert.ToDouble(Console.ReadLine());

// Устанавливаем внутри каждого класса курсы валют (они будут одинаковыми для всех экземпляров одного класса)
CurrencyUSD.USD_EUR = usd_to_eur;
CurrencyUSD.USD_RUB = usd_to_rub;
CurrencyEUR.EUR_USD = 1.0 / usd_to_eur;
CurrencyEUR.EUR_RUB = usd_to_rub / usd_to_eur;
CurrencyRUB.RUB_USD = 1.0 / usd_to_rub;
CurrencyRUB.RUB_EUR = usd_to_eur / usd_to_rub;

// Создаем себе 100 долларов из воздуха
CurrencyUSD my_usd = new CurrencyUSD(100);

// Выводим на экран сумму в долларах, евро, рублях, и в евро по схеме доллары->евро->рубли
my_usd.Print();
((CurrencyEUR)my_usd).Print();
((CurrencyRUB)my_usd).Print();
((CurrencyEUR)((CurrencyRUB)my_usd)).Print();

// Базовый класс валюты
class Currency
{
    // Value свой у каждого экземпляра, поэтому это свойство без слова static, но оно публичное, чтобы можно было изменять сумму на счету
    public double Value { get; set; }
    public Currency(double Value)
    {
        this.Value = Value;
    }
}

// Класс долларов
class CurrencyUSD : Currency
{
    // Свойства для курсов валют. Так как они определены как static, то у всех долларов мира одинаковый курс перевода в другие валюты
    public static double USD_EUR { get; set; }
    public static double USD_RUB { get; set; }
    // С помощью base вызываем конструктор класса Currency
    public CurrencyUSD(double Value) : base(Value) {}
    // Для вывода суммы на экран
    public void Print() { Console.WriteLine("You've got {0} USD", Value); }

    // Операторы преобразования типов (явные)
    public static explicit operator CurrencyEUR(CurrencyUSD usd)
    {
        // С помощью USD_EUR переводим имеющиеся доллары в евро и оборачиваем все в класс новой валюты (евро)
        return new CurrencyEUR(usd.Value * USD_EUR);
    }
    // Аналогично с рублями
    public static explicit operator CurrencyRUB(CurrencyUSD usd)
    {
        return new CurrencyRUB(usd.Value * USD_RUB);
    }
}
// С евро и рублями та же история
class CurrencyEUR : Currency
{
    public static double EUR_USD { get; set; }
    public static double EUR_RUB { get; set; }
    public CurrencyEUR(double Value) : base(Value) { }
    public void Print() { Console.WriteLine("You've got {0} EUR", Value); }

    public static explicit operator CurrencyUSD(CurrencyEUR eur)
    {
        return new CurrencyUSD(eur.Value * EUR_USD);
    }
    public static explicit operator CurrencyRUB(CurrencyEUR eur)
    {
        return new CurrencyRUB(eur.Value * EUR_RUB);
    }
}
class CurrencyRUB : Currency
{
    public static double RUB_USD { get; set; }
    public static double RUB_EUR { get; set; }
    public CurrencyRUB(double Value) : base(Value) { }
    public void Print() { Console.WriteLine("You've got {0} RUB", Value); }

    public static explicit operator CurrencyUSD(CurrencyRUB rub)
    {
        return new CurrencyUSD(rub.Value * RUB_USD);
    }
    public static explicit operator CurrencyEUR(CurrencyRUB rub)
    {
        return new CurrencyEUR(rub.Value * RUB_EUR);
    }
}