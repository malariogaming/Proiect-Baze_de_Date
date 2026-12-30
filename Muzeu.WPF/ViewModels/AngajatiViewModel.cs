using System.Collections.Generic;
using System.Linq;
using Muzeu.Backend;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    public class AngajatiViewModel : ViewModelBase
    {
        private const string OriceFunctie = "Toate";

        private readonly AngajatService _service = new AngajatService();

        private List<AngajatDto> _lista;
        private AngajatDto _selectat;
        private string _functie = OriceFunctie;
        private bool _cuInactivi;

        public AngajatiViewModel()
        {
            Functii = new[] { OriceFunctie }.Concat(FunctiiAngajat.Toate).ToList();

            AdaugaCommand = new RelayCommand(Adauga);
            ModificaCommand = new RelayCommand(Modifica, () => Selectat != null);
            ContCommand = new RelayCommand(CreeazaCont, () => Selectat != null && Selectat.Activ && !Selectat.AreCont);
            ActivareCommand = new RelayCommand(SchimbaActivarea, () => Selectat != null && !EsteContulMeu);
            StergeCommand = new RelayCommand(Sterge, () => Selectat != null && !EsteContulMeu);

            Incarca();
        }

        public RelayCommand AdaugaCommand { get; }
        public RelayCommand ModificaCommand { get; }
        public RelayCommand ContCommand { get; }
        public RelayCommand ActivareCommand { get; }
        public RelayCommand StergeCommand { get; }

        public List<string> Functii { get; }

        public string Functie
        {
            get { return _functie; }
            set { if (Seteaza(ref _functie, value)) Incarca(); }
        }

        public bool CuInactivi
        {
            get { return _cuInactivi; }
            set { if (Seteaza(ref _cuInactivi, value)) Incarca(); }
        }

        public List<AngajatDto> Lista
        {
            get { return _lista; }
            private set
            {
                Seteaza(ref _lista, value);
                OnPropertyChanged(nameof(ListaGoala));
            }
        }

        public bool ListaGoala => Lista != null && Lista.Count == 0;

        public AngajatDto Selectat
        {
            get { return _selectat; }
            set
            {
                if (Seteaza(ref _selectat, value))
                    OnPropertyChanged(nameof(TextActivare));
            }
        }

        public string TextActivare => Selectat != null && !Selectat.Activ ? "Reactivează" : "Dezactivează";

        // administratorul nu își poate dezactiva propriul cont din greșeală
        private bool EsteContulMeu => Selectat.IdAngajat == Sesiune.UtilizatorCurent?.IdAngajat;

        public void Incarca()
        {
            int? idSelectat = Selectat?.IdAngajat;

            Ui.Incearca(() =>
            {
                Lista = _service.GetAngajati(Functie == OriceFunctie ? null : Functie, CuInactivi);
                Selectat = Lista.FirstOrDefault(a => a.IdAngajat == idSelectat);
            });
        }

        private void Adauga()
        {
            Ui.Incearca(() => DeschideSiReincarca(new AngajatEditViewModel()));
        }

        private void Modifica()
        {
            Ui.Incearca(() => DeschideSiReincarca(new AngajatEditViewModel(Selectat.IdAngajat)));
        }

        private void CreeazaCont()
        {
            Ui.Incearca(() => DeschideSiReincarca(new ContNouViewModel(Selectat.IdAngajat)));
        }

        private void SchimbaActivarea()
        {
            if (Selectat.Activ)
            {
                string detaliu = Selectat.AreCont ? " Nu se va mai putea loga." : "";
                if (!Ui.Confirma($"Dezactivezi angajatul {Selectat.NumeComplet}?{detaliu}"))
                    return;

                if (Ui.Incearca(() => _service.DezactiveazaAngajat(Selectat.IdAngajat)))
                    Incarca();
            }
            else if (Ui.Incearca(() => _service.ReactiveazaAngajat(Selectat.IdAngajat)))
            {
                if (Selectat.AreCont)
                    Ui.Informeaza("Angajatul este din nou activ. Contul lui se reactivează separat, din fila Conturi.");
                Incarca();
            }
        }

        private void Sterge()
        {
            if (!Ui.Confirma($"Ștergi angajatul {Selectat.NumeComplet}? Ștergerea e doar pentru angajați adăugați din greșeală."))
                return;

            if (Ui.Incearca(() => _service.StergeAngajat(Selectat.IdAngajat)))
                Incarca();
        }

        private void DeschideSiReincarca(FormularViewModel formular)
        {
            if (Ui.DeschideFormular(formular))
                Incarca();
        }
    }
}
