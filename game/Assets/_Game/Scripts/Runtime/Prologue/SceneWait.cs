using System;
using UnityEngine;
using Yarn.Unity;

namespace Game.Prologue
{
    /// <summary>Espera dentro da cena: false se quem espera foi destruído no meio, sem o cancelamento virar erro.</summary>
    public static class SceneWait
    {
        public static async YarnTask<bool> Until(MonoBehaviour owner, Func<bool> done)
        {
            try
            {
                await YarnTask.WaitUntil(done, owner.destroyCancellationToken);
                return true;
            }
            catch (OperationCanceledException)
            {
                return false;
            }
        }
    }
}
