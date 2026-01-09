using Examen_Csharp.Models;
using System.Collections.Generic;

namespace Examen_Csharp.Repositories
{
    public interface IInscriptionRepository
    {
        void Add(Inscription inscription);
        List<Inscription> GetAll();
        List<Inscription> GetByClasse(int classeId);
    }
}
