using Demo.Data.Models;
using Demo.Data.Models.Types;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Demo.ViewModels
{
    public class GateauViewModel : ValidableViewModel
    {
        private readonly Gateau _gateau;

        public GateauViewModel(Gateau gateau)
        {
            _gateau = gateau;
        }

        public int Id => _gateau.Id;

        public string Nom
        {
            get => _gateau.Nom;
            set
            {
                if (_gateau.Nom != value)
                {
                    _gateau.Nom = value;
                    RaisePropertyChanged();
                }
            }
        }

        public TypeGateau Categorie
        {
            get => _gateau.Categorie;
            set
            {
                if (_gateau.Categorie != value)
                {
                    _gateau.Categorie = value;
                    RaisePropertyChanged();
                }
            }
        }

        public decimal Prix
        {
            get => _gateau.Prix;
            set
            {
                if (_gateau.Prix != value)
                {
                    _gateau.Prix = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(PrixFormate));
                    RaisePropertyChanged(nameof(PrixAvecTaxes));
                }
            }
        }

        public decimal PrixAvecTaxes
        {
            get => _gateau.PrixAvecTaxes;
        }

        public DateOnly MeilleureAvant
        {
            get => _gateau.MeilleureAvant;
            set
            {
                if (_gateau.MeilleureAvant != value)
                {
                    _gateau.MeilleureAvant = value;
                    RaisePropertyChanged();
                }
            }
        }


        public string PrixFormate => Prix.ToString("C", new CultureInfo("fr-CA"));

        // Sans Include : on n'a que la clé étrangère, mais pas l'objet
        public string Acheteur
        {
            get
            {
                if (_gateau.Client == null)
                {
                    return "Disponible";
                }
                return $" {_gateau.Client.Prenom} {_gateau.Client.Nom} ";
            }
        }

        public List<GateauIngredientViewModel> Ingredients
        {
            get
            {
                return _gateau.GateauIngredients.Select(gi => new GateauIngredientViewModel(gi)).ToList();
            }
        }
    }
}
