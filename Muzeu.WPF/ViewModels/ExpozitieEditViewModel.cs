using System;
using System.Collections.Generic;
using System.Linq;
using Muzeu.Backend;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>Formularul de adăugare și modificare a unei expoziții.</summary>
    public class ExpozitieEditViewModel : FormularViewModel
    {
        private readonly ExpozitieService _service = new ExpozitieService();
        private readonly bool _esteNoua;

        /// <param name="idExpozitie">null = expoziție nouă</param>
        public ExpozitieEditViewModel(int? idExpozitie = null)
        {
            _esteNoua = !idExpozitie.HasValue;

            Expozitie = _esteNoua
                ? new Expozitii { Tip = TipuriExpozitie.Temporara, DataInceput = DateTime.Today }
                : _service.GetById(idExpozitie.Value);

            Sali = _service.GetSali();

            // curatorul e opțional, deci lista începe cu varianta „fără”
            Curatori = new List<ItemLista> { new ItemLista { Id = 0, Denumire = "Fără curator" } };
            Curatori.AddRange(_service.GetCuratori());

            int idCurator = Expozitie.IdCurator ?? 0;
            IdCurator = Curatori.Any(c => c.Id == idCurator) ? idCurator : 0;
            Pret = Numere.Scrie(Expozitie.PretSuplimentar);
        }

        public override string TitluFormular => _esteNoua ? "Expoziție nouă" : "Modifică expoziția";

        /// <summary>Câmpurile formularului sunt legate direct de acest obiect.</summary>
        public Expozitii Expozitie { get; }

        public string[] Tipuri => TipuriExpozitie.Toate;
        public List<ItemLista> Sali { get; }
        public List<ItemLista> Curatori { get; }

        public int IdCurator { get; set; }
        public string Pret { get; set; }

        protected override void Salveaza()
        {
            Expozitie.IdCurator = IdCurator == 0 ? (int?)null : IdCurator;
            Expozitie.PretSuplimentar = Numere.Citeste(Pret, "Prețul suplimentar") ?? 0;

            if (_esteNoua)
                _service.Adauga(Expozitie);
            else
                _service.Modifica(Expozitie);
        }
    }
}
