using Muzeu.Backend.DTOs;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>Administratorul setează o parolă nouă pentru un cont.</summary>
    public class ContParolaViewModel : FormularParolaViewModel
    {
        private readonly UtilizatorDto _cont;

        public ContParolaViewModel(UtilizatorDto cont)
        {
            _cont = cont;
        }

        public override string TitluFormular => "Resetează parola";
        public string Explicatie => $"Contul „{_cont.NumeUtilizator}”. Parola veche nu va mai funcționa.";

        protected override void Salveaza()
        {
            VerificaParolele();
            new AngajatService().ReseteazaParola(_cont.IdUtilizator, Parola);
        }
    }
}
