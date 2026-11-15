using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Muzeu.Backend.DTOs
{
    public class RaportVenituriDto
    {
        public DateTime De { get; set; }
        public DateTime Pana { get; set; }
        public List<VenitZiDto> Zile { get; set; } = new List<VenitZiDto>();

        public decimal Total => Zile.Sum(z => z.Venit);
        public int NrBilete => Zile.Sum(z => z.NrBilete);
        public decimal MedieZilnica => Zile.Count == 0 ? 0 : Math.Round(Total / Zile.Count, 2);

        public VenitZiDto ZiMaxima => Zile.Where(z => z.Venit > 0).OrderByDescending(z => z.Venit).FirstOrDefault();
    }

    public class VenitZiDto
    {
        public DateTime Zi { get; set; }
        public string NumeZi { get; set; }
        public int NrBilete { get; set; }
        public decimal Venit { get; set; }
    }
}
