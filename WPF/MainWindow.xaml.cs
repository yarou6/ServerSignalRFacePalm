using Microsoft.AspNetCore.SignalR.Client;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WPF.Model;

namespace WPF
{
    public partial class MainWindow : Window
    {
        static HubConnection client;
        static Room currentRoom;
        static int status = 0;
        static string currentName;
        public MainWindow(HubConnection client)
        {
            InitializeComponent();
            MainWindow.client = client;
        }




    }
}