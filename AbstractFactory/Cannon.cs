using System;

namespace SpaceDuel.AbstractFactory
{
    public abstract class Cannon
    {
        private readonly string _name;
        private readonly int _damage;

        protected Cannon(string name, int damage)
        {
            _name = name;
            _damage = damage;
        }

        public string Name
        {
            get { return _name; }
        }

        public int Damage
        {
            get { return _damage; }
        }

        public abstract string Shoot(Starship shooter);
    }
}
