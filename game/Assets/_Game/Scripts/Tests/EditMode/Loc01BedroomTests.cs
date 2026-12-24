using System.Collections.Generic;
using System.Linq;
using Game.Cameras;
using Game.Editor;
using Game.Props;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Quarto do casal: dá para andar até os móveis e a câmera enxerga o quarto por cima das divisórias.</summary>
    public class Loc01BedroomTests : Loc01SceneFixture
    {
        const float Y0 = Loc01Util.UpperFloorY;
        const float Cell = 0.05f, Radius = 0.4f; // passagem de 0,8 m

        internal static Bounds Solid(string name) => Find(name).GetComponentsInChildren<BoxCollider>().First(c => !c.isTrigger).bounds;

        static HashSet<Vector2Int> Reach(Vector2 start)
        {
            var first = new Vector2Int(Mathf.RoundToInt(start.x / Cell), Mathf.RoundToInt(start.y / Cell));
            var seen = new HashSet<Vector2Int> { first };
            var free = new HashSet<Vector2Int> { first };
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(first);
            var room = Loc01Plan.Bedroom;
            while (queue.Count > 0)
            {
                var c = queue.Dequeue();
                foreach (var d in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                {
                    var next = c + d;
                    if (!seen.Add(next)) continue;
                    var p = new Vector3(next.x * Cell, Y0, next.y * Cell);
                    if (p.x < room.xMin || p.x > room.xMax || p.z < start.y - 0.05f || p.z > room.yMax) continue;
                    if (Physics.CheckCapsule(p + Vector3.up * 0.75f, p + Vector3.up * 1.4f, Radius, ~0, QueryTriggerInteraction.Ignore)) continue;
                    free.Add(next);
                    queue.Enqueue(next);
                }
            }
            return free;
        }

        [Test]
        public void daniel_chega_ate_o_guarda_roupa()
        {
            var doors = Object.FindObjectsByType<DoorInteraction>(FindObjectsSortMode.None).Where(d => !d.IsOpen).ToList();
            try
            {
                foreach (var d in doors) { d.Player = null; d.Toggle(); }
                Physics.SyncTransforms();
                var reached = Reach(new Vector2(Loc01Plan.BedroomDoorX, Loc01Plan.CorridorNorthZ - 0.4f));
                void Arrives(string name, Vector3 spot) => Assert.IsTrue(reached.Any(c => new Vector2(c.x * Cell - spot.x, c.y * Cell - spot.z).magnitude < 0.15f),
                    $"Não chega: {name} ({spot.x:F2}; {spot.z:F2})");

                var wardrobe = Find(Loc01BedroomBuilder.WardrobeName);
                var front = wardrobe.position + wardrobe.forward * (0.31f + 0.45f);
                Arrives("frente do guarda-roupa", front);
                var dresser = Solid("Comoda");
                Arrives("frente da cômoda", new Vector3(dresser.min.x - 0.45f, Y0, dresser.center.z));
                var bed = Solid(Loc01BedroomBuilder.BedName);
                Arrives("lado leste da cama", new Vector3(bed.max.x + 0.45f, Y0, bed.center.z));
                // 0,9 m livres na frente do guarda-roupa
                var hits = Physics.OverlapBox(wardrobe.position + wardrobe.forward * 0.78f + Vector3.up * 1.0f, new Vector3(0.5f, 0.7f, 0.44f), wardrobe.rotation, ~0, QueryTriggerInteraction.Ignore);
                Assert.IsEmpty(hits.Select(h => h.name).ToArray(), "Frente do guarda-roupa ocupada");
            }
            finally { foreach (var d in doors) if (d.IsOpen) d.Toggle(); }
        }

        /// <summary>Paredes, divisórias e a tampa do quarto do bebê. A porta do quarto some sozinha (OcclusionFader).</summary>
        internal static Bounds[] Occluders() =>
            new[] { Loc01UpperBuilder.PartitionsName, Loc01UpperBuilder.NurseryBlockName, Loc01UpperBuilder.UpperFrontCutName }
                .SelectMany(n => Find(n).GetComponentsInChildren<Renderer>())
                .Where(r => r.enabled && r.GetComponentsInParent<Transform>().All(t => t.name != Loc01DoorBuilder.BedroomDoorName))
                .Select(r => r.bounds).ToArray();

        internal static float Visible(Camera cam, Bounds b, Bounds[] walls)
        {
            int seen = 0, total = 0;
            bool eastOpen = !walls.Any(w => w.Contains(new Vector3(b.max.x + 0.08f, b.min.y + 0.3f, b.center.z))); // face encostada na parede não conta
            void Test(Vector3 p)
            {
                total++;
                var view = cam.WorldToViewportPoint(p);
                if (view.z <= 0f || view.x < 0f || view.x > 1f || view.y < 0f || view.y > 1f) return;
                var dir = p - cam.transform.position;
                var ray = new Ray(cam.transform.position, dir.normalized);
                if (!walls.Any(w => w.IntersectRay(ray, out float d) && d < dir.magnitude - 0.02f)) seen++;
            }
            for (int i = 0; i < 9; i++)
                for (int j = 0; j < 9; j++)
                {
                    float u = (i + 0.5f) / 9f, v = (j + 0.5f) / 9f;
                    Test(new Vector3(Mathf.Lerp(b.min.x, b.max.x, u), b.max.y, Mathf.Lerp(b.min.z, b.max.z, v)));  // em cima
                    Test(new Vector3(Mathf.Lerp(b.min.x, b.max.x, u), Mathf.Lerp(b.min.y + 0.05f, b.max.y, v), b.min.z)); // face sul
                    if (eastOpen) Test(new Vector3(b.max.x, Mathf.Lerp(b.min.y + 0.05f, b.max.y, v), Mathf.Lerp(b.min.z, b.max.z, u))); // face leste
                }
            return seen / (float)total;
        }

        [Test]
        public void quarto_do_casal_aparece_da_camera()
        {
            var cam = Find(Loc01HouseBuilder.CameraName).GetComponent<Camera>();
            var follow = cam.GetComponent<FollowCamera>();
            var so = new SerializedObject(follow);
            Vector3 min = so.FindProperty("focusMin").vector3Value, max = so.FindProperty("focusMax").vector3Value;
            var oldPos = cam.transform.position;
            var oldRot = cam.transform.rotation;
            float oldAspect = cam.aspect;
            var wrong = new List<string>();
            try
            {
                cam.aspect = 16f / 9f;
                var walls = Occluders();
                foreach (var (spot, z, x) in new[] { ("na porta", 0.85f, Loc01Plan.BedroomDoorX), ("no meio do quarto", 1.6f, -2.4f) })
                {
                    var daniel = new Vector3(x, Y0, z);
                    follow.PoseFor(FollowCamera.ClampFocus(daniel + Vector3.up * 0.8f, min, max), 1f, 0f, out var pos, out var rot);
                    cam.transform.SetPositionAndRotation(pos, rot);
                    foreach (var name in new[] { Loc01BedroomBuilder.BedName, Loc01BedroomBuilder.WardrobeName, "Comoda" })
                    {
                        float seen = Visible(cam, Solid(name), walls);
                        Debug.Log($"[quarto] {name} com o Daniel {spot}: {seen:P0} visível");
                        if (seen < 0.6f) wrong.Add($"{name} {spot}: {seen:P0}");
                    }
                    cam.transform.SetPositionAndRotation(oldPos, oldRot);
                }
            }
            finally { cam.transform.SetPositionAndRotation(oldPos, oldRot); cam.aspect = oldAspect; }
            Assert.IsEmpty(wrong, string.Join("; ", wrong));
        }
    }
}
