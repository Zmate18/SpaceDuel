using System;
using SpaceDuel.Singleton;
using SpaceDuel.Strategies;

namespace SpaceDuel.AbstractFactory
{
    public abstract class Starship
    {
        private static readonly Random Rng = new Random();

        private readonly string _name;
        private readonly int _maxHull;
        private int _hull;
        private readonly int _baseFirepower;
        private readonly int _baseArmor;
        private Cannon _equippedCannon;
        private BattleMode _mode;

        protected Starship(string name, int maxHull, int baseFirepower, int baseArmor)
        {
            _name = name;
            _maxHull = maxHull;
            _hull = maxHull;
            _baseFirepower = baseFirepower;
            _baseArmor = baseArmor;
            _mode = new StandardMode();
        }

        public string Name
        {
            get { return _name; }
        }

        public int MaxHull
        {
            get { return _maxHull; }
        }

        public int Hull
        {
            get { return _hull; }
        }

        public int BaseFirepower
        {
            get { return _baseFirepower; }
        }

        public int BaseArmor
        {
            get { return _baseArmor; }
        }

        public Cannon EquippedCannon
        {
            get { return _equippedCannon; }
        }

        public BattleMode Mode
        {
            get { return _mode; }
        }

        public abstract string ClassName { get; }

        public bool IsOperational
        {
            get { return _hull > 0; }
        }

        public void EquipCannon(Cannon cannon)
        {
            _equippedCannon = cannon;
        }

        public void SetBattleMode(BattleMode mode)
        {
            _mode = mode;
        }

        public int CurrentArmor()
        {
            return _mode.CalculateArmor(_baseArmor);
        }

        public void Attack(Starship target)
        {
            int cannonDamage = _equippedCannon != null ? _equippedCannon.Damage : 0;
            int rawDamage = _mode.CalculateDamage(_baseFirepower, cannonDamage);
            rawDamage += Rng.Next(0, 5);
            int finalDamage = Math.Max(1, rawDamage - target.CurrentArmor());
            target.TakeHit(finalDamage);

            string attackText = _equippedCannon != null
                ? _equippedCannon.Shoot(this)
                : $"{_name} nekiront az ellenfélnek";

            CaptainsLog.GetInstance().Log(
                $"{attackText} ({_mode.Name}) -> {target.Name}: -{finalDamage} szerkezeti pont " +
                $"(maradt: {target.Hull}/{target.MaxHull})");
        }

        private void TakeHit(int damage)
        {
            _hull = Math.Max(0, _hull - damage);
        }

        public override string ToString()
        {
            string cannonName = _equippedCannon != null ? _equippedCannon.Name : "nincs";
            return $"{_name} ({ClassName}) – Szerkezet: {_hull}/{_maxHull}, Ágyú: {cannonName}";
        }
    }
}
