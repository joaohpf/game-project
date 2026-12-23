using System.Collections.Generic;
using System.Linq;
using Game.Editor;
using Game.Locations;
using Game.Prologue;
using Game.Props;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>
    /// Casa menor: tamanho, sala de TV removida, móveis sem atravessar parede nem outro móvel,
    /// passagens para o Daniel nos dois andares e o que o jogo lê em execução (divisa da sala, câmera e transparência).
    /// </summary>
    public class Loc01SmallHouseTests : Loc01SceneFixture
    {
        const float Y0 = Loc01Util.UpperFloorY;
        const float Radius = 0.3f, Cell = 0.05f;

        [Test]
        public void casa_menor_tem_uns_10_por_7_metros()
        {
            Assert.AreEqual(10f, Loc01Plan.Width, 0.4f);
            Assert.AreEqual(7f, Loc01Plan.Depth, 0.4f);
            Assert.AreEqual(Loc01Plan.WestX, Find(Loc01StructureBuilder.WallWestName).position.x, 0.001f);
            Assert.AreEqual(2f, Find(Loc01StructureBuilder.WallEastNorthName).position.x, 0.001f, "A parede leste não muda de lugar");
        }

        [Test]
        public void sala_de_tv_do_segundo_andar_nao_existe()
        {
            var upper = Find(Loc01UpperBuilder.UpperFloorName);
            var names = upper.GetComponentsInChildren<Transform>(true).Select(t => t.name).ToArray();
            foreach (var n in new[] { "SalaIntima", "Poltrona", "LuzTV", "LuzSalaIntima", Loc01LivingBuilder.SofaName, Loc01LivingBuilder.TvName })
                Assert.IsFalse(names.Contains(n), n + " ainda no 2º andar");
        }

        // ---------- Móveis ----------

        static readonly string[] Furniture =
        {
            "Geladeira", "BalcaoEsquerdo", "Pia", "Fogao", "BalcaoDireito", "Lixeira", "MesaCozinha", "Cadeira1", "Cadeira2", "Cadeira3", "Cadeira4",
            "Cadeira5", "Cadeira6", "MovelTV", "Sofa", "MesaDeCentro", "Estante", "MesaLateral", "Cabideiro", "PlantaCozinha", "PlantaSala", "PlantaTV",
            "CamaCasal", "GuardaRoupa", "CriadoMudo", "Comoda", "CadeiraRoupa", "CestoDeRoupa", "PlantaQuarto",
            "VasoSanitario", "PiaBanheiro", "Banheira", "ArmarioBanheiro",
            "Escrivaninha", "CadeiraEscritorio", "QuadroDeCortica", "EstanteEscritorio", "PlantaEscritorio", "CaixaArquivo", "AparadorCorredor", "PlantaCorredor", "CestaSapatos"
        };

        static List<Transform> Pieces()
        {
            var all = Object.FindObjectsByType<Transform>().Where(t => Furniture.Contains(t.name)).ToList();
            foreach (var n in Furniture) Assert.IsTrue(all.Any(t => t.name == n), "Móvel não encontrado: " + n);
            return all;
        }

        static Bounds RenderBounds(Transform t)
        {
            var rs = t.GetComponentsInChildren<Renderer>();
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        [Test]
        public void nenhum_movel_atravessa_parede()
        {
            const float tol = 0.02f;
            var wrong = new List<string>();
            foreach (var t in Pieces())
            {
                var b = RenderBounds(t);
                bool up = t.position.y > Y0 - 0.1f;
                float w = up ? Loc01Plan.UpInWest : Loc01Plan.InWest, e = up ? Loc01Plan.UpInEast : Loc01Plan.InEast;
                float s = up ? Loc01Plan.UpInSouth : Loc01Plan.InSouth, n = up ? Loc01Plan.UpInNorth : Loc01Plan.InNorth;
                if (up)
                    foreach (var r in new[] { Loc01Plan.Bedroom, Loc01Plan.Study, Loc01Plan.Bathroom, Loc01Plan.Corridor, Loc01Plan.Hall })
                        if (r.Contains(new Vector2(b.center.x, b.center.z))) { w = r.xMin; e = r.xMax; s = r.yMin; n = r.yMax; }
                if (b.min.x < w - tol || b.max.x > e + tol || b.min.z < s - tol || b.max.z > n + tol)
                    wrong.Add($"{t.name} x {b.min.x:F2}..{b.max.x:F2} z {b.min.z:F2}..{b.max.z:F2} (cômodo x {w:F2}..{e:F2} z {s:F2}..{n:F2})");
            }
            Assert.IsEmpty(wrong, string.Join("\n", wrong));
        }

        [Test]
        public void nenhum_movel_atravessa_outro_movel()
        {
            Physics.SyncTransforms();
            var list = Pieces().Select(t => (t, cols: t.GetComponentsInChildren<BoxCollider>().Where(c => !c.isTrigger).ToArray())).ToList();
            var wrong = new List<string>();
            for (int i = 0; i < list.Count; i++)
                for (int j = i + 1; j < list.Count; j++)
                    foreach (var a in list[i].cols)
                        foreach (var b in list[j].cols)
                        {
                            // cadeira encaixada embaixo do tampo da mesa é normal
                            if (IsTableAndChair(list[i].t.name, list[j].t.name)) continue;
                            if (Physics.ComputePenetration(a, a.transform.position, a.transform.rotation, b, b.transform.position, b.transform.rotation, out _, out float depth) && depth > 0.02f)
                                wrong.Add($"{list[i].t.name} x {list[j].t.name} ({depth:F2} m)");
                        }
            Assert.IsEmpty(wrong, string.Join("\n", wrong));
        }

        static bool IsTableAndChair(string a, string b) => a == "MesaCozinha" && b.StartsWith("Cadeira") || b == "MesaCozinha" && a.StartsWith("Cadeira");

        // ---------- Passagens ----------

        /// <summary>Células que o Daniel (cápsula de 0,3 m) alcança andando a partir de 'start' num andar, por uma grade.</summary>
        static HashSet<Vector2Int> Reach(Vector3 start, float floor)
        {
            var seen = new HashSet<Vector2Int>();
            var first = new Vector2Int(Mathf.RoundToInt(start.x / Cell), Mathf.RoundToInt(start.z / Cell));
            var queue = new Queue<Vector2Int>();
            seen.Add(first);
            queue.Enqueue(first);
            var free = new HashSet<Vector2Int> { first };
            while (queue.Count > 0)
            {
                var c = queue.Dequeue();
                foreach (var d in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                {
                    var next = c + d;
                    if (!seen.Add(next)) continue;
                    var p = new Vector3(next.x * Cell, floor, next.y * Cell);
                    if (p.x < Loc01Plan.WestX || p.x > Loc01Plan.EastX || p.z < Loc01Plan.FrontZ || p.z > Loc01Plan.BackZ) continue;
                    // o degrau de 0,3 m que o CharacterController sobe fica de fora (tapetes)
                    bool hit = Physics.OverlapCapsule(p + Vector3.up * 0.6f, p + Vector3.up * 1.4f, Radius, ~0, QueryTriggerInteraction.Ignore).Any(h => !(h is CharacterController));
                    if (hit) continue;
                    free.Add(next);
                    queue.Enqueue(next);
                }
            }
            return free;
        }

        static void AssertReached(HashSet<Vector2Int> reached, string name, float x, float z, float tolerance = 0.15f) =>
            Assert.IsTrue(reached.Any(c => new Vector2(c.x * Cell - x, c.y * Cell - z).magnitude <= tolerance), "O Daniel não chega: " + name);

        [Test]
        public void daniel_alcanca_porta_geladeira_mesa_de_centro_e_escada()
        {
            Physics.SyncTransforms();
            var reached = Reach(Loc01Plan.DanielStart, 0f);
            AssertReached(reached, "porta leste", Loc01Plan.EastX - 0.4f, 0f);
            AssertReached(reached, "geladeira", Loc01Plan.FridgeTarget.x, Loc01Plan.FridgeTarget.z, 0.35f);
            var table = Find(Loc01LivingBuilder.CoffeeTableName).GetComponentsInChildren<BoxCollider>().First(c => !c.isTrigger).bounds;
            AssertReached(reached, "mesa de centro", table.center.x, table.max.z + 0.35f);
            AssertReached(reached, "pé da escada", Loc01Plan.StairCenterX, Loc01Plan.StairStartZ - 0.45f);
        }

        [Test]
        public void daniel_alcanca_corredor_escritorio_quarto_e_banheiro()
        {
            var doors = Object.FindObjectsByType<DoorInteraction>(FindObjectsSortMode.None).Where(d => !d.IsOpen).ToList();
            try
            {
                foreach (var d in doors) { d.Player = null; d.Toggle(); }
                Physics.SyncTransforms();
                var reached = Reach(new Vector3(Loc01Plan.StairCenterX, 0f, 2f), Y0); // chegada no hall, no topo da escada
                float lane = Loc01Plan.Corridor.center.y;
                AssertReached(reached, "corredor", Loc01Plan.NurseryDoorX, lane);
                AssertReached(reached, "escritório", -2.4f, -1.9f);
                AssertReached(reached, "fundo leste do escritório", 0.4f, -1.9f); // entre a cadeira e a estante dá para passar
                // o centro do quarto é quase todo cama: vale o chão livre a leste dela
                AssertReached(reached, "quarto do casal", -2.4f, 1.9f);
                AssertReached(reached, "banheiro", Loc01Plan.Bathroom.center.x, Loc01Plan.Bathroom.center.y);
            }
            finally { foreach (var d in doors) if (d.IsOpen) d.Toggle(); }
        }

        [Test]
        public void portas_abrem_sem_bater_em_movel()
        {
            Physics.SyncTransforms();
            float w = Loc01DoorBuilder.GapWidth;
            // z do vão e para onde a folha gira (+1 norte, -1 sul)
            foreach (var (x, z, side) in new[] { (Loc01Plan.BedroomDoorX, Loc01Plan.CorridorNorthZ, 1f), (Loc01Plan.BathroomDoorX, Loc01Plan.CorridorSouthZ, -1f), (Loc01Plan.StudyDoorX, Loc01Plan.CorridorSouthZ, -1f) })
            {
                var hinge = new Vector3(x - w / 2f, Y0 + 1f, z + side * 0.1f);
                for (float a = 5f; a <= 90f; a += 5f)
                    for (float d = 0.2f; d <= w - 0.04f; d += 0.1f)
                    {
                        var p = hinge + new Vector3(Mathf.Cos(a * Mathf.Deg2Rad), 0f, side * Mathf.Sin(a * Mathf.Deg2Rad)) * d;
                        var hits = Physics.OverlapBox(p, new Vector3(0.02f, 0.9f, 0.02f), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore)
                            .Where(h => Pieces().Any(f => h.transform.IsChildOf(f))).Select(h => h.transform.parent.name + "/" + h.name).ToArray();
                        Assert.IsEmpty(hits, "Porta em x " + x + " bate em " + string.Join(", ", hits));
                    }
            }
        }

        // ---------- O que o jogo lê em execução ----------

        [Test]
        public void divisa_da_sala_acompanha_a_planta()
        {
            float limit = Object.FindFirstObjectByType<PrologueDirector>().LivingRoomMinX;
            Assert.AreEqual(Loc01Plan.KitchenLivingX, limit, 0.001f);
            Assert.Less(Find(Loc01DanielBuilder.DanielName).position.x, limit, "Já nasceria na sala");
            Assert.Less(Find("AlvoGeladeira").position.x, limit, "Na frente da geladeira ainda é cozinha");
            Assert.Greater(Find(Loc01LivingBuilder.CoffeeTableName).position.x, limit, "A mesa de centro é sala");
            Assert.Greater(1f, limit, "O vão da porta leste é sala");
        }

        [Test]
        public void transparencia_e_camera_acompanham_a_planta()
        {
            var cam = Find(Loc01HouseBuilder.CameraName);
            var fader = new SerializedObject(cam.GetComponent<Game.Cameras.OcclusionFader>());
            Assert.AreEqual(Loc01Plan.FaderBackZ, fader.FindProperty("backZoneZ").floatValue, 0.001f);
            Assert.AreEqual(Loc01Plan.FaderBackX, fader.FindProperty("backZoneX").floatValue, 0.001f);
            foreach (var n in new[] { "ArmarioAltoEsquerdo", "ArmarioAltoDireito", "Coifa" })
                Assert.GreaterOrEqual(RenderBounds(Find(n)).min.z, Loc01Plan.FaderBackZ, n + " pode voltar a ficar transparente");
            var follow = new SerializedObject(cam.GetComponent<Game.Cameras.FollowCamera>());
            Assert.AreEqual(Loc01Plan.WestX - 1f, follow.FindProperty("focusMin").vector3Value.x, 0.001f);
        }
    }
}
