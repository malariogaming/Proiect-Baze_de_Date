using System.Collections.Generic;
using System.Linq;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    public class VizitatoriViewModel : ViewModelBase
    {
        private readonly VanzareService _service = new VanzareService();

        private string _cautare;
        private List<VizitatorDto> _vizitatori;
        private VizitatorDto _selectat;
        private List<VizitaDto> _vizite;

        public VizitatoriViewModel()
        {
            AdaugaCommand = new RelayCommand(Adauga);
            ModificaCommand = new RelayCommand(Modifica, () => Selectat != null);
            StergeCommand = new RelayCommand(Sterge, () => Selectat != null);

            Incarca();
        }

        public RelayCommand AdaugaCommand { get; }
        public RelayCommand ModificaCommand { get; }
        public RelayCommand StergeCommand { get; }

        public string Cautare
        {
            get { return _cautare; }
            set { if (Seteaza(ref _cautare, value)) Incarca(); }
        }

        public List<VizitatorDto> Vizitatori
        {
            get { return _vizitatori; }
            private set
            {
                Seteaza(ref _vizitatori, value);
                OnPropertyChanged(nameof(ListaGoala));
            }
        }

        public bool ListaGoala => Vizitatori != null && Vizitatori.Count == 0;

        public VizitatorDto Selectat
        {
            get { return _selectat; }
            set
            {
                if (!Seteaza(ref _selectat, value))
                    return;

                Vizite = null;
                if (value != null)
                    Ui.Incearca(() => Vizite = _service.GetVizite(idVizitator: value.IdVizitator)
                                                       .OrderByDescending(v => v.DataVizita).ToList());

                OnPropertyChanged(nameof(AreSelectie));
                OnPropertyChanged(nameof(FaraSelectie));
            }
        }

        public bool AreSelectie => Selectat != null;
        public bool FaraSelectie => Selectat == null;

        /// <summary>Vizitele vizitatorului selectat.</summary>
        public List<VizitaDto> Vizite
        {
            get { return _vizite; }
            private set
            {
                Seteaza(ref _vizite, value);
                OnPropertyChanged(nameof(FaraVizite));
            }
        }

        public bool FaraVizite => Vizite != null && Vizite.Count == 0;

        private void Incarca()
        {
            int? idSelectat = Selectat?.IdVizitator;

            Ui.Incearca(() =>
            {
                Vizitatori = _service.CautaVizitatori(Cautare);
                Selectat = Vizitatori.FirstOrDefault(v => v.IdVizitator == idSelectat);
            });
        }

        private void Adauga()
        {
            Ui.Incearca(() =>
            {
                if (Ui.DeschideFormular(new VizitatorEditViewModel()))
                    Incarca();
            });
        }

        private void Modifica()
        {
            Ui.Incearca(() =>
            {
                if (Ui.DeschideFormular(new VizitatorEditViewModel(Selectat.IdVizitator)))
                    Incarca();
            });
        }

        private void Sterge()
        {
            if (!Ui.Confirma($"Ștergi vizitatorul {Selectat.NumeComplet}?"))
                return;

            if (Ui.Incearca(() => _service.StergeVizitator(Selectat.IdVizitator)))
                Incarca();
        }
    }
}
