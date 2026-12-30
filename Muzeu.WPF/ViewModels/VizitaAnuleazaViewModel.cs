using Muzeu.Backend.DTOs;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    public class VizitaAnuleazaViewModel : FormularViewModel
    {
        private readonly VizitaDto _vizita;

        public VizitaAnuleazaViewModel(VizitaDto vizita)
        {
            _vizita = vizita;
        }

        public override string TitluFormular => "Anulează rezervarea";
        public override string TextSalveaza => "Anulează rezervarea";

        public string Explicatie =>
            $"{_vizita.Vizitator}, {_vizita.DataVizita:dd.MM.yyyy HH:mm}. Bilete: {_vizita.NrBilete}, " +
            $"în valoare de {_vizita.Total:N2} lei." +
            (_vizita.IdTur.HasValue ? " Locurile la tur se eliberează." : "");

        public string Motiv { get; set; }

        protected override void Salveaza()
        {
            new VanzareService().Anuleaza(_vizita.IdVizita, Motiv);
        }
    }
}
