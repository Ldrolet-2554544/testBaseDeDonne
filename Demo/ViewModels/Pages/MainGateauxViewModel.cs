using Demo.Data.Data;
using Demo.Data.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Demo.ViewModels.Pages
{
    public class MainGateauxViewModel : BaseViewModel
    {
        private readonly IGateauDataProvider _gateauDataProvider;

        public ObservableCollection<GateauViewModel> Gateaux { get; } = new ObservableCollection<GateauViewModel>();

        public MainGateauxViewModel(IGateauDataProvider gateauDataProvider)
        {
            _gateauDataProvider = gateauDataProvider;
        }

        private GateauViewModel? _gateauSelectionne;
        public GateauViewModel? GateauSelectionne
        {
            get => _gateauSelectionne;
            set
            {
                if (_gateauSelectionne != value)
                {
                    _gateauSelectionne = value;
                    RaisePropertyChanged();
                }
            }
        }

        public void ChargerDonnees()
        {
            Gateaux.Clear();
            foreach (Gateau gateau in _gateauDataProvider.GetGateauxAvecDetails())
            {
                Gateaux.Add(new GateauViewModel(gateau));
            }
        }

    }
}
