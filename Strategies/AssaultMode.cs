using System;

namespace SpaceDuel.Strategies
{
    // 1,5-szeres tűzerő, fele akkora páncél.
    public class AssaultMode : BattleMode
    {
        public string Name
        {
            get { return "Roham"; }
        }

        public string Description
        {
            get { return "1,5x tűzerő, fele páncél"; }
        }

        public int CalculateDamage(int baseFirepower, int cannonDamage)
        {
            return (int)Math.Round((baseFirepower + cannonDamage) * 1.5);
        }

        public int CalculateArmor(int baseArmor)
        {
            return baseArmor / 2;
        }
    }
}
