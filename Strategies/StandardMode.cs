using System;

namespace SpaceDuel.Strategies
{
    // Normál tűzerő, normál páncél.
    public class StandardMode : BattleMode
    {
        public string Name
        {
            get { return "Normál"; }
        }

        public string Description
        {
            get { return "normál tűzerő, normál páncél"; }
        }

        public int CalculateDamage(int baseFirepower, int cannonDamage)
        {
            return baseFirepower + cannonDamage;
        }

        public int CalculateArmor(int baseArmor)
        {
            return baseArmor;
        }
    }
}
