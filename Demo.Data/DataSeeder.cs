using Demo.Data.Models;
using Demo.Data.Models.Types;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Data
{
    public class DataSeeder
    {
        private readonly DemoDbContext _context;

        public DataSeeder(DemoDbContext context)
        {
            _context = context;
        }

        public void Seed()
        {
            // Seulement si la table est vide
            if (!_context.Clients.Any())
            {
                // Créer les données initiales 
                List<Client> clients = new List<Client>
                {
                    new Client("Jean", "Dupont", true, gateauPreferee: TypeGateau.Tarte),
                    new Client("Marie", "Martin", false, gateauPreferee: TypeGateau.Entremet),
                    new Client("Pierre", "Bernard", true, gateauPreferee: TypeGateau.Etages),
                    new Client("Sophie", "Petit", false, gateauPreferee: TypeGateau.Tarte),
                    new Client("Luc", "Moreau", true, gateauPreferee: TypeGateau.Design)
                };

                // Ajouter les données initiales au contexte de base de données.
                _context.AddRange(clients);
                _context.SaveChanges();

            }

            // Gâteaux : seulement si la table est vide
            if (!_context.Gateaux.Any())
            {
                // Les clients existent maintenant dans la base, avec leur Id
                List<Client> clients = _context.Clients.OrderBy(c => c.Id).ToList();

                // On associe chaque gâteau au client qui l'a acheté (ClientId),
                // ou null si le gâteau n'est pas vendu.
                List<Gateau> gateaux = new List<Gateau>
                {
                    // Gâteaux vendus (avec clients)
                    new Gateau("Tarte aux fraises", DateOnly.FromDateTime(DateTime.Now.AddDays(3)), TypeGateau.Tarte, 45.99m)
                    {
                        //  On lie le gâteau au client qui l'a acheté via son identifiant, le client doit avoir été ajouté à la BD.
                        ClientId = clients[0].Id
                    },
                    new Gateau("Entremet chocolaté", DateOnly.FromDateTime(DateTime.Now.AddDays(2)), TypeGateau.Entremet, 55.00m)
                    {
                        ClientId = clients[0].Id
                    },
                    new Gateau("Gâteau à étages vanille", DateOnly.FromDateTime(DateTime.Now.AddDays(4)), TypeGateau.Etages, 75.50m)
                    {
                        ClientId = clients[2].Id
                    },
                    new Gateau("Gâteau basique au citron", DateOnly.FromDateTime(DateTime.Now.AddMonths(-4)), TypeGateau.Basique, 35.00m)
                    {
                        ClientId = clients[3].Id
                    },

                    // Gâteaux disponibles (non vendus, ClientId = null)
                    new Gateau("Tarte au citron", DateOnly.FromDateTime(DateTime.Now.AddDays(2)), TypeGateau.Tarte, 29.99m),
                    new Gateau("Gâteau design vanille-amandes", DateOnly.FromDateTime(DateTime.Now.AddDays(3)), TypeGateau.Design, 65.00m),
                    new Gateau("Entremet aux amandes", DateOnly.FromDateTime(DateTime.Now.AddDays(5)), TypeGateau.Entremet, 48.75m)
                };

                _context.Gateaux.AddRange(gateaux);
                _context.SaveChanges();
            }

            // Ingrédients et recettes : seulement si la table est vide
            if (!_context.Ingredients.Any())
            {
                // 1. Les ingrédients
                Ingredient farine = new Ingredient("Farine");
                Ingredient sucre = new Ingredient("Sucre");
                Ingredient oeufs = new Ingredient("Oeufs");
                Ingredient beurre = new Ingredient("Beurre");
                Ingredient chocolat = new Ingredient("Chocolat");
                Ingredient fraises = new Ingredient("Fraises");
                Ingredient creme = new Ingredient("Crème");
                Ingredient vanille = new Ingredient("Vanille");
                Ingredient amandes = new Ingredient("Amandes");
                Ingredient citron = new Ingredient("Citron");

                _context.Ingredients.AddRange(farine, sucre, oeufs, beurre, chocolat,
                    fraises, creme, vanille, amandes, citron);
                // Notez ici qu'on n'a pas encore sauvegardé les ingrédients
                // dans la BD avec _context.SaveChanges();

                // ======================================================================
                // On lie avec les objets (navigations) plutôt qu'avec les Id :
                // les ingrédients ne sont pas encore enregistrés, leur Id vaut 0.
                // Au SaveChanges(), EF insère d'abord les ingrédients, puis remplit
                // GateauId et IngredientId dans chaque lien.
                // ======================================================================

                // 2. Les gâteaux existent déjà dans la base
                Gateau tarteFraises = _context.Gateaux.First(g => g.Nom == "Tarte aux fraises");
                Gateau entremetChocolat = _context.Gateaux.First(g => g.Nom == "Entremet chocolaté");
                Gateau etagesVanille = _context.Gateaux.First(g => g.Nom == "Gâteau à étages vanille");
                Gateau basiqueCitron = _context.Gateaux.First(g => g.Nom == "Gâteau basique au citron");
                Gateau tarteCitron = _context.Gateaux.First(g => g.Nom == "Tarte au citron");
                Gateau designVanilleAmandes = _context.Gateaux.First(g => g.Nom == "Gâteau design vanille-amandes");
                Gateau entremetAmandes = _context.Gateaux.First(g => g.Nom == "Entremet aux amandes");

                // 3. Les liens, avec leurs attributs d'association
                List<GateauIngredient> compositions = new List<GateauIngredient>
                {
                    // Tarte aux fraises
                    new GateauIngredient { Gateau = tarteFraises, Ingredient = farine, Quantite = 250, Unite = UniteMesure.Gramme },
                    new GateauIngredient { Gateau = tarteFraises, Ingredient = sucre, Quantite = 100, Unite = UniteMesure.Gramme },
                    new GateauIngredient { Gateau = tarteFraises, Ingredient = oeufs, Quantite = 2, Unite = UniteMesure.Unite },
                    new GateauIngredient { Gateau = tarteFraises, Ingredient = fraises, Quantite = 500, Unite = UniteMesure.Gramme },

                    // Entremet chocolaté
                    new GateauIngredient { Gateau = entremetChocolat, Ingredient = farine, Quantite = 100, Unite = UniteMesure.Gramme },
                    new GateauIngredient { Gateau = entremetChocolat, Ingredient = sucre, Quantite = 120, Unite = UniteMesure.Gramme },
                    new GateauIngredient { Gateau = entremetChocolat, Ingredient = oeufs, Quantite = 4, Unite = UniteMesure.Unite },
                    new GateauIngredient { Gateau = entremetChocolat, Ingredient = chocolat, Quantite = 200, Unite = UniteMesure.Gramme },
                    new GateauIngredient { Gateau = entremetChocolat, Ingredient = creme, Quantite = 300, Unite = UniteMesure.Millilitre },

                    // Gâteau à étages vanille
                    new GateauIngredient { Gateau = etagesVanille, Ingredient = farine, Quantite = 400, Unite = UniteMesure.Gramme },
                    new GateauIngredient { Gateau = etagesVanille, Ingredient = sucre, Quantite = 300, Unite = UniteMesure.Gramme },
                    new GateauIngredient { Gateau = etagesVanille, Ingredient = oeufs, Quantite = 6, Unite = UniteMesure.Unite },
                    new GateauIngredient { Gateau = etagesVanille, Ingredient = beurre, Quantite = 250, Unite = UniteMesure.Gramme },
                    new GateauIngredient { Gateau = etagesVanille, Ingredient = vanille, Quantite = 2, Unite = UniteMesure.CuillereAThe },

                    // Gâteau basique au citron
                    new GateauIngredient { Gateau = basiqueCitron, Ingredient = farine, Quantite = 200, Unite = UniteMesure.Gramme },
                    new GateauIngredient { Gateau = basiqueCitron, Ingredient = sucre, Quantite = 150, Unite = UniteMesure.Gramme },
                    new GateauIngredient { Gateau = basiqueCitron, Ingredient = oeufs, Quantite = 3, Unite = UniteMesure.Unite },
                    new GateauIngredient { Gateau = basiqueCitron, Ingredient = citron, Quantite = 2, Unite = UniteMesure.Unite },

                    // Tarte au citron
                    new GateauIngredient { Gateau = tarteCitron, Ingredient = farine, Quantite = 200, Unite = UniteMesure.Gramme },
                    new GateauIngredient { Gateau = tarteCitron, Ingredient = sucre, Quantite = 150, Unite = UniteMesure.Gramme },
                    new GateauIngredient { Gateau = tarteCitron, Ingredient = oeufs, Quantite = 3, Unite = UniteMesure.Unite },
                    new GateauIngredient { Gateau = tarteCitron, Ingredient = citron, Quantite = 3, Unite = UniteMesure.Unite },
                    new GateauIngredient { Gateau = tarteCitron, Ingredient = creme, Quantite = 100, Unite = UniteMesure.Millilitre },

                    // Gâteau design vanille-amandes
                    new GateauIngredient { Gateau = designVanilleAmandes, Ingredient = farine, Quantite = 300, Unite = UniteMesure.Gramme },
                    new GateauIngredient { Gateau = designVanilleAmandes, Ingredient = sucre, Quantite = 200, Unite = UniteMesure.Gramme },
                    new GateauIngredient { Gateau = designVanilleAmandes, Ingredient = oeufs, Quantite = 4, Unite = UniteMesure.Unite },
                    new GateauIngredient { Gateau = designVanilleAmandes, Ingredient = vanille, Quantite = 1, Unite = UniteMesure.CuillereAThe },
                    new GateauIngredient { Gateau = designVanilleAmandes, Ingredient = creme, Quantite = 250, Unite = UniteMesure.Millilitre },
                    new GateauIngredient { Gateau = designVanilleAmandes, Ingredient = amandes, Quantite = 100, Unite = UniteMesure.Gramme },

                    // Entremet aux amandes
                    new GateauIngredient { Gateau = entremetAmandes, Ingredient = farine, Quantite = 80, Unite = UniteMesure.Gramme },
                    new GateauIngredient { Gateau = entremetAmandes, Ingredient = sucre, Quantite = 120, Unite = UniteMesure.Gramme },
                    new GateauIngredient { Gateau = entremetAmandes, Ingredient = oeufs, Quantite = 3, Unite = UniteMesure.Unite },
                    new GateauIngredient { Gateau = entremetAmandes, Ingredient = amandes, Quantite = 150, Unite = UniteMesure.Gramme }
                };

                _context.GateauIngredients.AddRange(compositions);
                _context.SaveChanges();
            }

        }
    }
}
