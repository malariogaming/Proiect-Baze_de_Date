using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Muzeu.Backend.DTOs
{
    public class TablouDeBordDto
    {
        // --- azi ---
        public bool DeschisAcum { get; set; }

        /// <summary>Ex. "10:00 - 18:00" sau "Inchis".</summary>
        public string ProgramAzi { get; set; }

        /// <summary>Bilete pentru vizite de azi (neanulate).</summary>
        public int VizitatoriAzi { get; set; }
        public decimal VenitAzi { get; set; }

        // --- luna curenta ---
        /// <summary>De la 1 ale lunii pana azi, inclusiv.</summary>
        public decimal VenitLunaCurenta { get; set; }

        // --- colectie ---
        public int ExpozitiiActive { get; set; }
        public int ArtefacteTotal { get; set; }
        public int ArtefacteInDepozit { get; set; }
        public int ArtefacteInRestaurare { get; set; }

        // --- planificare ---
        /// <summary>Rezervari (Rezervata / Confirmata) pentru momente viitoare.</summary>
        public int RezervariViitoare { get; set; }
        public int TururiUrmatoarele7Zile { get; set; }

        // --- feedback ---
        public decimal? NotaMedie { get; set; }
        public int NrFeedback { get; set; }
    }
}