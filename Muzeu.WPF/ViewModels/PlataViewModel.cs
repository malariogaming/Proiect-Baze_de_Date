using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>Plată simulată: nu cere și nu salvează date de card. La „Plătește”, rezervarea devine confirmată.</summary>
    public class PlataViewModel : FormularViewModel
    {
        private readonly int _idVizita;
        private readonly decimal _total;

        public PlataViewModel(int idVizita, decimal total)
        {
            _idVizita = idVizita;
            _total = total;
        }

        public override string TitluFormular => "Plata biletelor";
        public override string TextSalveaza => _total == 0 ? "Confirmă" : "Plătește";

        public string TextTotal => $"{_total:N2} lei";

        protected override void Salveaza()
        {
            new VanzareService().Confirma(_idVizita);
        }
    }
}
