using System;
using System.Collections.Generic;
using System.Linq;
using Muzeu.Backend;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>
    /// Partea comună a ecranelor cu rezervări: lista filtrată, detaliile vizitei selectate și anularea.
    /// Folosită de administrator și casier (toate vizitele) și de vizitator (doar ale lui).
    /// </summary>
    public abstract class ListaViziteViewModel : ViewModelBase
    {
        private const string Viitoare = "Azi și viitoare";
        private const string Azi = "Doar azi";
        private const string Trecute = "Trecute";
        private const string OriceStatus = "Toate";

        private readonly int? _idVizitator;

        private string _perioada = Viitoare;
        private string _status = OriceStatus;
        private List<VizitaDto> _vizite;
        private VizitaDto _selectata;
        private VizitaDto _detalii;

        /// <param name="idVizitator">null = vizitele tuturor</param>
        protected ListaViziteViewModel(int? idVizitator)
        {
            _idVizitator = idVizitator;
            Statusuri = new[] { OriceStatus }.Concat(StatusuriVizita.Toate).ToList();
            AnuleazaCommand = new RelayCommand(Anuleaza, () => EsteDeschisa && Selectata.DataVizita > DateTime.Now);

            Incarca();
        }

        protected VanzareService Service { get; } = new VanzareService();

        public RelayCommand AnuleazaCommand { get; }

        public string[] Perioade { get; } = { Viitoare, Azi, Trecute };
        public List<string> Statusuri { get; }

        public string Perioada
        {
            get { return _perioada; }
            set { if (Seteaza(ref _perioada, value)) Incarca(); }
        }

        public string Status
        {
            get { return _status; }
            set { if (Seteaza(ref _status, value)) Incarca(); }
        }

        public List<VizitaDto> Vizite
        {
            get { return _vizite; }
            private set
            {
                Seteaza(ref _vizite, value);
                OnPropertyChanged(nameof(ListaGoala));
            }
        }

        public bool ListaGoala => Vizite != null && Vizite.Count == 0;

        public VizitaDto Selectata
        {
            get { return _selectata; }
            set
            {
                if (!Seteaza(ref _selectata, value))
                    return;

                Detalii = null;
                if (value != null)
                    Ui.Incearca(() => Detalii = Service.GetDetalii(value.IdVizita));   // aici vin și biletele

                OnPropertyChanged(nameof(AreSelectie));
                OnPropertyChanged(nameof(FaraSelectie));
            }
        }

        public bool AreSelectie => Selectata != null;
        public bool FaraSelectie => Selectata == null;

        public VizitaDto Detalii
        {
            get { return _detalii; }
            private set { Seteaza(ref _detalii, value); }
        }

        /// <summary>Rezervata sau Confirmata, adică încă se mai poate schimba.</summary>
        protected bool EsteDeschisa =>
            Selectata != null &&
            (Selectata.Status == StatusuriVizita.Rezervata || Selectata.Status == StatusuriVizita.Confirmata);

        protected void Incarca()
        {
            int? idSelectat = Selectata?.IdVizita;
            DateTime azi = DateTime.Today;
            string status = Status == OriceStatus ? null : Status;

            Ui.Incearca(() =>
            {
                if (Perioada == Trecute)
                {
                    Vizite = Service.GetVizite(null, azi.AddDays(-1), status, _idVizitator)
                        .OrderByDescending(v => v.DataVizita).ToList();
                }
                else
                {
                    DateTime? pana = Perioada == Azi ? azi : (DateTime?)null;
                    Vizite = Service.GetVizite(azi, pana, status, _idVizitator);
                }

                Selectata = Vizite.FirstOrDefault(v => v.IdVizita == idSelectat);
            });
        }

        private void Anuleaza()
        {
            if (Ui.DeschideFormular(new VizitaAnuleazaViewModel(Selectata)))
                Incarca();
        }
    }
}
