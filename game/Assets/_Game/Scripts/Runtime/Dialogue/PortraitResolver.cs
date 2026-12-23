using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Dialogue
{
    /// <summary>Retrato de um personagem numa expressão. Chave no formato "Personagem_expressao" (ex.: "Daniel_neutro").</summary>
    [Serializable]
    public struct PortraitEntry
    {
        public string key;
        public Sprite sprite;
    }

    /// <summary>
    /// Escolhe o retrato de uma fala: 1) a tag da linha Yarn (<c>#retrato:Daniel_neutro</c>); 2) o padrão do personagem
    /// ("Daniel_neutro"); 3) qualquer retrato do personagem. Sem imagem cadastrada devolve null (o slot some).
    /// Ainda não há arte de retratos: a lista fica vazia e os dois slots ficam ocultos.
    /// </summary>
    public static class PortraitResolver
    {
        public const string DefaultExpression = "neutro";
        public const string TagPrefix = "retrato:";

        public static string KeyFromTags(IEnumerable<string> tags)
        {
            if (tags == null) return null;
            foreach (var t in tags)
                if (t != null && t.StartsWith(TagPrefix, StringComparison.OrdinalIgnoreCase)) return t.Substring(TagPrefix.Length).Trim();
            return null;
        }

        public static Sprite Resolve(IReadOnlyList<PortraitEntry> entries, string character, string tagKey)
        {
            if (entries == null || entries.Count == 0) return null;
            if (!string.IsNullOrEmpty(tagKey)) { var s = Find(entries, tagKey); if (s != null) return s; }
            if (string.IsNullOrEmpty(character)) return null;
            var def = Find(entries, character + "_" + DefaultExpression);
            if (def != null) return def;
            foreach (var e in entries)
                if (e.sprite != null && e.key != null && e.key.StartsWith(character + "_", StringComparison.OrdinalIgnoreCase)) return e.sprite;
            return null;
        }

        static Sprite Find(IReadOnlyList<PortraitEntry> entries, string key)
        {
            foreach (var e in entries)
                if (e.sprite != null && string.Equals(e.key, key, StringComparison.OrdinalIgnoreCase)) return e.sprite;
            return null;
        }
    }
}
