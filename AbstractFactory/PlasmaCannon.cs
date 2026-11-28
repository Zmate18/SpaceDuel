using System;

namespace SpaceDuel.AbstractFactory
{
    public class PlasmaCannon : Cannon
    {
        public PlasmaCannon() : base("Plazmaágyú", 9)
        {
        }

        public override string Shoot(Starship shooter)
        {
            return $"{shooter.Name} plazmatöltetet lő ki";
        }
    }
}
