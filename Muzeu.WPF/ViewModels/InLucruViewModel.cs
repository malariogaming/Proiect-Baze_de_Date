using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>Pagină provizorie pentru ecranele care nu sunt gata.</summary>
    public class InLucruViewModel : ViewModelBase
    {
        public InLucruViewModel(string titlu)
        {
            Titlu = titlu;
        }

        public string Titlu { get; }
    }
}
