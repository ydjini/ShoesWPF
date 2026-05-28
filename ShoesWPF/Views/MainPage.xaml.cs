using System;
using System.Collections.Generic;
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
using ShoesWPF.Models;

namespace ShoesWPF.Views
{
    public partial class MainPage : Page
    {
        private DatabaseContext db = Manager.MyDbContext;
        public MainPage()
        {
            InitializeComponent();
            User? currentUser = Manager.CurrentUser;
            if (currentUser != null)
            {
                currentUserInfo.Text = $"{currentUser.FIO.ToString()} ({currentUser.Role.Name.ToString()})";
            }
            Manager.MainPageFrame = userFrame;
            Manager.MainPageFrame.Navigate(new ProductPage());
        }

        private void toProducts_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainPageFrame.Navigate(new ProductPage());
        }

        private void toOrders_Click(object sender, RoutedEventArgs e)
        {

        }

        private void toLogin_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainWindowFrame.Navigate(new LoginPage(db));
        }
    }
}
