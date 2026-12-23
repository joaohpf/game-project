using UnityEngine;

namespace Game.Characters
{
    /// <summary>
    /// Ritmo do balanço parado de todos os personagens: um asset só (Settings/IdleBreathing.asset), ajustável no Inspector.
    /// O builder só o cria se não existir, então o ajuste sobrevive à remontagem da cena.
    /// </summary>
    public class IdleBreathing : ScriptableObject
    {
        [SerializeField, Min(0f), UnityEngine.Serialization.FormerlySerializedAs("quadrosPorSegundo")] float framesPerSecond = 6f;

        public float FramesPerSecond => framesPerSecond;
    }
}
