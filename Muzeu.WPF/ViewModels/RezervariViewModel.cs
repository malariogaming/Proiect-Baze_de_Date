using System;
using Muzeu.Backend;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>
    /// Ecranul personalului. Drumul unei rezervări:
    /// Rezervata -> Confirmata (a plătit) -> Efectuata (a venit), sau Anulata.
    /// </summary>
    public class RezervariViewModel : ListaViziteViewModel
    {
        public RezervariViewModel() : base(null)
        {
            ConfirmaCommand = new RelayCommand(Confirma,
                () => EsteDeschisa && Selectata.Status == StatusuriVizita.Rezervata && Selectata.DataVizita > DateTime.Now);
            EfectuataCommand = new RelayCommand(MarcheazaEfectuata,
                () => EsteDeschisa && Selectata.DataVizita.Date <= DateTime.Today);
        }

        public RelayCommand ConfirmaCommand { get; }
        public RelayCommand EfectuataCommand { get; }

        private void Confirma()
        {
            if (!Ui.Confirma($"Confirmi că s-au plătit {Selectata.Total:N2} lei pentru rezervarea lui {Selectata.Vizitator}?"))
                return;

            if (Ui.Incearca(() => Service.Confirma(Selectata.IdVizita)))
                Incarca();
        }

        private void MarcheazaEfectuata()
        {
            if (!Ui.Confirma($"{Selectata.Vizitator} a venit la muzeu? Vizita devine efectuată și nu mai poate fi schimbată."))
                return;

            if (Ui.Incearca(() => Service.MarcheazaEfectuata(Selectata.IdVizita)))
                Incarca();
        }
    }
}
