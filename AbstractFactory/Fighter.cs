using System;

namespace SpaceDuel.AbstractFactory
{
    public class Fighter : Starship
    {
        public Fighter(string name) : base(name, maxHull: 95, baseFirepower: 15, baseArmor: 4)
        {
        }

        public override string ClassName
        {
            get { return "Vadászgép"; }
        }
    }
}
