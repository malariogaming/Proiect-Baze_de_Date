using System;
using System.Linq;
using Muzeu.Backend;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Exceptions;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    public class RestaurareFinalizeazaViewModel : FormularViewModel
    {
        private readonly ArtefactService _service = new ArtefactService();
        private readonly ArtefactDto _artefact;
        private readonly RestaurareDto _restaurare;

        public RestaurareFinalizeazaViewModel(ArtefactDto artefact)
        {
            _artefact = artefact;
            _restaurare = _service.GetRestaurari(artefact.IdArtefact).FirstOrDefault(r => r.EsteInCurs);
            if (_restaurare == null)
                throw new MuzeuException("Artefactul nu mai are o restaurare în curs.");

            DataSfarsit = DateTime.Today;
            StareNoua = StariConservare.Buna;
        }

        public override string TitluFormular => "Finalizează restaurarea";
        public override string TextSalveaza => "Finalizează";

        public string Explicatie =>
            $"„{_artefact.Denumire}”, în restaurare din {_restaurare.DataInceput:dd.MM.yyyy}. " +
            "După finalizare rămâne în depozit, de unde îl poți muta într-o expoziție.";

        public string[] Stari => StariConservare.Toate;
        public DateTime? DataSfarsit { get; set; }
        public string StareNoua { get; set; }
        public string Cost { get; set; }

        protected override void Salveaza()
        {
            if (!DataSfarsit.HasValue)
                throw new MuzeuException("Alege data de finalizare.");

            _service.FinalizeazaRestaurare(
                _restaurare.IdRestaurare,
                DataSfarsit.Value,
                Numere.Citeste(Cost, "Costul"),
                StareNoua);
        }
    }
}
