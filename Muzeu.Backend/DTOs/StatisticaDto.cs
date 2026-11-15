using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Muzeu.Backend.DTOs
{
    public class StatisticaDto
    {
        public string Eticheta { get; set; }
        public int Numar { get; set; }
        public decimal Valoare { get; set; }

        public double Procent { get; set; }
    }
}
