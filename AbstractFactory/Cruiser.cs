using System;

namespace SpaceDuel.AbstractFactory
{
    public class Cruiser : Starship
    {
        public Cruiser(string name) : base(name, maxHull: 125, baseFirepower: 10, baseArmor: 8)
        {
        }

        public override string ClassName
        {
            get { return "Cirkáló"; }
        }
    }
}
