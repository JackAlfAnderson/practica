using StudyPractice.Context;
using StudyPractice.Models;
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
using Microsoft.EntityFrameworkCore;

namespace StudyPractice
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            PartnerListBox.ItemsSource = Helper.Database.Partners
                .Include(x => x.Partnertype).ToList();
        }

        private void Button_Click_Add(object sender, RoutedEventArgs e)
        {
            PartnerWindow partnerWindow = new PartnerWindow();
            partnerWindow.Show();
            Close();
        }


        private void PartnerListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var partner = PartnerListBox.SelectedItem as Partner;
            if (partner != null)
            {
                PartnerWindow partnerWindow = new PartnerWindow(partner);
                partnerWindow.Show();
                Close();
            }
        }

        private void Button_Click_History(object sender, RoutedEventArgs e)
        {
            var partner = PartnerListBox.SelectedItem as Partner;
            if (partner != null)
            {
                HistoryWindow historyWindow = new HistoryWindow(partner);
                historyWindow.ShowDialog();
            }
        }
    }
}