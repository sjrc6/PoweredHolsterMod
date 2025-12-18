using System.Collections.Generic;

namespace DuckGame
{
    public sealed class PoweredHolsterMod : Mod, IEngineUpdatable
    {
        private Level _lastLevel;
        private bool _finishedForLevel;

        protected override void OnPostInitialize()
        {
            MonoMain.RegisterEngineUpdatable(this);
        }

        public void PreUpdate()
        {
        }

        public void Update()
        {
            Level current = Level.current;
            if (current == null)
                return;

            if (!ReferenceEquals(current, _lastLevel))
            {
                _lastLevel = current;
                _finishedForLevel = false;
            }

            if (_finishedForLevel)
                return;

            if (Network.isActive && !Network.isServer)
                return;

            GameLevel gameLevel = current as GameLevel;
            if (gameLevel == null)
                return;

            bool allDucksPowered = EnsurePowerHolsters(gameLevel);

            if (GameMode.started && allDucksPowered)
                _finishedForLevel = true;
        }

        public void PostUpdate()
        {
        }

        public void OnDrawLayer(Layer pLayer)
        {
        }

        private static bool EnsurePowerHolsters(Level level)
        {
            List<Duck> ducks = new List<Duck>();
            foreach (Duck duck in level.things[typeof(Duck)])
                ducks.Add(duck);

            if (ducks.Count == 0)
                return false;

            bool allDucksPowered = true;
            foreach (Duck duck in ducks)
            {
                if (duck == null)
                    continue;

                Holster existing = duck.GetEquipment(typeof(Holster)) as Holster;
                if (existing is PowerHolster)
                    continue;

                allDucksPowered = false;
                if (existing != null)
                {
                    duck.Unequip(existing);
                    Level.Remove(existing);
                }

                PowerHolster powerHolster = new PowerHolster(duck.x, duck.y);
                Level.Add(powerHolster);
                duck.Equip(powerHolster, makeSound: false);
            }

            return allDucksPowered;
        }
    }
}
