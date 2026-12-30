using Muzeu.Backend;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Exceptions;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    public class ContRolViewModel : FormularViewModel
    {
        private readonly UtilizatorDto _cont;

        public ContRolViewModel(UtilizatorDto cont)
        {
            _cont = cont;
            Rol = cont.Rol;
        }

        public override string TitluFormular => "Schimbă rolul";
        public string Explicatie => $"Contul „{_cont.NumeUtilizator}”. Noul rol se aplică la următorul login.";

        public string[] Roluri => RoluriUtilizator.Toate;
        public string Rol { get; set; }

        protected override void Salveaza()
        {
            if (Rol == RoluriUtilizator.Ghid && !_cont.IdAngajat.HasValue)
                throw new MuzeuException("Contul nu este legat de un angajat, deci nu poate fi cont de ghid.");

            new AngajatService().SchimbaRol(_cont.IdUtilizator, Rol);
        }
    }
}
