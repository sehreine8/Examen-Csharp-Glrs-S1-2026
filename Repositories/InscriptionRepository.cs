using Examen_Csharp.Data;
using Examen_Csharp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Examen_Csharp.Repositories
{
    public class InscriptionRepository : IInscriptionRepository
    {
        private readonly ApplicationDbContext _context;

        public InscriptionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public void Add(Inscription inscription)
        {
            _context.Inscriptions.Add(inscription);
            _context.SaveChanges();
        }

        public List<Inscription> GetAll()
        {
            return _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Include(i => i.AnneeScolaire)
                .ToList();
        }

        public List<Inscription> GetByClasse(int classeId)
        {
            return _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Include(i => i.AnneeScolaire)
                .Where(i => i.ClasseId == classeId)
                .ToList();
        }
    }
}
