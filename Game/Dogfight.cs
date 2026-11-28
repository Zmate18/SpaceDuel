using System;
using SpaceDuel.AbstractFactory;
using SpaceDuel.Singleton;
using SpaceDuel.Strategies;

namespace SpaceDuel.Game
{
    public class Dogfight
    {
        private static readonly Random Rng = new Random();

        private readonly Starship _player;
        private readonly Starship _enemy;
        private int _round;

        private readonly BattleMode[] _modes =
        {
            new StandardMode(),
            new AssaultMode(),
            new ShieldMode()
        };

        public Dogfight(Starship player, Starship enemy)
        {
            _player = player;
            _enemy = enemy;
        }

        public void Start()
        {
            Console.WriteLine();
            CaptainsLog.GetInstance().Log($"Az ütközet elkezdődött: {_player.Name} vs. {_enemy.Name}");

            while (_player.IsOperational && _enemy.IsOperational)
            {
                _round++;
                Console.WriteLine();
                Console.WriteLine($">>> {_round}. kör <<<");
                PrintStatus(_player);
                PrintStatus(_enemy);
                Console.WriteLine();

                BattleMode playerMode = ChooseMode();
                _player.SetBattleMode(playerMode);

                BattleMode enemyMode = _modes[Rng.Next(_modes.Length)];
                _enemy.SetBattleMode(enemyMode);

                CaptainsLog.GetInstance().Log(
                    $"{_round}. kör – {_player.Name}: {playerMode.Name}, {_enemy.Name}: {enemyMode.Name}");

                _player.Attack(_enemy);
                if (_enemy.IsOperational)
                {
                    _enemy.Attack(_player);
                }
            }

            Starship winner = _player.IsOperational ? _player : _enemy;
            Console.WriteLine();
            CaptainsLog.GetInstance().Log($"Az ütközet véget ért a(z) {_round}. körben. Győztes: {winner.Name}!");
        }

        private BattleMode ChooseMode()
        {
            Console.WriteLine("Válassz harci módot erre a körre:");
            for (int i = 0; i < _modes.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {_modes[i].Name} ({_modes[i].Description})");
            }

            int choice = ConsoleInput.ReadNumber("Választás", 1, _modes.Length);
            return _modes[choice - 1];
        }

        private static void PrintStatus(Starship ship)
        {
            const int barLength = 20;
            int filled = (int)Math.Round((double)barLength * ship.Hull / ship.MaxHull);
            string bar = new string('|', filled) + new string('.', barLength - filled);
            Console.WriteLine($"  {ship.Name,-12} ({ship.ClassName,-9}) [{bar}] {ship.Hull}/{ship.MaxHull}");
        }
    }
}
