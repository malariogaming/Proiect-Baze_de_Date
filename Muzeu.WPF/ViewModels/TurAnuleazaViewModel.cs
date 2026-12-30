using Muzeu.Backend.DTOs;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    public class TurAnuleazaViewModel : FormularViewModel
    {
        private readonly TurDto _tur;

        public TurAnuleazaViewModel(TurDto tur)
        {
            _tur = tur;
        }

        public override string TitluFormular => "Anulează turul";
        public override string TextSalveaza => "Anulează turul";

        public string Explicatie =>
            $"„{_tur.Expozitie}”, {_tur.Interval}. Participanți înscriși: {_tur.NrParticipanti}. " +
            "Rezervările lor se anulează, iar turul dispare din listă.";

        public string Motiv { get; set; }
        public int RezervariAnulate { get; private set; }

        protected override void Salveaza()
        {
            RezervariAnulate = new TurService().AnuleazaTur(_tur.IdTur, Motiv);
        }
    }
}
