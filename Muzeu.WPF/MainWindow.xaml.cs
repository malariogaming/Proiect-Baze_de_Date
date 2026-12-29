using System;
using System.Windows;
using Muzeu.WPF.ViewModels;

namespace Muzeu.WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var vm = new MainViewModel();
            vm.Delogat += Vm_Delogat;
            DataContext = vm;
        }

        private void Vm_Delogat(object sender, EventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
