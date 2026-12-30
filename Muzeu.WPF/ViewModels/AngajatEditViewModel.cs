using System;
using Muzeu.Backend;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>Formularul de adăugare și modificare a unui angajat.</summary>
    public class AngajatEditViewModel : FormularViewModel
    {
        private readonly AngajatService _service = new AngajatService();
        private readonly bool _esteNou;

        /// <param name="idAngajat">null = angajat nou</param>
        public AngajatEditViewModel(int? idAngajat = null)
        {
            _esteNou = !idAngajat.HasValue;
            Angajat = _esteNou
                ? new Angajati { DataAngajarii = DateTime.Today }
                : _service.GetAngajatById(idAngajat.Value);
        }

        public override string TitluFormular => _esteNou ? "Angajat nou" : "Modifică angajatul";

        public Angajati Angajat { get; }
        public string[] Functii => FunctiiAngajat.Toate;

        protected override void Salveaza()
        {
            if (_esteNou)
                _service.AdaugaAngajat(Angajat);
            else
                _service.ModificaAngajat(Angajat);
        }
    }
}
