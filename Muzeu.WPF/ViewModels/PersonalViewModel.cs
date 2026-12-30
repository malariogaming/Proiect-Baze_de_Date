using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>Pagina „Angajați și conturi”: două file, fiecare cu ViewModel-ul ei.</summary>
    public class PersonalViewModel : ViewModelBase
    {
        private int _fila;

        public AngajatiViewModel Angajati { get; } = new AngajatiViewModel();
        public ConturiViewModel Conturi { get; } = new ConturiViewModel();

        public int Fila
        {
            get { return _fila; }
            set
            {
                if (!Seteaza(ref _fila, value))
                    return;

                // o modificare dintr-o filă se poate vedea și în cealaltă (ex. un cont nou)
                if (value == 0) Angajati.Incarca();
                else Conturi.Incarca();
            }
        }
    }
}
