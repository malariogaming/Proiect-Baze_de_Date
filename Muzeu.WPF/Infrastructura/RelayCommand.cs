using System;
using System.Windows.Input;

namespace Muzeu.WPF.Infrastructura
{
    /// <summary>Leagă un buton din XAML de o metodă din ViewModel.</summary>
    public class RelayCommand : ICommand
    {
        private readonly Action _executa;
        private readonly Func<bool> _poateExecuta;

        public RelayCommand(Action executa, Func<bool> poateExecuta = null)
        {
            _executa = executa ?? throw new ArgumentNullException(nameof(executa));
            _poateExecuta = poateExecuta;
        }

        // WPF verifică din nou dacă butonul e activ după fiecare acțiune a utilizatorului
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter)
        {
            return _poateExecuta == null || _poateExecuta();
        }

        public void Execute(object parameter)
        {
            _executa();
        }
    }
}
