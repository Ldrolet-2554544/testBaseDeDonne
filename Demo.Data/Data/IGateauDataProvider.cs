using Demo.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Data.Data
{
    public interface IGateauDataProvider
    {
        List<Gateau> GetGateaux();
        List<Gateau> GetGateauxAvecClients();
        List<Gateau> GetGateauxAvecDetails();

    }
}
