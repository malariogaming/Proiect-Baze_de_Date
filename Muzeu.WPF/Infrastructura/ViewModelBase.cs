using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Muzeu.WPF.Infrastructura
{
    /// <summary>Baza tuturor ViewModel-urilor: anunță interfața când se schimbă o proprietate.</summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string numeProprietate = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(numeProprietate));
        }

        /// <summary>Schimbă valoarea și anunță interfața, doar dacă valoarea e diferită.</summary>
        protected bool Seteaza<T>(ref T camp, T valoare, [CallerMemberName] string numeProprietate = null)
        {
            if (EqualityComparer<T>.Default.Equals(camp, valoare))
                return false;

            camp = valoare;
            OnPropertyChanged(numeProprietate);
            return true;
        }
    }
}
