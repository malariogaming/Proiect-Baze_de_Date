using System;
using System.ComponentModel;
using System.Windows;
using Muzeu.WPF.ViewModels;

namespace Muzeu.WPF
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel _vm = new LoginViewModel();

        public LoginWindow()
        {
            InitializeComponent();
            DataContext = _vm;

            _vm.Autentificat += Vm_Autentificat;
            _vm.PropertyChanged += Vm_PropertyChanged;
            Loaded += (s, e) => _vm.Porneste();
        }

        private void Parola_Changed(object sender, RoutedEventArgs e)
        {
            _vm.Parola = pwdParola.Password;
        }

        private void Confirmare_Changed(object sender, RoutedEventArgs e)
        {
            _vm.ConfirmareParola = pwdConfirmare.Password;
        }

        private void Vm_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            // la trecerea între login și înregistrare, parolele se scriu din nou
            if (e.PropertyName == nameof(LoginViewModel.Mod))
            {
                pwdParola.Clear();
                pwdConfirmare.Clear();
            }
        }

        private void Vm_Autentificat(object sender, EventArgs e)
        {
            new MainWindow().Show();
            Close();
        }
    }
}
