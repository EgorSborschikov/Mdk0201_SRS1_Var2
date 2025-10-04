using Mdk0201_SRS1_Var2.Repositories;
using Mdk0201_SRS1_Var2.Services;
using Mdk0201_SRS1_Var2.Utils;
using Mdk0201_SRS1_Var2.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Mdk0201_SRS1_Var2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }

        private void Icon_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is Models.Icon icon)
            {
                var viewModel = (MainViewModel)DataContext;
                if (viewModel.SelectedEnemy != null)
                {
                    viewModel.SelectedEnemy.IconPath = icon.ImagePath;
                }
            }
        }
    }
}
