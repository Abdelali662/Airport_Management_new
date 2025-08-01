using Aeroport.Repository;
using aspasp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aspasp.Repository
{
    public interface IAvionRepository : IRepository<Models.Avion>
    {
        // Tu peux ajouter des méthodes spécifiques ici si besoin
    }
}
