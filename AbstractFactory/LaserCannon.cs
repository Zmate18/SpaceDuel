using System;

namespace SpaceDuel.AbstractFactory
{
    public class LaserCannon : Cannon
    {
        public LaserCannon() : base("Lézerágyú", 13)
        {
        }

        public override string Shoot(Starship shooter)
        {
            return $"{shooter.Name} lézersorozatot ad le";
        }
    }
}
