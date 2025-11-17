using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq; // JSON


namespace Задание_2
{
    public partial class Form1 : Form
    {
        // Файлы - список городов и токен для погоды
        const string cities_file = "C:\\Users\\User\\Documents\\МГТУ им Баумана\\семестр 3\\алгоритмические языки\\Лабораторная работа 9\\Задание 2\\cities.txt";
        const string token_file = "C:\\Users\\User\\Documents\\МГТУ им Баумана\\семестр 3\\алгоритмические языки\\Лабораторная работа 9\\Задание 2\\API_token.txt";
        string token = File.ReadAllText(token_file);    // Читаем токен из файла

        // Список городов. Каждый город содержит свое название, широту и долготу
        List<City> cities = new List<City>();

        // При открытии приложения
        public Form1()
        {
            // Инициализируем все виджеты (компоненты)
            InitializeComponent();
            foreach (string city in File.ReadAllLines(cities_file)) // Перебор всех городов из файла
            {
                string[] data = city.Split('\t');   // Делим строку на название города, широту и 
                cities.Add(new City(data[0], data[1], data[2]));    // Добавляем город в список
                PlacesListBox.Items.Add(data[0]);   // Добавляем название города в список городов, где можем посмотреть погоду
            }
            // Устанавливаем первый город из списка в качестве активного на экране  
            PlacesListBox.SetSelected(0, true);
        }

        // Если нажали на кнопку (Обратить внимание - асинхронный метод!)
        private async void btnClickMe_Click(object sender, EventArgs e)
        {
            using (HttpClient client = new HttpClient()) // Открываем 
            {
                string result = string.Empty;   // Результат из сети
                int bad_response_counter = 0;   // Счетчик неуспешных запросов в сеть
                while (result == string.Empty)
                {
                    // Пробуем получить данные
                    try
                    {
                        result = await client.GetStringAsync($"https://api.openweathermap.org/data/2.5/weather?lat={cities[PlacesListBox.SelectedIndex].lat}&lon={cities[PlacesListBox.SelectedIndex].lon}&appid={token}&lang=ru&units=metric");
                    }
                    catch (Exception ex)
                    {
                        // Если ошибка - даем знать об этом пользователю
                        WeatherLabel.Text = ex.Message;
                        if (bad_response_counter++ >= 10) break;    // Для избежания бесконечных циклов
                    }
                }
                JObject parsed_json = JObject.Parse(result);    // Превращаем строчку в JSON
                // Выводим все в приложение
                WeatherLabel.Text = PlacesListBox.SelectedItem.ToString() + "\nСостояние: " + (string)parsed_json["weather"][0]["description"] + "\nТемпература: " + Math.Round((double)parsed_json["main"]["temp"], 2).ToString() + "℃\nДавление: " + Math.Round((double)parsed_json["main"]["pressure"]*0.75, 2).ToString() + " мм. рт. ст.\nВлажность: " + (string)parsed_json["main"]["humidity"] + " %";
            }}

        // Если выбрали другой город из списка
        private void PlacesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Меняем сообщение на экране
            WeatherLabel.Text = PlacesListBox.SelectedItem.ToString();
        }

        // Структура для города - три поля: название, долгота и широта
        private struct City
        {
            public string name, lat, lon;
            public City(string name, string lat, string lon)
            {
                this.name = name;
                this.lat = lat;
                this.lon = lon;
            }
        }

        // Я не знаю, откуда это, но если его убрать, то все сломается :⁠'⁠(
        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
