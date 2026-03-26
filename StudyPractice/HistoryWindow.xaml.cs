using StudyPractice.Context;
using StudyPractice.Models;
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
using System.Windows.Shapes;
using Microsoft.EntityFrameworkCore;

namespace StudyPractice
{
    public partial class HistoryWindow : Window
    {
        public HistoryWindow() => InitializeComponent();

        public HistoryWindow(Partner partner)
        {
            InitializeComponent();
            SaleListBox.ItemsSource = Helper.Database.Sales
                .Include(x => x.Products)
                .Where(x => x.Partnerid == partner.Partnerid)
                .ToList();
        }


        private void Button_OnClick_Back(object sender, RoutedEventArgs e) => Close();
    }
}
