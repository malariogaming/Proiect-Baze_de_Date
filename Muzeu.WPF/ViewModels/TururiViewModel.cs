using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>Ecranul administratorului: programează, modifică și anulează tururi.</summary>
    public class TururiViewModel : ListaTururiViewModel
    {
        public TururiViewModel() : base(null)
        {
            AdaugaCommand = new RelayCommand(Adauga);
            ModificaCommand = new RelayCommand(Modifica, EsteViitor);
            AnuleazaCommand = new RelayCommand(Anuleaza, EsteViitor);
        }

        public RelayCommand AdaugaCommand { get; }
        public RelayCommand ModificaCommand { get; }
        public RelayCommand AnuleazaCommand { get; }

        private bool EsteViitor()
        {
            return Selectat != null && !Selectat.AAvutLoc;
        }

        private void Adauga()
        {
            Ui.Incearca(() =>
            {
                if (Ui.DeschideFormular(new TurEditViewModel()))
                    Incarca();
            });
        }

        private void Modifica()
        {
            Ui.Incearca(() =>
            {
                if (Ui.DeschideFormular(new TurEditViewModel(Selectat.IdTur)))
                    Incarca();
            });
        }

        private void Anuleaza()
        {
            var formular = new TurAnuleazaViewModel(Selectat);
            if (!Ui.DeschideFormular(formular))
                return;

            Incarca();
            Ui.Informeaza($"Turul a fost anulat. Rezervări anulate: {formular.RezervariAnulate}.");
        }
    }
}
