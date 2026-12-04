using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FezGame
{
    internal class HotkeyManager : GameComponent
    {
        private class Hotkey
        {
            private KeyCombo[] KeyCombos;
            public readonly Action Action;
            public Hotkey(Action action, params KeyCombo[] keyCombos)
            {
                this.Action = action;
                Rebind(keyCombos);
            }
            public void Rebind(params KeyCombo[] newKeyCombos)
            {
                KeyCombos = newKeyCombos.ToArray();
            }

            public bool IsPressed()
            {
                bool pressed = false;
                foreach (var combo in KeyCombos)
                {
                    pressed |= combo.IsPressed;
                }
                return pressed;
            }
        }
        private static readonly Dictionary<string, Hotkey> _hotkeys = [];
        private readonly List<Action> _triggeredActions = [];
        private static HotkeyManager Instance;

        public HotkeyManager(Game game) : base(game)
        {
            Instance = this;
        }

        public static void Register(string name, Action action, string keyComboString)
        {
            var keyCombos = keyComboString.Split(",", StringSplitOptions.TrimEntries).Select(s => new KeyCombo(s)).ToArray();
            _hotkeys[name] = new Hotkey(action, keyCombos);
        }
        public static bool TryRebind(string name, params KeyCombo[] newKeyCombos)
        {
            if (_hotkeys.TryGetValue(name, out var hotkey))
            {
                hotkey.Rebind(newKeyCombos);
                return true;
            }
            return false;
        }
        public static void Unregister(string name)
        {
            _hotkeys.Remove(name);
        }

        public override void Update(GameTime gameTime)
        {
            if (Instance != this)
            {
                return;
            }
            _triggeredActions.Clear();
            foreach (var hotkey in _hotkeys.Values)
            {
                if (hotkey.IsPressed())
                {
                    _triggeredActions.Add(hotkey.Action);
                }
            }
            for (int i = 0; i < _triggeredActions.Count; i++)
            {
                _triggeredActions[i].Invoke();
            }
        }
        protected override void Dispose(bool disposing)
        {
            if (Instance == this)
            {
                Instance = null;
                _hotkeys.Clear();
            }
            base.Dispose(disposing);
        }
    }
}
