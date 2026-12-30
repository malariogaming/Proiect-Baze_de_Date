using System.Collections.Generic;
using System.Linq;
using Muzeu.Backend;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Exceptions;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>Cont nou pentru personal. Vizitatorii își fac singuri cont, din ecranul de login.</summary>
    public class ContNouViewModel : FormularParolaViewModel
    {
        private const int FaraAngajat = 0;

        private readonly AngajatService _service = new AngajatService();
        private readonly List<AngajatDto> _angajati;

        private int _idAngajat;
        private string _rol;

        public ContNouViewModel(int idAngajat = FaraAngajat)
        {
            _angajati = _service.GetAngajati();

            Angajati = new List<ItemLista> { new ItemLista { Id = FaraAngajat, Denumire = "Fără angajat" } };
            Angajati.AddRange(_service.GetAngajatiFaraCont());

            IdAngajat = idAngajat;
        }

        public override string TitluFormular => "Cont nou";
        public override string TextSalveaza => "Creează contul";

        public List<ItemLista> Angajati { get; }
        public string[] Roluri => RoluriUtilizator.Toate;
        public string NumeUtilizator { get; set; }

        public int IdAngajat
        {
            get { return _idAngajat; }
            set
            {
                if (Seteaza(ref _idAngajat, value))
                    Rol = RolPentru(_angajati.FirstOrDefault(a => a.IdAngajat == value)?.Functie);
            }
        }

        public string Rol
        {
            get { return _rol; }
            set { Seteaza(ref _rol, value); }
        }

        protected override void Salveaza()
        {
            VerificaParolele();

            // „Tururile mele” caută tururile după angajatul legat de cont
            if (Rol == RoluriUtilizator.Ghid && IdAngajat == FaraAngajat)
                throw new MuzeuException("Un cont de ghid trebuie legat de un angajat, ca să își poată vedea tururile.");

            _service.CreeazaCont(NumeUtilizator, Parola, Rol, IdAngajat == FaraAngajat ? (int?)null : IdAngajat);
        }

        /// <summary>Propune rolul după funcție. Restauratorul nu are un rol al lui, deci se alege manual.</summary>
        private static string RolPentru(string functie)
        {
            if (functie == FunctiiAngajat.Administrator)
                return RoluriUtilizator.Admin;

            return RoluriUtilizator.Toate.FirstOrDefault(r => r == functie);
        }
    }
}
