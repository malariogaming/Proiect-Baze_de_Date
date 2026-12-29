using System.Collections.Generic;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>Un rând din tablou: ce reprezintă cifra și valoarea ei.</summary>
    public class RandTablou
    {
        public RandTablou(string eticheta, string valoare)
        {
            Eticheta = eticheta;
            Valoare = valoare;
        }

        public string Eticheta { get; }
        public string Valoare { get; }
    }

    public class SectiuneTablou
    {
        public SectiuneTablou(string titlu, params RandTablou[] randuri)
        {
            Titlu = titlu;
            Randuri = randuri;
        }

        public string Titlu { get; }
        public IReadOnlyList<RandTablou> Randuri { get; }
    }

    public class TablouDeBordViewModel : ViewModelBase
    {
        private readonly RaportService _rapoarte = new RaportService();

        private string _stare;
        private string _program;
        private List<SectiuneTablou> _sectiuni;

        public TablouDeBordViewModel()
        {
            ReincarcaCommand = new RelayCommand(Incarca);
            Incarca();
        }

        public RelayCommand ReincarcaCommand { get; }

        public string Stare
        {
            get { return _stare; }
            private set { Seteaza(ref _stare, value); }
        }

        public string Program
        {
            get { return _program; }
            private set { Seteaza(ref _program, value); }
        }

        public List<SectiuneTablou> Sectiuni
        {
            get { return _sectiuni; }
            private set { Seteaza(ref _sectiuni, value); }
        }

        private void Incarca()
        {
            Ui.Incearca(() =>
            {
                TablouDeBordDto t = _rapoarte.GetTablouDeBord();

                Stare = t.DeschisAcum ? "Muzeul este deschis acum" : "Muzeul este închis acum";
                Program = "Programul de azi: " + t.ProgramAzi;

                Sectiuni = new List<SectiuneTablou>
                {
                    new SectiuneTablou("Vizite și venituri",
                        new RandTablou("Vizitatori azi", t.VizitatoriAzi.ToString()),
                        new RandTablou("Venit azi", $"{t.VenitAzi:N2} lei"),
                        new RandTablou("Venit luna aceasta", $"{t.VenitLunaCurenta:N2} lei"),
                        new RandTablou("Rezervări viitoare", t.RezervariViitoare.ToString()),
                        new RandTablou("Tururi în următoarele 7 zile", t.TururiUrmatoarele7Zile.ToString())),

                    new SectiuneTablou("Colecție",
                        new RandTablou("Expoziții active", t.ExpozitiiActive.ToString()),
                        new RandTablou("Artefacte în evidență", t.ArtefacteTotal.ToString()),
                        new RandTablou("Artefacte în depozit", t.ArtefacteInDepozit.ToString()),
                        new RandTablou("Artefacte în restaurare", t.ArtefacteInRestaurare.ToString()),
                        new RandTablou("Nota vizitatorilor",
                            t.NotaMedie.HasValue ? $"{t.NotaMedie:0.0} din 5 ({t.NrFeedback} păreri)" : "nicio părere încă"))
                };
            });
        }
    }
}
