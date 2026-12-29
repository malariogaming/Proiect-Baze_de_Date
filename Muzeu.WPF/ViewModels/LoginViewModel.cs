using System;
using Muzeu.Backend;
using Muzeu.Backend.Exceptions;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    public enum ModLogin
    {
        Login,
        Inregistrare,
        PrimulAdmin
    }

    public class LoginViewModel : ViewModelBase
    {
        private readonly AngajatService _conturi = new AngajatService();

        private ModLogin _mod = ModLogin.Login;
        private string _numeUtilizator;
        private string _nume;
        private string _prenume;
        private string _email;
        private string _telefon;

        public LoginViewModel()
        {
            TrimiteCommand = new RelayCommand(Trimite);
            InregistrareCommand = new RelayCommand(() => Mod = ModLogin.Inregistrare);
            InapoiCommand = new RelayCommand(() => Mod = ModLogin.Login);
        }

        /// <summary>Anunță fereastra că utilizatorul s-a autentificat.</summary>
        public event EventHandler Autentificat;

        public RelayCommand TrimiteCommand { get; }
        public RelayCommand InregistrareCommand { get; }
        public RelayCommand InapoiCommand { get; }

        public ModLogin Mod
        {
            get { return _mod; }
            private set
            {
                if (!Seteaza(ref _mod, value))
                    return;

                // toate textele și câmpurile vizibile depind de mod
                OnPropertyChanged(nameof(Titlu));
                OnPropertyChanged(nameof(Explicatie));
                OnPropertyChanged(nameof(TextButon));
                OnPropertyChanged(nameof(EsteLogin));
                OnPropertyChanged(nameof(EsteInregistrare));
                OnPropertyChanged(nameof(EsteContNou));
            }
        }

        public bool EsteLogin => Mod == ModLogin.Login;
        public bool EsteInregistrare => Mod == ModLogin.Inregistrare;
        public bool EsteContNou => Mod != ModLogin.Login;

        public string Titlu
        {
            get
            {
                switch (Mod)
                {
                    case ModLogin.Inregistrare: return "Cont de vizitator";
                    case ModLogin.PrimulAdmin: return "Contul de administrator";
                    default: return "Intră în cont";
                }
            }
        }

        public string Explicatie
        {
            get
            {
                switch (Mod)
                {
                    case ModLogin.Inregistrare:
                        return "Cu un cont poți cumpăra bilete și îți poți urmări rezervările.";
                    case ModLogin.PrimulAdmin:
                        return "Este prima pornire a aplicației. Creează contul care va administra muzeul.";
                    default:
                        return null;   // la login titlul e suficient
                }
            }
        }

        public string TextButon => Mod == ModLogin.Login ? "Intră" : "Creează contul";

        public string NumeUtilizator
        {
            get { return _numeUtilizator; }
            set { Seteaza(ref _numeUtilizator, value); }
        }

        public string Nume
        {
            get { return _nume; }
            set { Seteaza(ref _nume, value); }
        }

        public string Prenume
        {
            get { return _prenume; }
            set { Seteaza(ref _prenume, value); }
        }

        public string Email
        {
            get { return _email; }
            set { Seteaza(ref _email, value); }
        }

        public string Telefon
        {
            get { return _telefon; }
            set { Seteaza(ref _telefon, value); }
        }

        // PasswordBox nu permite binding, deci fereastra completează aceste două proprietăți
        public string Parola { private get; set; }
        public string ConfirmareParola { private get; set; }

        /// <summary>Se apelează după ce fereastra e afișată.</summary>
        public void Porneste()
        {
            Ui.Incearca(() =>
            {
                if (!_conturi.ExistaUtilizatori())
                    Mod = ModLogin.PrimulAdmin;
            });
        }

        private void Trimite()
        {
            bool reusit = Ui.Incearca(() =>
            {
                if (EsteContNou && Parola != ConfirmareParola)
                    throw new MuzeuException("Cele două parole nu sunt la fel.");

                if (Mod == ModLogin.PrimulAdmin)
                {
                    _conturi.CreeazaPrimulAdmin(NumeUtilizator, Parola);
                }
                else if (Mod == ModLogin.Inregistrare)
                {
                    _conturi.InregistreazaVizitator(NumeUtilizator, Parola, new Vizitatori
                    {
                        Nume = Nume,
                        Prenume = Prenume,
                        Email = Email,
                        Telefon = Telefon
                    });
                }

                _conturi.Login(NumeUtilizator, Parola);   // după crearea contului intră direct
            });

            if (reusit)
                Autentificat?.Invoke(this, EventArgs.Empty);
        }
    }
}
