using Newtonsoft.Json.Linq;
using Server.Models;
using System.Net;
using System.Net.Sockets;
using System.Text;

const string token_file = "C:\\Users\\User\\Documents\\МГТУ им Баумана\\семестр 3\\алгоритмические языки\\Лабораторная работа 11\\Server\\API_token.txt";
string token = File.ReadAllText(token_file);

Random rand = new Random();

const string IP = "127.0.0.1";
const int port = 2412;

TcpListener listener = new TcpListener(IPAddress.Parse(IP), port);
listener.Start();
Console.WriteLine("Сервер запущен");

while (true)
{
    using (TcpClient client = listener.AcceptTcpClient())
    {
        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[1024];
        int bytes_read = stream.Read(buffer, 0, buffer.Length);
        string client_message = Encoding.UTF8.GetString(buffer, 0, bytes_read);

        Console.WriteLine("Получено сообщение: " + client_message);

        if (client_message == "exit") break;

        using (TickersContext db = new TickersContext())
        {
            Ticker? got_ticker = db.Tickers.Find(client_message);
            if (got_ticker is null)
            {
                Console.WriteLine("Тикер не найден");
                byte[] error_message = Encoding.UTF8.GetBytes("Тикер не найден");
                stream.Write(error_message, 0, error_message.Length);
            }
            else
            {
                Price? last_price = db.Prices.Where(p => p.TickerId == client_message).OrderByDescending(p => p.PriceDate).FirstOrDefault();
                if (last_price is null)
                {
                    DateOnly yesterday_DateOnly = DateOnly.FromDateTime(DateTime.Now.AddDays(-3));
                    string yesterday_string = DateTime.Now.AddDays(-3).ToString("yyyy-MM-dd");
                    double price = 0;
                    using (HttpClient http_client = new HttpClient())
                    {
                        try
                        {
                            string result = await http_client.GetStringAsync($"https://api.marketdata.app/v1/stocks/candles/D/{client_message}/?from={yesterday_string}&to={yesterday_string}&token={token}");
                            JObject parsed_json = JObject.Parse(result);
                            if (parsed_json["l"] is null || parsed_json["h"] is null) return;
                            price = (Convert.ToDouble(parsed_json["l"][0]) + Convert.ToDouble(parsed_json["h"][0])) / 2;
                        }
                        catch (Exception ex) 
                        {
                            price = rand.NextDouble() * 100;
                        }
                    }
                    Price new_price = new Price { TickerId = client_message, Price1 = price, PriceDate = yesterday_DateOnly, Ticker = got_ticker };
                    db.Prices.Add(new_price);
                    db.SaveChanges();

                    Console.WriteLine($"Последняя цена на тикер {client_message} из сети: {price}");
                    byte[] network_message = Encoding.UTF8.GetBytes($"Последняя цена на тикер {client_message} из сети: {price}");
                    stream.Write(network_message, 0, network_message.Length);
                }
                else
                {
                    Console.WriteLine($"Последняя цена на тикер {client_message} из БД: {last_price.Price1}");
                    byte[] db_message = Encoding.UTF8.GetBytes($"Последняя цена на тикер {client_message} из БД: {last_price.Price1}");
                    stream.Write(db_message, 0, db_message.Length);
                }
            }

        }
    }
}

Console.WriteLine("Останавливаю сервер");
listener.Stop();

/*
using Server.Models;

const string tickers_file = "C:\\Users\\User\\Documents\\МГТУ им Баумана\\семестр 3\\алгоритмические языки\\Лабораторная работа 11\\Server\\tickers.txt";
using (TickersContext db = new TickersContext())
{
    foreach (string ticker in File.ReadAllLines(tickers_file))
    {
        db.Tickers.Add(new Ticker { TickerId = ticker });
    }
    db.SaveChanges();
}
*/
