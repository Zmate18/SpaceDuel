using System;
using SpaceDuel.Singleton;

namespace SpaceDuel.AbstractFactory
{
    public class FleetCommand
    {
        private readonly ShipyardFactory _shipyard;

        public FleetCommand(ShipyardFactory shipyard)
        {
            _shipyard = shipyard;
        }

        public Starship Deploy(string name)
        {
            Starship ship = _shipyard.GetStarship(name);
            Cannon cannon = _shipyard.GetCannon();
            ship.EquipCannon(cannon);

            CaptainsLog.GetInstance().Log($"Hadrendbe állt: {ship}");
            return ship;
        }
    }
}
