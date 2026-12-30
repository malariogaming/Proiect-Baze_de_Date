using System;
using System.Collections.Generic;
using System.Linq;
using Muzeu.Backend;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Exceptions;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>Un tip de bilet și câte bucăți vrea vizitatorul.</summary>
    public class RandBilet : ViewModelBase
    {
        private readonly Action _laSchimbare;
        private int _cantitate;

        public RandBilet(TipBiletDto tip, Action laSchimbare)
        {
            Tip = tip;
            _laSchimbare = laSchimbare;
            PlusCommand = new RelayCommand(() => Cantitate++, () => Cantitate < VanzareService.MaxBileteVizita);
            MinusCommand = new RelayCommand(() => Cantitate--, () => Cantitate > 0);
        }

        public TipBiletDto Tip { get; }
        public RelayCommand PlusCommand { get; }
        public RelayCommand MinusCommand { get; }

        public int Cantitate
        {
            get { return _cantitate; }
            set { if (Seteaza(ref _cantitate, value)) _laSchimbare(); }
        }
    }

    /// <summary>
    /// Cumpărarea online. Vizitatorul alege fie un tur (care fixează ziua, ora și expoziția),
    /// fie o zi și o oră. Prețul e calculat de backend la fiecare schimbare.
    /// </summary>
    public class CumparaBileteViewModel : ViewModelBase
    {
        private const int Niciunul = 0;   // „Fără tur” și „Acces general”

        private readonly VanzareService _vanzari = new VanzareService();
        private readonly TurService _tururi = new TurService();
        private readonly ProgramService _program = new ProgramService();

        private List<TurDto> _tururiDisponibile;
        private List<ItemLista> _listaTururi;
        private List<ItemLista> _expozitii;
        private int? _idTur = Niciunul;
        private int? _idExpozitie = Niciunul;
        private DateTime? _data;
        private string _ora = "12:00";
        private string _programZi;
        private CalculPretDto _calcul;
        private string _avertisment;

        /// <param name="idExpozitie">expoziția aleasă din „Descoperă expozițiile”, dacă există</param>
        public CumparaBileteViewModel(int? idExpozitie = null)
        {
            RezervaCommand = new RelayCommand(Rezerva, () => AreBilete);
            Bilete = new List<RandBilet>();

            Ui.Incearca(() =>
            {
                Bilete = _vanzari.GetTipuriBilet().Select(t => new RandBilet(t, Recalculeaza)).ToList();

                DateTime maine = DateTime.Today.AddDays(1);
                _data = _program.UrmatoareaZiDeschisa(maine) ?? maine;
                _idExpozitie = idExpozitie ?? Niciunul;

                IncarcaTururi();
                IncarcaZiua();
            });
        }

        public RelayCommand RezervaCommand { get; }
        public List<RandBilet> Bilete { get; private set; }

        // ----- când și ce vizitează -----

        public List<ItemLista> Tururi
        {
            get { return _listaTururi; }
            private set { Seteaza(ref _listaTururi, value); }
        }

        public int? IdTur
        {
            get { return _idTur; }
            set
            {
                if (!Seteaza(ref _idTur, value))
                    return;

                OnPropertyChanged(nameof(FaraTur));

                TurDto tur = _tururiDisponibile?.FirstOrDefault(t => t.IdTur == value);
                if (tur != null)
                {
                    Data = tur.DataOraInceput.Date;
                    Ora = tur.DataOraInceput.ToString("HH:mm");
                    IdExpozitie = tur.IdExpozitie;
                }
                Recalculeaza();
            }
        }

        /// <summary>Ziua, ora și expoziția se pot alege doar dacă nu e ales un tur.</summary>
        public bool FaraTur => (IdTur ?? Niciunul) == Niciunul;

        public DateTime? Data
        {
            get { return _data; }
            set
            {
                if (!Seteaza(ref _data, value))
                    return;

                Ui.Incearca(IncarcaZiua);
                Recalculeaza();
            }
        }

        public string Ora
        {
            get { return _ora; }
            set { Seteaza(ref _ora, value); }
        }

        public string ProgramZi
        {
            get { return _programZi; }
            private set { Seteaza(ref _programZi, value); }
        }

        public List<ItemLista> Expozitii
        {
            get { return _expozitii; }
            private set { Seteaza(ref _expozitii, value); }
        }

        public int? IdExpozitie
        {
            get { return _idExpozitie; }
            set { if (Seteaza(ref _idExpozitie, value)) Recalculeaza(); }
        }

        // ----- prețul -----

        public CalculPretDto Calcul
        {
            get { return _calcul; }
            private set
            {
                Seteaza(ref _calcul, value);
                OnPropertyChanged(nameof(TextTotal));
                OnPropertyChanged(nameof(AreBilete));
                OnPropertyChanged(nameof(FaraBilete));
            }
        }

        public bool AreBilete => Calcul != null;
        public bool FaraBilete => Calcul == null;
        public string TextTotal => Calcul == null ? "" : $"Total: {Calcul.Total:N2} lei";

        public string Avertisment
        {
            get { return _avertisment; }
            private set { Seteaza(ref _avertisment, value); }
        }

        private void IncarcaTururi()
        {
            _tururiDisponibile = _tururi.GetTururiViitoare().Where(t => !t.EsteComplet).ToList();

            var lista = new List<ItemLista> { new ItemLista { Id = Niciunul, Denumire = "Fără tur ghidat" } };
            lista.AddRange(_tururiDisponibile.Select(t => new ItemLista
            {
                Id = t.IdTur,
                Denumire = $"{t.Interval}, {t.Expozitie}, {t.Limba} (locuri libere: {t.LocuriLibere})"
            }));

            int? ales = IdTur;
            Tururi = lista;
            IdTur = lista.Any(t => t.Id == ales) ? ales : Niciunul;
        }

        private void IncarcaZiua()
        {
            if (!Data.HasValue)
                return;

            var program = _program.GetProgramPentruData(Data.Value);
            ProgramZi = $"{program.NumeZi}, programul muzeului: {program.Ore}";

            var lista = new List<ItemLista> { new ItemLista { Id = Niciunul, Denumire = "Acces general" } };
            lista.AddRange(_tururi.GetExpozitiiDeschise(Data.Value));

            int? aleasa = IdExpozitie;
            Expozitii = lista;
            IdExpozitie = lista.Any(e => e.Id == aleasa) ? aleasa : Niciunul;
        }

        private void Recalculeaza()
        {
            Avertisment = null;

            if (!Data.HasValue || Bilete.All(b => b.Cantitate == 0))
            {
                Calcul = null;
                return;
            }

            try
            {
                Calcul = _vanzari.CalculeazaPret(ConstruiesteCererea(Data.Value));
            }
            catch (MuzeuException ex)
            {
                // se afișează pe pagină, nu într-o fereastră: utilizatorul încă alege
                Calcul = null;
                Avertisment = ex.Message;
            }
        }

        private CerereVizita ConstruiesteCererea(DateTime dataVizita)
        {
            var cerere = new CerereVizita
            {
                IdVizitator = Sesiune.UtilizatorCurent?.IdVizitator,
                IdTur = FaraTur ? null : IdTur,
                DataVizita = dataVizita
            };

            int? expozitie = (IdExpozitie ?? Niciunul) == Niciunul ? null : IdExpozitie;
            foreach (var rand in Bilete.Where(b => b.Cantitate > 0))
                cerere.AdaugaBilete(rand.Tip.IdTipBilet, rand.Cantitate, expozitie);

            return cerere;
        }

        // ----- rezervarea și plata -----

        private void Rezerva()
        {
            int idVizita = 0;
            decimal total = Calcul.Total;

            bool rezervat = Ui.Incearca(() =>
            {
                DateTime dataVizita = Data.Value.Date + ProgramService.ParseazaOra(Ora);
                idVizita = _vanzari.Rezerva(ConstruiesteCererea(dataVizita));
            });
            if (!rezervat)
                return;

            if (Ui.DeschideFormular(new PlataViewModel(idVizita, total)))
                Ui.Informeaza("Plata a fost înregistrată. Rezervarea ta este confirmată, te așteptăm la muzeu!");
            else
                Ui.Informeaza("Rezervarea a fost făcută, dar nu este plătită. O găsești la „Rezervările mele”.");

            // pagina e gata pentru o nouă comandă, cu locurile libere la zi
            foreach (var rand in Bilete)
                rand.Cantitate = 0;
            Ui.Incearca(IncarcaTururi);
        }
    }
}
