using System;

namespace SpaceDuel.AbstractFactory
{
    // Starship + Cannon
    public abstract class ShipyardFactory
    {
        public abstract string Description { get; }

        public abstract Starship GetStarship(string name);
        public abstract Cannon GetCannon();
    }
}
