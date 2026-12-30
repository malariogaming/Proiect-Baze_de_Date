using Muzeu.Backend;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>Ecranul ghidului: vede doar tururile lui, fără să le poată modifica.</summary>
    public class TururileMeleViewModel : ListaTururiViewModel
    {
        // un cont nelegat de un angajat nu are tururi (0 nu e Id-ul nimănui)
        public TururileMeleViewModel() : base(Sesiune.UtilizatorCurent.IdAngajat ?? 0)
        {
        }
    }
}
