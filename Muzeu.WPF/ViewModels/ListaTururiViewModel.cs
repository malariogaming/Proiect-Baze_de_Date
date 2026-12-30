using System;
using System.Collections.Generic;
using System.Linq;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>
    /// Partea comună a ecranelor „Tururi ghidate” (administrator) și „Tururile mele” (ghid):
    /// lista de tururi și participanții turului selectat.
    /// </summary>
    public abstract class ListaTururiViewModel : ViewModelBase
    {
        private const string Viitoare = "Viitoare";
        private const string Trecute = "Trecute";

        private readonly int? _idGhid;

        private string _perioada = Viitoare;
        private List<TurDto> _tururi;
        private TurDto _selectat;
        private List<ParticipantTurDto> _participanti;

        /// <param name="idGhid">null = tururile tuturor ghizilor</param>
        protected ListaTururiViewModel(int? idGhid)
        {
            _idGhid = idGhid;
            Incarca();
        }

        protected TurService Service { get; } = new TurService();

        public string[] Perioade { get; } = { Viitoare, Trecute };

        public string Perioada
        {
            get { return _perioada; }
            set { if (Seteaza(ref _perioada, value)) Incarca(); }
        }

        public List<TurDto> Tururi
        {
            get { return _tururi; }
            private set
            {
                Seteaza(ref _tururi, value);
                OnPropertyChanged(nameof(ListaGoala));
            }
        }

        public bool ListaGoala => Tururi != null && Tururi.Count == 0;

        public TurDto Selectat
        {
            get { return _selectat; }
            set
            {
                if (!Seteaza(ref _selectat, value))
                    return;

                Participanti = null;
                if (value != null)
                    Ui.Incearca(() => Participanti = Service.GetParticipanti(value.IdTur));

                OnPropertyChanged(nameof(AreSelectie));
                OnPropertyChanged(nameof(FaraSelectie));
            }
        }

        public bool AreSelectie => Selectat != null;
        public bool FaraSelectie => Selectat == null;

        public List<ParticipantTurDto> Participanti
        {
            get { return _participanti; }
            private set
            {
                Seteaza(ref _participanti, value);
                OnPropertyChanged(nameof(FaraParticipanti));
            }
        }

        public bool FaraParticipanti => Participanti != null && Participanti.Count == 0;

        protected void Incarca()
        {
            int? idSelectat = Selectat?.IdTur;
            DateTime azi = DateTime.Today;

            Ui.Incearca(() =>
            {
                Tururi = Perioada == Viitoare
                    ? Service.GetTururi(azi, azi.AddYears(2), idGhid: _idGhid)
                             .Where(t => !t.AAvutLoc).ToList()
                    : Service.GetTururi(azi.AddYears(-2), azi, idGhid: _idGhid)
                             .Where(t => t.AAvutLoc)
                             .OrderByDescending(t => t.DataOraInceput).ToList();

                Selectat = Tururi.FirstOrDefault(t => t.IdTur == idSelectat);
            });
        }
    }
}
