using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Muzeu.Backend.DTOs;
using Muzeu.Backend.Exceptions;

namespace Muzeu.Backend.Services
{
    public class RaportService
    {
        private const int MaxZilePerioada = 366;

        // =====================================================================
        // TABLOU DE BORD
        // =====================================================================

        public TablouDeBordDto GetTablouDeBord()
        {
            DateTime acum = DateTime.Now;
            DateTime azi = DateTime.Today;
            DateTime maine = azi.AddDays(1);
            DateTime inceputLuna = new DateTime(azi.Year, azi.Month, 1);
            DateTime peste7Zile = azi.AddDays(8);

            var programService = new ProgramService();
            var dto = new TablouDeBordDto
            {
                DeschisAcum = programService.EsteDeschis(acum),
                ProgramAzi = programService.GetProgramPentruData(azi).Ore
            };

            using (var db = DbFactory.Create())
            {
                var bileteAzi = BileteValide(db, azi, maine);
                dto.VizitatoriAzi = bileteAzi.Count();
                dto.VenitAzi = bileteAzi.Sum(b => (decimal?)b.PretAchitat) ?? 0;

                dto.VenitLunaCurenta = BileteValide(db, inceputLuna, maine).Sum(b => (decimal?)b.PretAchitat) ?? 0;

                dto.ExpozitiiActive = db.Expozitii.Count(e => e.DataInceput <= azi && (e.DataSfarsit == null || e.DataSfarsit >= azi));
                dto.ArtefacteTotal = db.Artefacte.Count();
                dto.ArtefacteInDepozit = db.Artefacte.Count(a => a.IdExpozitie == null);
                dto.ArtefacteInRestaurare = db.Restaurari.Count(r => r.DataSfarsit == null);

                dto.RezervariViitoare = db.Vizite.Count(v => v.DataVizita > acum &&
                    (v.Status == StatusuriVizita.Rezervata || v.Status == StatusuriVizita.Confirmata));
                dto.TururiUrmatoarele7Zile = db.TururiGhidate.Count(t => t.DataOraInceput > acum && t.DataOraInceput < peste7Zile);

                dto.NrFeedback = db.Feedback.Count();
                decimal? medie = db.Feedback.Average(f => (decimal?)f.Nota);
                dto.NotaMedie = medie.HasValue ? Math.Round(medie.Value, 2) : (decimal?)null;
            }

            return dto;
        }

        // =====================================================================
        // VENITURI
        // =====================================================================

        public RaportVenituriDto GetVenituri(DateTime de, DateTime pana)
        {
            DateTime start = de.Date;
            DateTime sfarsit = pana.Date;
            VerificaPerioada(start, sfarsit);

            using (var db = DbFactory.Create())
            {
                var dinProcedura = db.sp_VenituriPerioada(start, sfarsit)
                    .ToList()
                    .Where(r => ((DateTime?)r.Zi).HasValue)
                    .ToDictionary(r => ((DateTime?)r.Zi).Value.Date);

                var raport = new RaportVenituriDto { De = start, Pana = sfarsit };

                for (DateTime zi = start; zi <= sfarsit; zi = zi.AddDays(1))
                {
                    dinProcedura.TryGetValue(zi, out var rand);

                    raport.Zile.Add(new VenitZiDto
                    {
                        Zi = zi,
                        NumeZi = ProgramService.NumeZi(ProgramService.ZiSaptamanaDin(zi)),
                        NrBilete = rand == null ? 0 : Convert.ToInt32(rand.NrBilete),
                        Venit = rand == null ? 0 : ((decimal?)rand.Venit ?? 0)
                    });
                }

                return raport;
            }
        }
        public List<StatisticaDto> GetVenituriPeTipBilet(DateTime de, DateTime pana)
        {
            DateTime start = de.Date;
            DateTime sfarsit = pana.Date;
            VerificaPerioada(start, sfarsit);

            using (var db = DbFactory.Create())
            {
                var rezultat = (from b in BileteValide(db, start, sfarsit.AddDays(1))
                                join t in db.TipuriBilet on b.IdTipBilet equals t.IdTipBilet
                                group b by t.Denumire into g
                                select new StatisticaDto
                                {
                                    Eticheta = g.Key,
                                    Numar = g.Count(),
                                    Valoare = g.Sum(x => x.PretAchitat)
                                })
                               .ToList()
                               .OrderByDescending(s => s.Valoare)
                               .ToList();

                CompleteazaProcente(rezultat, s => s.Valoare);
                return rezultat;
            }
        }

        // =====================================================================
        // VIZITATORI
        // =====================================================================
        public List<StatisticaDto> GetVizitatoriPeZileSaptamana(DateTime de, DateTime pana)
        {
            var bilete = IncarcaBileteCuData(de, pana);

            var rezultat = Enumerable.Range(1, 7)
                .Select(z => (byte)z)
                .Select(z => new StatisticaDto
                {
                    Eticheta = ProgramService.NumeZi(z),
                    Numar = bilete.Count(b => ProgramService.ZiSaptamanaDin(b.Data) == z),
                    Valoare = bilete.Where(b => ProgramService.ZiSaptamanaDin(b.Data) == z).Sum(b => b.Pret)
                })
                .ToList();

            CompleteazaProcente(rezultat, s => s.Numar);
            return rezultat;
        }
        public List<StatisticaDto> GetVizitatoriPeOre(DateTime de, DateTime pana)
        {
            var bilete = IncarcaBileteCuData(de, pana);
            if (bilete.Count == 0)
                return new List<StatisticaDto>();

            int primaOra = bilete.Min(b => b.Data.Hour);
            int ultimaOra = bilete.Max(b => b.Data.Hour);

            var rezultat = Enumerable.Range(primaOra, ultimaOra - primaOra + 1)
                .Select(ora => new StatisticaDto
                {
                    Eticheta = $"{ora:00}:00-{ora + 1:00}:00",
                    Numar = bilete.Count(b => b.Data.Hour == ora),
                    Valoare = bilete.Where(b => b.Data.Hour == ora).Sum(b => b.Pret)
                })
                .ToList();

            CompleteazaProcente(rezultat, s => s.Numar);
            return rezultat;
        }

        // =====================================================================
        // EXPOZITII ȘI COLECTIE
        // =====================================================================
        public List<StatisticaExpozitieDto> GetStatisticiExpozitii()
        {
            using (var db = DbFactory.Create())
            {
                return db.vw_StatisticiExpozitii
                    .ToList()   // conversiile se fac în C#, dupa citire
                    .Select(x => new StatisticaExpozitieDto
                    {
                        IdExpozitie = x.IdExpozitie,
                        Titlu = x.Titlu,
                        Tip = x.Tip,
                        Sala = x.Sala,
                        NrArtefacte = Convert.ToInt32(x.NrArtefacte),
                        NrBileteVandute = Convert.ToInt32(x.NrBileteVandute),
                        NotaMedie = (decimal?)x.NotaMedie
                    })
                    .OrderByDescending(x => x.NrBileteVandute)
                    .ThenBy(x => x.Titlu)
                    .ToList();
            }
        }
        public List<StatisticaDto> GetArtefactePeCategorii()
        {
            using (var db = DbFactory.Create())
            {
                var rezultat = db.Categorii
                    .Select(c => new StatisticaDto
                    {
                        Eticheta = c.Denumire,
                        Numar = db.Artefacte.Count(a => a.IdCategorie == c.IdCategorie),
                        Valoare = db.Artefacte.Where(a => a.IdCategorie == c.IdCategorie).Sum(a => a.ValoareEstimata) ?? 0
                    })
                    .ToList()
                    .OrderByDescending(s => s.Numar)
                    .ThenBy(s => s.Eticheta)
                    .ToList();

                CompleteazaProcente(rezultat, s => s.Numar);
                return rezultat;
            }
        }
        public List<StatisticaDto> GetArtefactePeStari()
        {
            using (var db = DbFactory.Create())
            {
                var grupuri = db.Artefacte
                    .GroupBy(a => a.StareConservare)
                    .Select(g => new { Stare = g.Key, Numar = g.Count(), Valoare = g.Sum(a => a.ValoareEstimata) ?? 0 })
                    .ToList();

                var rezultat = StariConservare.Toate
                    .Select(stare => new StatisticaDto
                    {
                        Eticheta = stare,
                        Numar = grupuri.Where(g => g.Stare == stare).Select(g => g.Numar).FirstOrDefault(),
                        Valoare = grupuri.Where(g => g.Stare == stare).Select(g => g.Valoare).FirstOrDefault()
                    })
                    .ToList();

                CompleteazaProcente(rezultat, s => s.Numar);
                return rezultat;
            }
        }

        // =====================================================================
        // FEEDBACK
        // =====================================================================
        public List<StatisticaDto> GetDistributieNote(int? idExpozitie = null)
        {
            using (var db = DbFactory.Create())
            {
                IQueryable<Feedback> q = db.Feedback;
                if (idExpozitie.HasValue)
                {
                    int idE = idExpozitie.Value;
                    q = q.Where(f => f.IdExpozitie == idE);
                }

                var note = q.GroupBy(f => f.Nota)
                            .Select(g => new { Nota = g.Key, Numar = g.Count() })
                            .ToList();

                var rezultat = Enumerable.Range(1, 5)
                    .Select(n => new StatisticaDto
                    {
                        Eticheta = n == 1 ? "1 stea" : $"{n} stele",
                        Numar = note.Where(x => x.Nota == n).Select(x => x.Numar).FirstOrDefault(),
                        Valoare = n
                    })
                    .ToList();

                CompleteazaProcente(rezultat, s => s.Numar);
                return rezultat;
            }
        }

        // =====================================================================
        // METODE AJUTATOARE (private)
        // =====================================================================
        private static IQueryable<Bilete> BileteValide(MuzeuDBDataContext db, DateTime start, DateTime sfarsitExclusiv)
        {
            return from b in db.Bilete
                   join v in db.Vizite on b.IdVizita equals v.IdVizita
                   where v.Status != StatusuriVizita.Anulata &&
                         v.DataVizita >= start && v.DataVizita < sfarsitExclusiv
                   select b;
        }

        private class BiletCuData
        {
            public DateTime Data { get; set; }
            public decimal Pret { get; set; }
        }
        private static List<BiletCuData> IncarcaBileteCuData(DateTime de, DateTime pana)
        {
            DateTime start = de.Date;
            DateTime sfarsit = pana.Date;
            VerificaPerioada(start, sfarsit);
            DateTime sfarsitExclusiv = sfarsit.AddDays(1);

            using (var db = DbFactory.Create())
            {
                return (from b in db.Bilete
                        join v in db.Vizite on b.IdVizita equals v.IdVizita
                        where v.Status != StatusuriVizita.Anulata &&
                              v.DataVizita >= start && v.DataVizita < sfarsitExclusiv
                        select new { v.DataVizita, b.PretAchitat })
                       .ToList()
                       .Select(x => new BiletCuData { Data = x.DataVizita, Pret = x.PretAchitat })
                       .ToList();
            }
        }

        private static void VerificaPerioada(DateTime start, DateTime sfarsit)
        {
            if (sfarsit < start)
                throw new MuzeuException("Data de sfârșit a perioadei nu poate fi înaintea datei de început.");
            if ((sfarsit - start).TotalDays >= MaxZilePerioada)
                throw new MuzeuException($"Perioada poate avea maximum {MaxZilePerioada} de zile.");
        }
        private static void CompleteazaProcente(List<StatisticaDto> randuri, Func<StatisticaDto, decimal> dupa)
        {
            decimal total = randuri.Sum(dupa);
            foreach (var r in randuri)
                r.Procent = total == 0 ? 0 : Math.Round((double)(dupa(r) / total * 100), 1);
        }
    }
}