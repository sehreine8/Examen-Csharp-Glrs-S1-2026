using Examen_Csharp.Data;
using Examen_Csharp.Models;
using Examen_Csharp.Repositories;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace Examen_Csharp.Controllers
{
    public class InscriptionController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IInscriptionRepository _repository;

        public InscriptionController(
            ApplicationDbContext context,
            IInscriptionRepository repository)
        {
            _context = context;
            _repository = repository;
        }

        public IActionResult Index(int? classeId)
        {
            ViewBag.Classes = _context.Classes.ToList();

            if (classeId != null)
                return View(_repository.GetByClasse(classeId.Value));

            return View(_repository.GetAll());
        }

        public IActionResult Create()
        {
            ViewBag.Classes = _context.Classes.ToList();
            ViewBag.Annees = _context.AnneeScolaires
                .Where(a => a.Statut == StatutAnneeScolaire.EnCours)
                .ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(
            string matricule,
            string nom,
            string prenom,
            int classeId,
            int anneeId,
            double montant)
        {
            Etudiant etudiant = new Etudiant
            {
                Matricule = matricule,
                Nom = nom,
                Prenom = prenom
            };

            _context.Etudiants.Add(etudiant);
            _context.SaveChanges();

            Inscription inscription = new Inscription
            {
                Date = DateTime.Now,
                Montant = montant,
                ClasseId = classeId,
                AnneeScolaireId = anneeId,
                EtudiantId = etudiant.Id
            };

            _repository.Add(inscription);

            return RedirectToAction("Index");
        }
    }
}
