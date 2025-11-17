using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Newtonsoft.Json.Linq;

namespace Задание_1
{
    public partial class Form1 : Form
    {
        private const string ticker_file = "C:\\Users\\User\\Documents\\МГТУ им Баумана\\семестр 3\\алгоритмические языки\\Лабораторная работа 10\\Задание 1\\tickers.txt";
        private const string token_file = "C:\\Users\\User\\Documents\\МГТУ им Баумана\\семестр 3\\алгоритмические языки\\Лабораторная работа 10\\Задание 1\\API_token.txt";
        private string token = File.ReadAllText(token_file);

        private SqlConnection conn = null;

        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {

            ShowStateLabel.Text = "Выберите актив, даты и сравните стоимость";
            dateTimePicker1.Value = DateTime.Now.AddDays(-1);
            dateTimePicker2.Value = DateTime.Now;

            conn = new SqlConnection(ConfigurationManager.ConnectionStrings["Database1"].ConnectionString);
            conn.Open();
            if (conn.State != ConnectionState.Open)
            {
                MessageBox.Show("Не удалось подключиться к базе данных.");
                throw new Exception("No connection to DB.");
            }

            SqlDataReader data_reader = null;
            try
            {
                SqlCommand select_command = new SqlCommand(
                    "SELECT ticker FROM Tickers",
                    conn
                );
                data_reader = select_command.ExecuteReader();
                while (data_reader.Read())
                {
                    TickersListBox.Items.Add(data_reader["ticker"]);
                }
                TickersListBox.SetSelected(0, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (data_reader != null && !data_reader.IsClosed)
                {
                    data_reader.Close();
                }
            }

            /*
            SqlCommand insert_command = new SqlCommand(
                "INSERT INTO Tickers (ticker) VALUES (@ticker)",
                conn
            );
            insert_command.Parameters.AddWithValue("ticker", "");
            foreach (string ticker in File.ReadAllLines(ticker_file))
            {
                insert_command.Parameters["ticker"].Value = ticker;
                insert_command.ExecuteNonQuery();
            }
            */
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (conn.State != ConnectionState.Closed) conn.Close();
            Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void TickersListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowStateLabel.Text = TickersListBox.SelectedItem.ToString() + "\nВыберите даты и сравните стоимость актива";
        }

        private async void CheckPriceButton_Click(object sender, EventArgs e)
        {

            string date_min = (dateTimePicker1.Value > dateTimePicker2.Value ? dateTimePicker2.Value : dateTimePicker1.Value).ToString("yyyy-MM-dd");
            string date_max = (dateTimePicker1.Value > dateTimePicker2.Value ? dateTimePicker1.Value : dateTimePicker2.Value).ToString("yyyy-MM-dd");
            string ticker = TickersListBox.SelectedItem.ToString();

            try
            {
                SqlCommand select_price1 = new SqlCommand(
                    $"SELECT price FROM Prices WHERE ticker='{ticker}' AND price_date='{date_min}'",
                    conn
                );
                double price1 = Convert.ToDouble(select_price1.ExecuteScalar());
                if (price1 == 0)
                {
                    using (HttpClient client = new HttpClient())
                    {
                        string result = await client.GetStringAsync($"https://api.marketdata.app/v1/stocks/candles/D/{TickersListBox.SelectedItem.ToString()}/?from={date_min}&to={date_min}&token={token}");
                        JObject parsed_json = JObject.Parse(result);
                        if (parsed_json["l"] is null || parsed_json["h"] is null) return;
                        price1 = ( Convert.ToDouble(parsed_json["l"][0]) + Convert.ToDouble(parsed_json["h"][0]) ) / 2;
                        SqlCommand insert_new_date = new SqlCommand(
                            $"INSERT INTO Prices (ticker, price_date, price) VALUES ('{ticker}', '{date_min}', {price1.ToString().Replace(',', '.')})",
                            conn
                        );
                        insert_new_date.ExecuteNonQuery();
                    }
                }

                SqlCommand select_price2 = new SqlCommand(
                    $"SELECT price FROM Prices WHERE ticker='{ticker}' AND price_date='{date_max}' ORDER BY price_date DESC",
                    conn
                );
                double price2 = Convert.ToDouble(select_price2.ExecuteScalar());
                if (price2 == 0)
                {
                    using (HttpClient client = new HttpClient())
                    {
                        string result = await client.GetStringAsync($"https://api.marketdata.app/v1/stocks/candles/D/{ticker}/?from={date_max}&to={date_max}&token={token}");
                        JObject parsed_json = JObject.Parse(result);
                        if (parsed_json["l"] is null || parsed_json["h"] is null) return;
                        price2 = (Convert.ToDouble(parsed_json["l"][0]) + Convert.ToDouble(parsed_json["h"][0])) / 2;
                        SqlCommand insert_new_date = new SqlCommand(
                            $"INSERT INTO Prices (ticker, price_date, price) VALUES ('{ticker}', '{date_max}', {price2.ToString().Replace(',', '.')})",
                            conn
                        );
                        insert_new_date.ExecuteNonQuery();
                    }
                }

                string answer = "";
                if (price2 < price1)
                {
                    answer += "Цена снизилась на " + (price1 - price2).ToString() + "\n";
                }
                else if (price2 > price1)
                {
                    answer += "Цена повысилась на " + (price2 - price1).ToString() + "\n";
                }
                else
                {
                    answer += "Цена не изменилась\n";
                }
                answer += $"Цена от {date_min}: {price1}\nЦена от {date_max}: {price2}\n";
                ShowStateLabel.Text = answer;
                // MessageBox.Show(price1.ToString() + "\t" + price2.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
