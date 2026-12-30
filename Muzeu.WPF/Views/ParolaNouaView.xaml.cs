using System.Windows;
using System.Windows.Controls;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.Views
{
    public partial class ParolaNouaView : UserControl
    {
        public ParolaNouaView()
        {
            InitializeComponent();
        }

        // PasswordBox nu permite binding, deci parola se copiază de aici în ViewModel
        private void Parola_Changed(object sender, RoutedEventArgs e)
        {
            if (DataContext is FormularParolaViewModel vm)
                vm.Parola = pwdParola.Password;
        }

        private void Confirmare_Changed(object sender, RoutedEventArgs e)
        {
            if (DataContext is FormularParolaViewModel vm)
                vm.ConfirmareParola = pwdConfirmare.Password;
        }
    }
}
