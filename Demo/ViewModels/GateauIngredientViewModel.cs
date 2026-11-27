using Demo.Data.Models;
using Demo.Data.Models.Types;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.ViewModels
{
    public class GateauIngredientViewModel : BaseViewModel
    {
        private readonly GateauIngredient _gateauIngredient;

        public GateauIngredientViewModel(GateauIngredient gateauIngredient)
        {
            _gateauIngredient = gateauIngredient;
        }

        public int IngredientId
        {
            get { return _gateauIngredient.IngredientId; }
        }

        // Navigation : remplie seulement avec ThenInclude
        public string NomIngredient
        {
            get
            {
                if (_gateauIngredient.Ingredient == null)
                {
                    return "(non chargé)";
                }
                return _gateauIngredient.Ingredient.Nom;
            }
        }

        public string Quantite
        {
            get { return $"{_gateauIngredient.Quantite} {UniteAbregee}"; }
        }

        private string UniteAbregee
        {
            get
            {
                switch (_gateauIngredient.Unite)
                {
                    case UniteMesure.Gramme:
                        return "g";
                    case UniteMesure.Millilitre:
                        return "ml";
                    case UniteMesure.CuillereAThe:
                        return "c. à thé";
                    default:
                        return "";
                }
            }
        }
    }
}
