using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows.Controls;
using ShoesWPF.Models;

namespace ShoesWPF
{
    public static class Manager
    {
        public static Frame? MainWindowFrame { get; set; }
        public static Frame? MainPageFrame { get; set; }
        public static DatabaseContext MyDbContext { get; set; } = new();
        public static User? CurrentUser { get; set; }
    }
}
