using System;
using System.Linq;
using System.Windows;
using Muzeu.Backend.Exceptions;

namespace Muzeu.WPF.Infrastructura
{
    /// <summary>Mesaje către utilizator și tratarea erorilor venite din servicii.</summary>
    public static class Ui
    {
        /// <summary>Rulează acțiunea; dacă apare o eroare, o afișează. Întoarce true dacă a mers.</summary>
        public static bool Incearca(Action actiune)
        {
            try
            {
                actiune();
                return true;
            }
            catch (MuzeuException ex)
            {
                // o regulă încălcată: mesajul e deja scris pentru utilizator
                MessageBox.Show(ex.Message, "Verificați datele", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Operația nu a putut fi terminată.\n\n" + ex.Message, "Eroare",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        /// <summary>Deschide formularul și așteaptă. Întoarce true dacă utilizatorul a salvat.</summary>
        public static bool DeschideFormular(FormularViewModel formular)
        {
            var fereastra = new FormularWindow(formular)
            {
                Owner = Application.Current.Windows.OfType<Window>().FirstOrDefault(f => f.IsActive)
            };
            return fereastra.ShowDialog() == true;
        }

        public static void Informeaza(string mesaj)
        {
            MessageBox.Show(mesaj, "Muzeu", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public static bool Confirma(string intrebare)
        {
            return MessageBox.Show(intrebare, "Confirmare", MessageBoxButton.YesNo, MessageBoxImage.Question)
                   == MessageBoxResult.Yes;
        }
    }
}
