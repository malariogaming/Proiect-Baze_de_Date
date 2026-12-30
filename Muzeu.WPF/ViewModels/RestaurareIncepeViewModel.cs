using System;
using System.Collections.Generic;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Exceptions;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    public class RestaurareIncepeViewModel : FormularViewModel
    {
        private readonly ArtefactService _service = new ArtefactService();
        private readonly ArtefactDto _artefact;

        public RestaurareIncepeViewModel(ArtefactDto artefact)
        {
            _artefact = artefact;
            DataInceput = DateTime.Today;

            // restauratorul e opțional
            Restauratori = new List<ItemLista> { new ItemLista { Id = 0, Denumire = "Neales" } };
            Restauratori.AddRange(_service.GetRestauratori());
        }

        public override string TitluFormular => "Începe restaurarea";
        public override string TextSalveaza => "Începe restaurarea";

        public string Explicatie =>
            $"„{_artefact.Denumire}” trece în depozit și nu poate fi expus până la finalizare.";

        public List<ItemLista> Restauratori { get; }
        public int IdRestaurator { get; set; }
        public DateTime? DataInceput { get; set; }
        public string Descriere { get; set; }

        protected override void Salveaza()
        {
            if (!DataInceput.HasValue)
                throw new MuzeuException("Alege data de început.");

            _service.IncepeRestaurare(
                _artefact.IdArtefact,
                IdRestaurator == 0 ? (int?)null : IdRestaurator,
                DataInceput.Value,
                Descriere);
        }
    }
}
