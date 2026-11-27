using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Data.Models
{
    public class Ingredient
    {
        public int Id { get; set; }
        public string Nom { get; set; }

        // Relation N:M avec Gateau, via la table d'association
        // Les gâteaux (liens) dans lesquelles cet ingrédient est utilisé
        public List<GateauIngredient> GateauIngredients { get; set; } = new List<GateauIngredient>();


        public Ingredient(string nom = "")
        {
            Nom = nom;
        }
    }
}
