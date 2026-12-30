using Muzeu.Backend.Exceptions;

namespace Muzeu.WPF.Infrastructura
{
    /// <summary>Baza formularelor în care se alege o parolă. Câmpurile sunt completate de ParolaNouaView.</summary>
    public abstract class FormularParolaViewModel : FormularViewModel
    {
        public string Parola { protected get; set; }
        public string ConfirmareParola { protected get; set; }

        protected void VerificaParolele()
        {
            if (Parola != ConfirmareParola)
                throw new MuzeuException("Cele două parole nu sunt la fel.");
        }
    }
}
