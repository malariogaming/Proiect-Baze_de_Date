using System.Collections.Generic;
using System.Linq;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    public class ExpozitiiViewModel : ViewModelBase
    {
        private readonly ExpozitieService _service = new ExpozitieService();

        private List<ExpozitieDto> _expozitii;
        private ExpozitieDto _selectata;
        private string _cautare;

        public ExpozitiiViewModel()
        {
            AdaugaCommand = new RelayCommand(Adauga);
            ModificaCommand = new RelayCommand(Modifica, () => Selectata != null);
            IncheieCommand = new RelayCommand(Incheie, () => Selectata != null && Selectata.Status != "Incheiata");
            StergeCommand = new RelayCommand(Sterge, () => Selectata != null);

            Incarca();
        }

        public RelayCommand AdaugaCommand { get; }
        public RelayCommand ModificaCommand { get; }
        public RelayCommand IncheieCommand { get; }
        public RelayCommand StergeCommand { get; }

        public List<ExpozitieDto> Expozitii
        {
            get { return _expozitii; }
            private set
            {
                Seteaza(ref _expozitii, value);
                OnPropertyChanged(nameof(ListaGoala));
            }
        }

        public bool ListaGoala => Expozitii != null && Expozitii.Count == 0;

        public ExpozitieDto Selectata
        {
            get { return _selectata; }
            set { Seteaza(ref _selectata, value); }
        }

        public string Cautare
        {
            get { return _cautare; }
            set
            {
                if (Seteaza(ref _cautare, value))
                    Incarca();
            }
        }

        private void Incarca()
        {
            int? idSelectat = Selectata?.IdExpozitie;

            Ui.Incearca(() =>
            {
                Expozitii = _service.Cauta(Cautare);   // text gol => toate expozițiile
                Selectata = Expozitii.FirstOrDefault(e => e.IdExpozitie == idSelectat);
            });
        }

        private void Adauga()
        {
            Ui.Incearca(() =>
            {
                if (Ui.DeschideFormular(new ExpozitieEditViewModel()))
                    Incarca();
            });
        }

        private void Modifica()
        {
            Ui.Incearca(() =>
            {
                if (Ui.DeschideFormular(new ExpozitieEditViewModel(Selectata.IdExpozitie)))
                    Incarca();
            });
        }

        private void Incheie()
        {
            var formular = new ExpozitieIncheieViewModel(Selectata);
            if (!Ui.DeschideFormular(formular))
                return;

            Incarca();
            Ui.Informeaza($"Expoziția a fost încheiată. Artefacte mutate în depozit: {formular.ArtefacteMutate}.");
        }

        private void Sterge()
        {
            if (!Ui.Confirma($"Ștergi expoziția „{Selectata.Titlu}”? Ștergerea e doar pentru expoziții adăugate din greșeală."))
                return;

            if (Ui.Incearca(() => _service.Sterge(Selectata.IdExpozitie)))
                Incarca();
        }
    }
}
