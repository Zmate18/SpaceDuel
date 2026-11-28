using System;

namespace SpaceDuel.Strategies
{
    // Kisebb tűzerő, dupla páncél.
    public class ShieldMode : BattleMode
    {
        public string Name
        {
            get { return "Pajzs"; }
        }

        public string Description
        {
            get { return "0,6x tűzerő, dupla páncél"; }
        }

        public int CalculateDamage(int baseFirepower, int cannonDamage)
        {
            return (int)Math.Round((baseFirepower + cannonDamage) * 0.6);
        }

        public int CalculateArmor(int baseArmor)
        {
            return baseArmor * 2;
        }
    }
}
