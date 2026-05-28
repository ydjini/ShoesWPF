using ShoesWPF.Views;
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

namespace ShoesWPF
{
    public partial class MainWindow : Window
    {
        private DatabaseContext db = Manager.MyDbContext;
        public MainWindow()
        {
            InitializeComponent();
            db.Database.EnsureCreated();
            Manager.MainWindowFrame = mainFrame;
            LoginPage page = new(db);
            Manager.MainWindowFrame.Navigate(page);

        }
    }
}