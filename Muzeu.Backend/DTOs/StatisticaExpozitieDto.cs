using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Muzeu.Backend.DTOs
{
    public class StatisticaExpozitieDto
    {
        public int IdExpozitie { get; set; }
        public string Titlu { get; set; }
        public string Tip { get; set; }
        public string Sala { get; set; }
        public int NrArtefacte { get; set; }
        public int NrBileteVandute { get; set; }

        public decimal? NotaMedie { get; set; }

        public string NotaAfisata => NotaMedie.HasValue ? $"{NotaMedie.Value:0.0} / 5" : "fără note";
    }
}
