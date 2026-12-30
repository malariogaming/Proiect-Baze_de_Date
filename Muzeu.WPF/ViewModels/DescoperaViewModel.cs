using System;
using System.Collections.Generic;
using System.Linq;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>Un artefact, așa cum îl vede vizitatorul (fără valoarea estimată).</summary>
    public class EtichetaArtefact
    {
        public EtichetaArtefact(ArtefactDto artefact)
        {
            Denumire = artefact.Denumire;
            Detalii = string.Join(", ", new[] { artefact.Autor, artefact.Perioada, artefact.Material }
                .Where(t => !string.IsNullOrEmpty(t)));
        }

        public string Denumire { get; }
        public string Detalii { get; }
    }

    /// <summary>Părerea unui vizitator. Numele de familie apare doar ca inițială.</summary>
    public class ParereVizitator
    {
        public ParereVizitator(FeedbackDto feedback)
        {
            Stele = feedback.Stele;
            Comentariu = feedback.Comentariu;
            Autor = $"{NumeScurt(feedback.Vizitator)}, {feedback.DataFeedback:dd.MM.yyyy}";
        }

        public string Stele { get; }
        public string Comentariu { get; }
        public string Autor { get; }

        // backend-ul întoarce „Marin Ana”; aici devine „Ana M.”
        private static string NumeScurt(string numeComplet)
        {
            if (numeComplet == "Vizitator anonim")
                return numeComplet;

            string[] parti = numeComplet.Split(' ');
            return parti.Length < 2 ? numeComplet : $"{parti[parti.Length - 1]} {parti[0][0]}.";
        }
    }

    public class DescoperaViewModel : ViewModelBase
    {
        private readonly ExpozitieService _expozitieService = new ExpozitieService();
        private readonly ArtefactService _artefactService = new ArtefactService();
        private readonly VanzareService _vanzareService = new VanzareService();

        private ExpozitieDto _selectata;
        private string _descriere;
        private string _nota;
        private List<EtichetaArtefact> _artefacte;
        private List<ParereVizitator> _pareri;

        /// <param name="cumpara">deschide pagina de bilete pentru expoziția cu Id-ul dat</param>
        public DescoperaViewModel(Action<int> cumpara)
        {
            CumparaCommand = new RelayCommand(() => cumpara(Selectata.IdExpozitie), () => Selectata != null);

            Ui.Incearca(() =>
            {
                Expozitii = _expozitieService.GetActive(DateTime.Today);
                Selectata = Expozitii.FirstOrDefault();
            });
        }

        public RelayCommand CumparaCommand { get; }
        public List<ExpozitieDto> Expozitii { get; private set; }

        public ExpozitieDto Selectata
        {
            get { return _selectata; }
            set
            {
                if (!Seteaza(ref _selectata, value))
                    return;

                OnPropertyChanged(nameof(AreSelectie));
                OnPropertyChanged(nameof(FaraSelectie));
                OnPropertyChanged(nameof(Supliment));
                if (value != null)
                    Ui.Incearca(() => IncarcaDetalii(value.IdExpozitie));
            }
        }

        public bool AreSelectie => Selectata != null;
        public bool FaraSelectie => Selectata == null;

        public string Supliment => Selectata == null || Selectata.PretSuplimentar == 0
            ? "Inclusă în biletul de intrare"
            : $"Supliment de {Selectata.PretSuplimentar:N2} lei la biletul de intrare";

        public string Descriere
        {
            get { return _descriere; }
            private set { Seteaza(ref _descriere, value); }
        }

        public List<EtichetaArtefact> Artefacte
        {
            get { return _artefacte; }
            private set { Seteaza(ref _artefacte, value); }
        }

        public List<ParereVizitator> Pareri
        {
            get { return _pareri; }
            private set { Seteaza(ref _pareri, value); }
        }

        /// <summary>Media notelor, sau un text dacă nu există încă păreri.</summary>
        public string Nota
        {
            get { return _nota; }
            private set { Seteaza(ref _nota, value); }
        }

        private void IncarcaDetalii(int idExpozitie)
        {
            Descriere = _expozitieService.GetById(idExpozitie).Descriere;

            Artefacte = _artefactService.GetByExpozitie(idExpozitie)
                .Select(a => new EtichetaArtefact(a)).ToList();

            var feedback = _vanzareService.GetFeedback(idExpozitie);
            Pareri = feedback.Select(f => new ParereVizitator(f)).ToList();
            Nota = feedback.Count == 0
                ? "Nimeni nu a lăsat încă o părere."
                : $"Nota medie: {feedback.Average(f => (double)f.Nota):0.0} din 5";
        }
    }
}
