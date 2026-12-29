using System.Windows;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF
{
    /// <summary>O singură fereastră pentru toate formularele din aplicație.</summary>
    public partial class FormularWindow : Window
    {
        public FormularWindow(FormularViewModel formular)
        {
            InitializeComponent();
            DataContext = formular;
            formular.Salvat += (s, e) => DialogResult = true;   // închide fereastra
        }
    }
}
