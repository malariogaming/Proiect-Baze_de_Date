using System.Collections.Generic;
using System.Linq;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Exceptions;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>Mutarea unui artefact într-o expoziție sau în depozit.</summary>
    public class ArtefactMutaViewModel : FormularViewModel
    {
        private const int Depozit = 0;

        private readonly ArtefactService _service = new ArtefactService();
        private readonly ArtefactDto _artefact;

        public ArtefactMutaViewModel(ArtefactDto artefact)
        {
            _artefact = artefact;

            // toate locurile posibile, fără cel în care se află deja
            var locuri = new List<ItemLista> { new ItemLista { Id = Depozit, Denumire = "Depozit" } };
            locuri.AddRange(_service.GetExpozitiiPentruMutare());
            Destinatii = locuri.Where(d => d.Id != (artefact.IdExpozitie ?? Depozit)).ToList();
        }

        public override string TitluFormular => "Mută artefactul";
        public override string TextSalveaza => "Mută";

        public string Explicatie => $"„{_artefact.Denumire}” se află acum în: {_artefact.Locatie}.";
        public List<ItemLista> Destinatii { get; }
        public ItemLista Destinatie { get; set; }

        protected override void Salveaza()
        {
            if (Destinatie == null)
                throw new MuzeuException("Alege unde se mută artefactul.");

            // istoricul mutării este scris de trigger-ul din baza de date
            if (Destinatie.Id == Depozit)
                _service.MutaInDepozit(_artefact.IdArtefact);
            else
                _service.MutaInExpozitie(_artefact.IdArtefact, Destinatie.Id);
        }
    }
}
