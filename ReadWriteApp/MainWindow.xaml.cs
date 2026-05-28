using System.Windows;
using System.Windows.Controls;

namespace ReadWriteApp.Views
{
    public partial class MainWindow : Window
    {
        public static Frame MainFrameInstance;

        public MainWindow()
        {
            InitializeComponent();

            MainFrameInstance = MainFrame;

            MainFrame.Navigate(new CatalogPage());
        }
    }
}