using System;
using System.Collections.Generic;
using Muzeu.Backend;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>Un rând din meniu: textul și pagina pe care o deschide.</summary>
    public class ElementMeniu
    {
        public ElementMeniu(string titlu, Func<ViewModelBase> creeazaPagina)
        {
            Titlu = titlu;
            CreeazaPagina = creeazaPagina;
        }

        public string Titlu { get; }
        public Func<ViewModelBase> CreeazaPagina { get; }
    }

    public class MainViewModel : ViewModelBase
    {
        private ElementMeniu _elementSelectat;
        private ViewModelBase _paginaCurenta;

        public MainViewModel()
        {
            var utilizator = Sesiune.UtilizatorCurent;
            NumeUtilizator = utilizator.NumeAfisat;
            Rol = utilizator.Rol == RoluriUtilizator.Admin ? "Administrator" : utilizator.Rol;

            Meniu = ConstruiesteMeniu(utilizator.Rol);
            DelogareCommand = new RelayCommand(Delogheaza);

            ElementSelectat = Meniu[0];
        }

        /// <summary>Anunță fereastra că trebuie să revină la login.</summary>
        public event EventHandler Delogat;

        public string NumeUtilizator { get; }
        public string Rol { get; }
        public List<ElementMeniu> Meniu { get; }
        public RelayCommand DelogareCommand { get; }

        public ElementMeniu ElementSelectat
        {
            get { return _elementSelectat; }
            set
            {
                if (Seteaza(ref _elementSelectat, value) && value != null)
                    PaginaCurenta = value.CreeazaPagina();   // pagină nouă => date proaspete
            }
        }

        public ViewModelBase PaginaCurenta
        {
            get { return _paginaCurenta; }
            private set { Seteaza(ref _paginaCurenta, value); }
        }

        /// <summary>Ce ecrane vede fiecare rol (tabelul din docs/ARCHITECTURE.md).</summary>
        private List<ElementMeniu> ConstruiesteMeniu(string rol)
        {
            var meniu = new List<ElementMeniu>();

            if (rol == RoluriUtilizator.Vizitator)
            {
                // din pagina unei expoziții se poate trece direct la bilete, cu expoziția deja aleasă
                int? expozitieAleasa = null;
                var cumpara = new ElementMeniu("Cumpără bilete", () => new CumparaBileteViewModel(expozitieAleasa));

                meniu.Add(new ElementMeniu("Descoperă expozițiile", () => new DescoperaViewModel(idExpozitie =>
                {
                    expozitieAleasa = idExpozitie;
                    ElementSelectat = cumpara;
                    expozitieAleasa = null;
                })));
                meniu.Add(cumpara);
                meniu.Add(InLucru("Rezervările mele"));
                return meniu;
            }

            bool admin = rol == RoluriUtilizator.Admin;

            meniu.Add(new ElementMeniu("Tablou de bord", () => new TablouDeBordViewModel()));

            if (admin || rol == RoluriUtilizator.Curator)
            {
                meniu.Add(new ElementMeniu("Expoziții", () => new ExpozitiiViewModel()));
                meniu.Add(new ElementMeniu("Artefacte", () => new ArtefacteViewModel()));
            }

            if (admin)
                meniu.Add(new ElementMeniu("Tururi ghidate", () => new TururiViewModel()));

            if (rol == RoluriUtilizator.Ghid)
                meniu.Add(new ElementMeniu("Tururile mele", () => new TururileMeleViewModel()));

            if (admin || rol == RoluriUtilizator.Casier)
            {
                meniu.Add(new ElementMeniu("Rezervări", () => new RezervariViewModel()));
                meniu.Add(new ElementMeniu("Vizitatori", () => new VizitatoriViewModel()));
            }

            if (admin)
                meniu.Add(new ElementMeniu("Angajați și conturi", () => new PersonalViewModel()));

            return meniu;
        }

        // Înlocuit pe rând cu ecranele reale
        private static ElementMeniu InLucru(string titlu)
        {
            return new ElementMeniu(titlu, () => new InLucruViewModel(titlu));
        }

        private void Delogheaza()
        {
            new AngajatService().Delogare();
            Delogat?.Invoke(this, EventArgs.Empty);
        }
    }
}
