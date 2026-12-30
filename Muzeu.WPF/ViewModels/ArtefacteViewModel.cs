using System.Collections.Generic;
using System.Linq;
using Muzeu.Backend;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    public class ArtefacteViewModel : ViewModelBase
    {
        // Variante speciale în filtrul „Locația”; celelalte valori sunt Id-uri de expoziții
        private const int Oriunde = 0;
        private const int InDepozit = -1;
        private const int LaRestaurare = -2;
        private const string OriceStare = "Toate";

        private readonly ArtefactService _service = new ArtefactService();

        private string _cautare;
        private int _idCategorie;
        private string _stare = OriceStare;
        private int _idLocatie = Oriunde;
        private List<ArtefactDto> _artefacte;
        private ArtefactDto _selectat;
        private List<MutareDto> _mutari;
        private List<RestaurareDto> _restaurari;

        public ArtefacteViewModel()
        {
            AdaugaCommand = new RelayCommand(Adauga);
            ModificaCommand = new RelayCommand(Modifica, () => Selectat != null);
            MutaCommand = new RelayCommand(Muta, () => Selectat != null && !Selectat.InRestaurare);
            RestaurareCommand = new RelayCommand(Restaureaza, () => Selectat != null);
            StergeCommand = new RelayCommand(Sterge, () => Selectat != null);

            Stari = new[] { OriceStare }.Concat(StariConservare.Toate).ToList();

            Ui.Incearca(() =>
            {
                Categorii = new List<ItemLista> { new ItemLista { Id = 0, Denumire = "Toate" } };
                Categorii.AddRange(_service.GetCategorii());

                Locatii = new List<ItemLista>
                {
                    new ItemLista { Id = Oriunde, Denumire = "Oriunde" },
                    new ItemLista { Id = InDepozit, Denumire = "În depozit" },
                    new ItemLista { Id = LaRestaurare, Denumire = "În restaurare" }
                };
                Locatii.AddRange(_service.GetExpozitiiPentruMutare());
            });

            Incarca();
        }

        public RelayCommand AdaugaCommand { get; }
        public RelayCommand ModificaCommand { get; }
        public RelayCommand MutaCommand { get; }
        public RelayCommand RestaurareCommand { get; }
        public RelayCommand StergeCommand { get; }

        // ----- filtre: orice schimbare reîncarcă lista -----

        public List<ItemLista> Categorii { get; private set; }
        public List<ItemLista> Locatii { get; private set; }
        public List<string> Stari { get; }

        public string Cautare
        {
            get { return _cautare; }
            set { if (Seteaza(ref _cautare, value)) Incarca(); }
        }

        public int IdCategorie
        {
            get { return _idCategorie; }
            set { if (Seteaza(ref _idCategorie, value)) Incarca(); }
        }

        public string Stare
        {
            get { return _stare; }
            set { if (Seteaza(ref _stare, value)) Incarca(); }
        }

        public int IdLocatie
        {
            get { return _idLocatie; }
            set { if (Seteaza(ref _idLocatie, value)) Incarca(); }
        }

        // ----- lista și artefactul selectat -----

        public List<ArtefactDto> Artefacte
        {
            get { return _artefacte; }
            private set
            {
                Seteaza(ref _artefacte, value);
                OnPropertyChanged(nameof(ListaGoala));
            }
        }

        public bool ListaGoala => Artefacte != null && Artefacte.Count == 0;

        public ArtefactDto Selectat
        {
            get { return _selectat; }
            set
            {
                if (!Seteaza(ref _selectat, value))
                    return;

                IncarcaIstoric();
                OnPropertyChanged(nameof(AreSelectie));
                OnPropertyChanged(nameof(FaraSelectie));
                OnPropertyChanged(nameof(TextRestaurare));
            }
        }

        public bool AreSelectie => Selectat != null;
        public bool FaraSelectie => Selectat == null;

        /// <summary>Același buton începe sau finalizează restaurarea, după starea artefactului.</summary>
        public string TextRestaurare =>
            Selectat != null && Selectat.InRestaurare ? "Finalizează restaurarea" : "Începe restaurarea";

        public List<MutareDto> Mutari
        {
            get { return _mutari; }
            private set { Seteaza(ref _mutari, value); }
        }

        public List<RestaurareDto> Restaurari
        {
            get { return _restaurari; }
            private set { Seteaza(ref _restaurari, value); }
        }

        private void Incarca()
        {
            int? idSelectat = Selectat?.IdArtefact;

            Ui.Incearca(() =>
            {
                var filtru = new FiltruArtefacte
                {
                    Text = Cautare,
                    IdCategorie = IdCategorie == 0 ? (int?)null : IdCategorie,
                    StareConservare = Stare == OriceStare ? null : Stare,
                    DoarDepozit = IdLocatie == InDepozit,
                    DoarInRestaurare = IdLocatie == LaRestaurare,
                    IdExpozitie = IdLocatie > 0 ? IdLocatie : (int?)null
                };

                Artefacte = _service.Cauta(filtru);
                Selectat = Artefacte.FirstOrDefault(a => a.IdArtefact == idSelectat);
            });
        }

        private void IncarcaIstoric()
        {
            if (Selectat == null)
            {
                Mutari = null;
                Restaurari = null;
                return;
            }

            Ui.Incearca(() =>
            {
                Mutari = _service.GetIstoricLocatii(Selectat.IdArtefact);
                Restaurari = _service.GetRestaurari(Selectat.IdArtefact);
            });
        }

        // ----- acțiuni -----

        private void Adauga()
        {
            Ui.Incearca(() => DeschideSiReincarca(new ArtefactEditViewModel()));
        }

        private void Modifica()
        {
            Ui.Incearca(() => DeschideSiReincarca(new ArtefactEditViewModel(Selectat.IdArtefact)));
        }

        private void Muta()
        {
            Ui.Incearca(() => DeschideSiReincarca(new ArtefactMutaViewModel(Selectat)));
        }

        private void Restaureaza()
        {
            Ui.Incearca(() =>
            {
                if (Selectat.InRestaurare)
                    DeschideSiReincarca(new RestaurareFinalizeazaViewModel(Selectat));
                else
                    DeschideSiReincarca(new RestaurareIncepeViewModel(Selectat));
            });
        }

        private void Sterge()
        {
            if (!Ui.Confirma($"Ștergi din evidență artefactul „{Selectat.Denumire}” ({Selectat.CodInventar})?"))
                return;

            if (Ui.Incearca(() => _service.Sterge(Selectat.IdArtefact)))
                Incarca();
        }

        private void DeschideSiReincarca(FormularViewModel formular)
        {
            if (Ui.DeschideFormular(formular))
                Incarca();
        }
    }
}
