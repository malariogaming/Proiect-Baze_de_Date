using System;

namespace Muzeu.WPF.Infrastructura
{
    /// <summary>
    /// Baza formularelor (adăugare, modificare etc.), afișate în FormularWindow.
    /// Dacă salvarea reușește, fereastra se închide; altfel rămâne deschisă, cu datele completate.
    /// </summary>
    public abstract class FormularViewModel : ViewModelBase
    {
        protected FormularViewModel()
        {
            SalveazaCommand = new RelayCommand(() =>
            {
                if (Ui.Incearca(Salveaza))
                    Salvat?.Invoke(this, EventArgs.Empty);
            });
        }

        public event EventHandler Salvat;

        public RelayCommand SalveazaCommand { get; }
        public abstract string TitluFormular { get; }
        public virtual string TextSalveaza => "Salvează";

        protected abstract void Salveaza();
    }
}
