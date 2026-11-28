using System;

namespace SpaceDuel.AbstractFactory
{
    // Cruiser + PlasmaCannon.
    public class CruiserShipyard : ShipyardFactory
    {
        public override string Description
        {
            get { return "Cirkáló – vastag páncél, sok szerkezeti pont, plazmaágyú"; }
        }

        public override Starship GetStarship(string name)
        {
            return new Cruiser(name);
        }

        public override Cannon GetCannon()
        {
            return new PlasmaCannon();
        }
    }
}
