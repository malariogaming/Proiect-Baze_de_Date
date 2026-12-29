using System;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Exceptions;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>Alegerea datei la care se încheie o expoziție.</summary>
    public class ExpozitieIncheieViewModel : FormularViewModel
    {
        private readonly ExpozitieDto _expozitie;

        public ExpozitieIncheieViewModel(ExpozitieDto expozitie)
        {
            _expozitie = expozitie;
            DataSfarsit = DateTime.Today;
        }

        public override string TitluFormular => "Încheie expoziția";
        public override string TextSalveaza => "Încheie expoziția";

        public string Explicatie =>
            $"„{_expozitie.Titlu}” are {_expozitie.NrArtefacte} artefacte expuse. Ele trec în depozit imediat ce confirmi.";

        public DateTime? DataSfarsit { get; set; }
        public int ArtefacteMutate { get; private set; }

        protected override void Salveaza()
        {
            if (!DataSfarsit.HasValue)
                throw new MuzeuException("Alege data la care se încheie expoziția.");

            ArtefacteMutate = new ExpozitieService().Incheie(_expozitie.IdExpozitie, DataSfarsit.Value);
        }
    }
}
