using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Yarn.Unity;

namespace Game.Story
{
    /// <summary>
    /// VariableStorage do Yarn Spinner que lê e grava no StoryState (arquitetura.md, seção Diálogo): a flag tem o mesmo nome
    /// no Yarn ("$cap00_bruna_resposta") e no C# ("cap00_bruna_resposta"). Números do Yarn viram int; bool vira 0/1.
    /// Variáveis ainda não gravadas usam o valor inicial declarado no Yarn (Flags.yarn).
    /// </summary>
    public sealed class StoryVariableStorage : VariableStorageBehaviour
    {
        StoryState _state = new StoryState();

        public StoryState State
        {
            get => _state;
            set => _state = value ?? new StoryState();
        }

        static string Key(string yarnName) => yarnName.StartsWith("$") ? yarnName.Substring(1) : yarnName;

        public override void SetValue(string variableName, string stringValue)
        {
            _state.SetString(Key(variableName), stringValue);
            NotifyVariableChanged(variableName, stringValue);
        }

        public override void SetValue(string variableName, float floatValue)
        {
            _state.SetInt(Key(variableName), (int)floatValue);
            NotifyVariableChanged(variableName, floatValue);
        }

        public override void SetValue(string variableName, bool boolValue)
        {
            _state.SetBool(Key(variableName), boolValue);
            NotifyVariableChanged(variableName, boolValue);
        }

        public override bool Contains(string variableName)
        {
            string k = Key(variableName);
            return _state.HasInt(k) || _state.HasString(k);
        }

        public override bool TryGetValue<T>(string variableName, [NotNullWhen(true)] out T result)
        {
            string k = Key(variableName);
            if (_state.HasInt(k))
            {
                int v = _state.GetInt(k);
                if (typeof(T) == typeof(bool)) { result = (T)(object)(v != 0); return true; }
                if (typeof(T) == typeof(string)) { result = (T)(object)v.ToString(); return true; }
                if (typeof(T).IsAssignableFrom(typeof(float))) { result = (T)(object)(float)v; return true; }
                if (typeof(T) == typeof(int)) { result = (T)(object)v; return true; }
            }
            else if (_state.HasString(k) && typeof(T).IsAssignableFrom(typeof(string)))
            {
                result = (T)(object)_state.GetString(k);
                return true;
            }
            // Ainda não gravada: valor inicial declarado no Yarn
            if (Program != null && Program.TryGetInitialValue<T>(variableName, out result)) return true;
            result = default!;
            return false;
        }

        public override void Clear() => _state.Clear();

        public override void SetAllVariables(Dictionary<string, float> floats, Dictionary<string, string> strings, Dictionary<string, bool> bools, bool clear = true)
        {
            if (clear) Clear();
            foreach (var kv in floats) SetValue(kv.Key, kv.Value);
            foreach (var kv in strings) SetValue(kv.Key, kv.Value);
            foreach (var kv in bools) SetValue(kv.Key, kv.Value);
        }

        public override (Dictionary<string, float>, Dictionary<string, string>, Dictionary<string, bool>) GetAllVariables()
        {
            // O salvamento do jogo lê direto do StoryState; aqui só interessa o que o Yarn precisa.
            return (new Dictionary<string, float>(), new Dictionary<string, string>(), new Dictionary<string, bool>());
        }
    }
}
