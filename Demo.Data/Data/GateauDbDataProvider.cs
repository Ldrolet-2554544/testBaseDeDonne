using Demo.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Data.Data
{
    public class GateauDbDataProvider : IGateauDataProvider
    {
        private readonly DemoDbContext _context;

        public GateauDbDataProvider(DemoDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Méthode qui permet de retourner la liste
        /// des gâteaux en ordre croissant.
        /// </summary>
        /// <returns></returns>
        public List<Gateau> GetGateaux()
        {
            return _context.Gateaux
                .OrderBy(g => g.Nom)
                .ToList();
        }

        /// <summary>
        /// Méthode qui permet de retourner la liste
        /// des gâteaux avec leurs clients respectifs 
        /// en ordre croissant.
        /// </summary>
        /// <returns></returns>
        public List<Gateau> GetGateauxAvecClients()
        {
            return _context.Gateaux
                .Include(g => g.Client)
                .OrderBy(g => g.Nom)
                .ToList();
        }

        public List<Gateau> GetGateauxAvecDetails()
        {
            return _context.Gateaux
                .Include(g => g.Client)
                .Include(g => g.GateauIngredients)
                    .ThenInclude(gi => gi.Ingredient)
                .OrderBy(g => g.Nom)
                .ToList();
        }
    }
}
