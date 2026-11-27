using Demo.Data.Models.Types;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Data.Models
{
    // Classe pivot : lien entre un gâteau et un ingrédient
    public class GateauIngredient
    {
        // Clé primaire composée (GateauId, IngredientId) : un même ingrédient une seule fois par gâteau.
        // Les deux clés étrangères forment la clé primaire : elles ne peuvent donc pas être nulles.
        public int GateauId { get; set; }
        public int IngredientId { get; set; }

        // Propriétés de navigation. 
        public Gateau? Gateau { get; set; }
        public Ingredient? Ingredient { get; set; }

        // Attributs d'association : ils appartiennent au couple gâteau-ingrédient
        public double Quantite { get; set; }
        public UniteMesure Unite { get; set; }
    }
}
