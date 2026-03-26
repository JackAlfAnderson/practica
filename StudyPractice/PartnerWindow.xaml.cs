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

namespace StudyPractice
{
    public partial class PartnerWindow : Window
    {
        private Partner _partner;

        public PartnerWindow()
        {
            InitializeComponent();
            _partner = new Partner();
            TypeComboBox.ItemsSource = Helper.Database.Partnertypes.ToList();
            PartnerPanel.DataContext = _partner;
        }

        public PartnerWindow(Partner partner)
        {
            InitializeComponent();
            _partner = partner;
            TypeComboBox.ItemsSource = Helper.Database.Partnertypes.ToList();
            PartnerPanel.DataContext = _partner;
        }


        private void Button_OnClick_Back(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }

        private void Button_OnClick_Save(object sender, RoutedEventArgs e)
        {
            if (_partner.Partnerid == 0)
            {
                Helper.Database.Partners.Add(_partner);
            }
            else
            {
                Helper.Database.Partners.Update(_partner);
            }
            Helper.Database.SaveChanges();

            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }
    }
}
