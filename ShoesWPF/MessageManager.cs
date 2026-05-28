using Mysqlx;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows;

namespace ShoesWPF
{
    public static class MessageManager
    {
        public static void Error(string description)
        {
            MessageBox.Show(description, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public static void Success(string description)
        {
            MessageBox.Show(description, "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        public static void Warning(string description)
        {
            MessageBox.Show(description, "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
