using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace WPF
{
    public partial class Login : Window
    {
        static HubConnection client;
        public Login()
        {
            InitializeComponent();
            client = new HubConnectionBuilder()
                        .WithUrl("https://localhost:7205/game")
                        .WithAutomaticReconnect()
                        .Build();
        }

        private async void Entrance(object sender, RoutedEventArgs e)
        {
            bool answer = await client.InvokeAsync<bool>("Registration", NamePlayer);
            if (answer)
            {
                MainWindow mainWindow = new MainWindow(client);
                mainWindow.Show();
                Close();
            }
        }
    }
}
