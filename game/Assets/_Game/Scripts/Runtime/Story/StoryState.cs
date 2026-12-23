using System;
using System.Collections.Generic;

namespace Game.Story
{
    /// <summary>
    /// Estado da história (flags): C# puro, sem MonoBehaviour. Os nomes são os de docs/design/escolhas-e-flags.md, sem o "$"
    /// (no Yarn é <c>$cap00_bruna_resposta</c>, no C# é "cap00_bruna_resposta"). Fonte única: o Yarn lê e grava aqui pelo StoryVariableStorage.
    /// Números (int e bool como 0/1) e textos ficam em tabelas separadas.
    /// </summary>
    public sealed class StoryState
    {
        readonly Dictionary<string, int> _ints = new Dictionary<string, int>();
        readonly Dictionary<string, string> _strings = new Dictionary<string, string>();

        /// <summary>Disparado a cada flag gravada (nome sem "$", novo valor em texto).</summary>
        public event Action<string, object> FlagChanged;

        public void SetInt(string flag, int value)
        {
            _ints[flag] = value;
            FlagChanged?.Invoke(flag, value);
        }

        public int GetInt(string flag, int fallback = 0) => _ints.TryGetValue(flag, out var v) ? v : fallback;
        public bool HasInt(string flag) => _ints.ContainsKey(flag);

        public void SetBool(string flag, bool value) => SetInt(flag, value ? 1 : 0);
        public bool GetBool(string flag) => GetInt(flag) != 0;

        public void SetString(string flag, string value)
        {
            _strings[flag] = value;
            FlagChanged?.Invoke(flag, value);
        }

        public string GetString(string flag, string fallback = "") => _strings.TryGetValue(flag, out var v) ? v : fallback;
        public bool HasString(string flag) => _strings.ContainsKey(flag);

        public void Clear()
        {
            _ints.Clear();
            _strings.Clear();
        }
    }
}
