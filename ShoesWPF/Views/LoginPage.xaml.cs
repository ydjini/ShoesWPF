using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;

namespace ShoesWPF.Views
{
    public partial class LoginPage : Page
    {
        private DatabaseContext _db;
        public LoginPage(DatabaseContext db)
        {
            _db = db;
            InitializeComponent();
        }
        private void login_Click(object sender, RoutedEventArgs e)
        {
            Manager.CurrentUser = _db.Users
                .Include(u => u.Role)
                .Where(u => u.Email == loginBox.Text && u.Password == passwordBox.Password)
                .FirstOrDefault();

            if (Manager.CurrentUser != null)
            {
                Manager.MainWindowFrame?.Navigate(new MainPage());
            }
            else { MessageManager.Error("Неверный логин или пароль"); }
        }

        private void loginAsGuest_Click(object sender, RoutedEventArgs e)
        {
            Manager.CurrentUser = null;
            Manager.MainWindowFrame?.Navigate(new MainPage());
        }
    }
}
