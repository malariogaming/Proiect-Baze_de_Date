using System.Collections.Generic;
using System.Linq;
using Muzeu.Backend;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>Conturile de utilizator: ale personalului și ale vizitatorilor.</summary>
    public class ConturiViewModel : ViewModelBase
    {
        private const string OriceRol = "Toate";

        private readonly AngajatService _service = new AngajatService();

        private List<UtilizatorDto> _lista;
        private UtilizatorDto _selectat;
        private string _rol = OriceRol;

        public ConturiViewModel()
        {
            Roluri = new[] { OriceRol }
                .Concat(RoluriUtilizator.Toate)
                .Concat(new[] { RoluriUtilizator.Vizitator })
                .ToList();

            AdaugaCommand = new RelayCommand(Adauga);
            RolCommand = new RelayCommand(SchimbaRolul,
                () => Selectat != null && !EsteContulMeu && Selectat.Rol != RoluriUtilizator.Vizitator);
            ParolaCommand = new RelayCommand(ReseteazaParola, () => Selectat != null);
            ActivareCommand = new RelayCommand(SchimbaActivarea, () => Selectat != null && !EsteContulMeu);

            Incarca();
        }

        public RelayCommand AdaugaCommand { get; }
        public RelayCommand RolCommand { get; }
        public RelayCommand ParolaCommand { get; }
        public RelayCommand ActivareCommand { get; }

        public List<string> Roluri { get; }

        public string Rol
        {
            get { return _rol; }
            set { if (Seteaza(ref _rol, value)) Incarca(); }
        }

        public List<UtilizatorDto> Lista
        {
            get { return _lista; }
            private set
            {
                Seteaza(ref _lista, value);
                OnPropertyChanged(nameof(ListaGoala));
            }
        }

        public bool ListaGoala => Lista != null && Lista.Count == 0;

        public UtilizatorDto Selectat
        {
            get { return _selectat; }
            set
            {
                if (Seteaza(ref _selectat, value))
                    OnPropertyChanged(nameof(TextActivare));
            }
        }

        public string TextActivare => Selectat != null && !Selectat.Activ ? "Reactivează" : "Dezactivează";

        // administratorul nu își poate schimba rolul sau dezactiva propriul cont din greșeală
        private bool EsteContulMeu => Selectat.IdUtilizator == Sesiune.UtilizatorCurent?.IdUtilizator;

        public void Incarca()
        {
            int? idSelectat = Selectat?.IdUtilizator;

            Ui.Incearca(() =>
            {
                Lista = _service.GetUtilizatori()
                    .Where(u => Rol == OriceRol || u.Rol == Rol)
                    .ToList();
                Selectat = Lista.FirstOrDefault(u => u.IdUtilizator == idSelectat);
            });
        }

        private void Adauga()
        {
            Ui.Incearca(() => DeschideSiReincarca(new ContNouViewModel()));
        }

        private void SchimbaRolul()
        {
            Ui.Incearca(() => DeschideSiReincarca(new ContRolViewModel(Selectat)));
        }

        private void ReseteazaParola()
        {
            Ui.Incearca(() =>
            {
                if (Ui.DeschideFormular(new ContParolaViewModel(Selectat)))
                    Ui.Informeaza($"Parola contului „{Selectat.NumeUtilizator}” a fost schimbată.");
            });
        }

        private void SchimbaActivarea()
        {
            if (Selectat.Activ &&
                !Ui.Confirma($"Dezactivezi contul „{Selectat.NumeUtilizator}”? Utilizatorul nu se va mai putea loga."))
                return;

            bool reusit = Ui.Incearca(() =>
            {
                if (Selectat.Activ)
                    _service.DezactiveazaCont(Selectat.IdUtilizator);
                else
                    _service.ReactiveazaCont(Selectat.IdUtilizator);
            });

            if (reusit)
                Incarca();
        }

        private void DeschideSiReincarca(FormularViewModel formular)
        {
            if (Ui.DeschideFormular(formular))
                Incarca();
        }
    }
}
