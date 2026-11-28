using System;

namespace SpaceDuel.AbstractFactory
{
    // Fighter + LaserCannon.
    public class FighterShipyard : ShipyardFactory
    {
        public override string Description
        {
            get { return "Vadászgép – nagy tűzerő, gyengébb páncél, lézerágyú"; }
        }

        public override Starship GetStarship(string name)
        {
            return new Fighter(name);
        }

        public override Cannon GetCannon()
        {
            return new LaserCannon();
        }
    }
}
