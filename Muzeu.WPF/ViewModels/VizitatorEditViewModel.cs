using Muzeu.Backend;
using Muzeu.Backend.Services;
using Muzeu.WPF.Infrastructura;

namespace Muzeu.WPF.ViewModels
{
    /// <summary>Datele unui vizitator. Contul cu parolă și-l face vizitatorul, din ecranul de login.</summary>
    public class VizitatorEditViewModel : FormularViewModel
    {
        private readonly VanzareService _service = new VanzareService();
        private readonly bool _esteNou;

        /// <param name="idVizitator">null = vizitator nou</param>
        public VizitatorEditViewModel(int? idVizitator = null)
        {
            _esteNou = !idVizitator.HasValue;
            Vizitator = _esteNou ? new Vizitatori() : _service.GetVizitatorById(idVizitator.Value);
        }

        public override string TitluFormular => _esteNou ? "Vizitator nou" : "Modifică vizitatorul";
        public Vizitatori Vizitator { get; }

        protected override void Salveaza()
        {
            if (_esteNou)
                _service.AdaugaVizitator(Vizitator);
            else
                _service.ModificaVizitator(Vizitator);
        }
    }
}
