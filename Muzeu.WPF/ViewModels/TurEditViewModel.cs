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
    /// <summary>
    /// Programarea unui tur. Expozițiile depind de ziua aleasă, iar ghizii de zi, oră și durată,
    /// deci cele două liste se reîncarcă atunci când se schimbă aceste câmpuri.
    /// </summary>
    public class TurEditViewModel : FormularViewModel
    {
        private readonly TurService _service = new TurService();
        private readonly ProgramService _program = new ProgramService();
        private readonly TururiGhidate _tur;
        private readonly bool _esteNou;

        private DateTime? _data;
        private string _ora;
        private string _durata;
        private int? _idExpozitie;
        private int? _idGhid;
        private List<ItemLista> _expozitii;
        private List<ItemLista> _ghizi;
        private string _programZi;

        /// <param name="idTur">null = tur nou</param>
        public TurEditViewModel(int? idTur = null)
        {
            _esteNou = !idTur.HasValue;

            if (_esteNou)
            {
                DateTime maine = DateTime.Today.AddDays(1);
                _tur = new TururiGhidate
                {
                    DataOraInceput = (_program.UrmatoareaZiDeschisa(maine) ?? maine).AddHours(11),
                    DurataMinute = 60,
                    Limba = TurService.LimbiUzuale[0],
                    NrMaximParticipanti = 15
                };
            }
            else
            {
                _tur = _service.GetById(idTur.Value);
                _idExpozitie = _tur.IdExpozitie;
                _idGhid = _tur.IdGhid;
            }

            _data = _tur.DataOraInceput.Date;
            _ora = _tur.DataOraInceput.ToString("HH:mm");
            _durata = _tur.DurataMinute.ToString();
            Limba = _tur.Limba;
            NrMaxim = _tur.NrMaximParticipanti.ToString();
            Pret = Numere.Scrie(_tur.PretSuplimentar);

            ReincarcaExpozitii();
            ReincarcaGhizi();
        }

        public override string TitluFormular => _esteNou ? "Tur nou" : "Modifică turul";
        public override string TextSalveaza => _esteNou ? "Programează turul" : "Salvează";

        public DateTime? Data
        {
            get { return _data; }
            set
            {
                if (!Seteaza(ref _data, value))
                    return;
                Ui.Incearca(() =>
                {
                    ReincarcaExpozitii();
                    ReincarcaGhizi();
                });
            }
        }

        public string Ora
        {
            get { return _ora; }
            set { if (Seteaza(ref _ora, value)) Ui.Incearca(ReincarcaGhizi); }
        }

        public string Durata
        {
            get { return _durata; }
            set { if (Seteaza(ref _durata, value)) Ui.Incearca(ReincarcaGhizi); }
        }

        public List<ItemLista> Expozitii
        {
            get { return _expozitii; }
            private set { Seteaza(ref _expozitii, value); }
        }

        public int? IdExpozitie
        {
            get { return _idExpozitie; }
            set { Seteaza(ref _idExpozitie, value); }
        }

        public List<ItemLista> Ghizi
        {
            get { return _ghizi; }
            private set
            {
                Seteaza(ref _ghizi, value);
                OnPropertyChanged(nameof(NiciunGhidLiber));
            }
        }

        public bool NiciunGhidLiber => Ghizi != null && Ghizi.Count == 0;

        public int? IdGhid
        {
            get { return _idGhid; }
            set { Seteaza(ref _idGhid, value); }
        }

        public string ProgramZi
        {
            get { return _programZi; }
            private set { Seteaza(ref _programZi, value); }
        }

        public string[] Limbi => TurService.LimbiUzuale;
        public string Limba { get; set; }
        public string NrMaxim { get; set; }
        public string Pret { get; set; }

        private void ReincarcaExpozitii()
        {
            if (!Data.HasValue)
                return;

            var program = _program.GetProgramPentruData(Data.Value);
            ProgramZi = $"{program.NumeZi}, programul muzeului: {program.Ore}";

            int? ales = IdExpozitie;
            Expozitii = _service.GetExpozitiiDeschise(Data.Value);
            IdExpozitie = Expozitii.Any(e => e.Id == ales) ? ales : null;
        }

        private void ReincarcaGhizi()
        {
            // cât timp ora sau durata sunt scrise pe jumătate, păstrăm lista de dinainte
            if (!Data.HasValue || !IncearcaInterval(out DateTime inceput, out int minute))
                return;

            int? ales = IdGhid;
            Ghizi = _service.GetGhiziDisponibili(inceput, minute, _tur.IdTur);
            IdGhid = Ghizi.Any(g => g.Id == ales) ? ales : null;
        }

        private bool IncearcaInterval(out DateTime inceput, out int minute)
        {
            inceput = default(DateTime);
            minute = 0;
            try
            {
                inceput = Data.Value.Date + ProgramService.ParseazaOra(Ora);
                minute = Numere.CitesteIntreg(Durata, "Durata") ?? 0;
                return minute > 0 && minute <= TurService.DurataMaxima;
            }
            catch (MuzeuException)
            {
                return false;
            }
        }

        protected override void Salveaza()
        {
            if (!Data.HasValue)
                throw new MuzeuException("Alege data turului.");
            if (!IdExpozitie.HasValue)
                throw new MuzeuException("Alege expoziția.");
            if (!IdGhid.HasValue)
                throw new MuzeuException("Alege ghidul.");

            _tur.DataOraInceput = Data.Value.Date + ProgramService.ParseazaOra(Ora);
            _tur.DurataMinute = Numere.CitesteIntreg(Durata, "Durata") ?? 0;
            _tur.IdExpozitie = IdExpozitie.Value;
            _tur.IdGhid = IdGhid.Value;
            _tur.Limba = Limba;
            _tur.NrMaximParticipanti = Numere.CitesteIntreg(NrMaxim, "Numărul de locuri") ?? 0;
            _tur.PretSuplimentar = Numere.Citeste(Pret, "Suplimentul") ?? 0;

            if (_esteNou)
                _service.Adauga(_tur);
            else
                _service.Modifica(_tur);
        }
    }
}
