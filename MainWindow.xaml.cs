using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp4
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void GetData(object sender, RoutedEventArgs e)
        {
            SurnameTextBox.Background = Brushes.White;
            NameTextBox.Background = Brushes.White;
            PatronymTextBox.Background = Brushes.White;
            InnTextBox.Background = Brushes.White;
            EmailTextBox.Background = Brushes.White;
            string fullName = await ServerRequest.GetRequest("fullName");
            string inn = GetDataFromJSON(await ServerRequest.GetRequest("inn"));
            string email = GetDataFromJSON(await ServerRequest.GetRequest("email"));
            string[] fullNameArr = GetDataFromJSON(fullName).Split(' ');
            SurnameTextBox.Text = fullNameArr[0];
            NameTextBox.Text = fullNameArr[1];
            PatronymTextBox.Text = fullNameArr[2];
            InnTextBox.Text = inn;
            EmailTextBox.Text = email;
        }

        private string GetDataFromJSON(string data)
        {
            return data
                .Substring(data.IndexOf(":") + 2)
                .Replace("\"", "")
                .Replace("}", "");
        }

        private void CheckData(object sender, RoutedEventArgs e)
        {
            if(SurnameTextBox.Text.Equals(""))
            {
                MessageBox.Show("Пожалуйста, запросите данные с сервера!");
            }
            else
            {
                string fullNamePattern = @"^[А-ЯЁ][а-яё]{1,49}$";
                string innPattern = @"^\d{10}$|^d{12}$";
                string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
                CheckPatternRegex(fullNamePattern, SurnameTextBox);
                CheckPatternRegex(fullNamePattern, NameTextBox);
                CheckPatternRegex(fullNamePattern, PatronymTextBox);
                CheckPatternRegex(innPattern, InnTextBox);
                CheckPatternRegex(emailPattern, EmailTextBox);

                WordWriter.WriteToWord(
                    "C:\\Users\\Виталий\\source\\repos\\WpfApp4\\ТестКейс.docx",
                    1, 
                    1,
                    SurnameTextBox.Text);
            }
            
        }

        private void CheckPatternRegex(string fullNamePattern, TextBox ChosenTextBox)
        {
            if (!Regex.IsMatch(ChosenTextBox.Text, fullNamePattern))
            {
                ChosenTextBox.Background = Brushes.Red;
            }
            else ChosenTextBox.Background = Brushes.Green;
        }
    }
}
