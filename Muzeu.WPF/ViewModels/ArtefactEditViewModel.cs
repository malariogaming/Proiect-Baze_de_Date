using System.Collections.Generic;
using Muzeu.Backend;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>Formularul de adăugare și modificare a unui artefact. Locația se schimbă doar prin „Mută”.</summary>
    public class ArtefactEditViewModel : FormularViewModel
    {
        private readonly ArtefactService _service = new ArtefactService();

        /// <param name="idArtefact">null = artefact nou</param>
        public ArtefactEditViewModel(int? idArtefact = null)
        {
            EsteNou = !idArtefact.HasValue;

            Artefact = EsteNou
                ? new Artefacte { CodInventar = _service.GenereazaCodInventar(), StareConservare = StariConservare.Buna }
                : _service.GetById(idArtefact.Value);

            Categorii = _service.GetCategorii();
            An = Artefact.AnAproximativ?.ToString();
            Valoare = Numere.Scrie(Artefact.ValoareEstimata);
        }

        public bool EsteNou { get; }
        public override string TitluFormular => EsteNou ? "Artefact nou" : "Modifică artefactul";

        /// <summary>Câmpurile formularului sunt legate direct de acest obiect.</summary>
        public Artefacte Artefact { get; }

        public List<ItemLista> Categorii { get; }
        public string[] Stari => StariConservare.Toate;

        public string An { get; set; }
        public string Valoare { get; set; }

        protected override void Salveaza()
        {
            Artefact.AnAproximativ = Numere.CitesteIntreg(An, "Anul aproximativ");
            Artefact.ValoareEstimata = Numere.Citeste(Valoare, "Valoarea estimată");

            if (EsteNou)
                _service.Adauga(Artefact);
            else
                _service.Modifica(Artefact);
        }
    }
}
