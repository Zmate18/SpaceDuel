using System;

namespace SpaceDuel.Strategies
{
    public interface BattleMode
    {
        string Name { get; }
        string Description { get; }

        int CalculateDamage(int baseFirepower, int cannonDamage);
        int CalculateArmor(int baseArmor);
    }
}
