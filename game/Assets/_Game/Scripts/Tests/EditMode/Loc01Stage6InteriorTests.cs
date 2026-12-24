using System.Linq;
using Game.Editor;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Etapa 6 da Loc01, parte de dentro: 2º andar mobiliado (escritório, corredor, quarto do casal, banheiro) com colisores e caminho livre da escada.</summary>
    public class Loc01Stage6InteriorTests : Loc01SceneFixture
    {
        const float Y0 = Loc01Util.UpperFloorY;

        [Test]
        public void Study_HasDeskChairBookshelfPlantAndCorkboard()
        {
            foreach (var n in new[] { Loc01UpperStudyBuilder.DeskName, Loc01UpperStudyBuilder.ChairName, Loc01UpperStudyBuilder.BookshelfName, "PlantaEscritorio", Loc01UpperStudyBuilder.BoardName })
            {
                var t = Find(n);
                Assert.IsNotEmpty(t.GetComponentsInChildren<BoxCollider>().Where(c => !c.isTrigger), n + " sem colisor");
                Assert.GreaterOrEqual(t.position.y, Y0 - 0.01f, n + " abaixo do piso do 2º andar");
            }
            Assert.IsNotNull(Find(Loc01UpperStudyBuilder.LaptopName));
            Assert.GreaterOrEqual(Find(Loc01UpperStudyBuilder.BookshelfName).GetComponentsInChildren<Transform>().Count(t => t.name == "Livro"), 20, "Estante com livros");
            Assert.GreaterOrEqual(Find(Loc01UpperStudyBuilder.BoardName).GetComponentsInChildren<Transform>().Count(t => t.name == "FotoBorda"), 5, "Fotos no quadro de cortiça");
            Assert.GreaterOrEqual(Find(Loc01UpperStudyBuilder.BoardName).GetComponentsInChildren<Transform>().Count(t => t.name == "Barbante"), 4, "Barbante no quadro");
        }

        [Test]
        public void EveryUpperRoom_HasItsFurnitureWithColliders()
        {
            // Quarto do casal
            foreach (var n in new[] { Loc01BedroomBuilder.BedName, Loc01BedroomBuilder.WardrobeName, "Comoda" })
                Assert.IsNotNull(Find(n).GetComponentInChildren<BoxCollider>() ?? Find(n).GetComponent<BoxCollider>(), n + " sem colisor");
            foreach (var n in new[] { "AbajurDireita", "QuadroCasamento", "CaixaJoias", "Perfume1", "PlantaQuarto", "LuzAbajurDireita" }) Assert.IsNotNull(Find(n), n);
            foreach (var n in new[] { "CadeiraRoupa", "CestoDeRoupa", "RetratoCasamento", "Perfume2", "CestaSapatos", "RelogioAparador", "RetratoAparador2", "Prancheta", "LivrosEscrivaninha" })
                Assert.IsNull(GameObject.Find(n), n + " devia ter saído");
            Assert.AreEqual(2, Object.FindObjectsByType<Transform>().Count(t => t.name == Loc01BedroomBuilder.NightstandName), "Criados-mudos dos dois lados");
            // Banheiro
            foreach (var n in new[] { "ArmarioBanheiro", "Toalheiro", "ToalhaBanho", "CortinaBox", "VaraBox", "TapeteBanheiro", "EspelhoBanheiro" }) Assert.IsNotNull(Find(n), n);
            // Corredor
            Assert.IsNotNull(Find(Loc01UpperRoomsBuilder.ConsoleName).GetComponent<BoxCollider>());
            Assert.IsNotNull(Find("RetratoAparador1"));
        }

        [Test]
        public void UpperFloor_PathFromStairTopToEveryRoomIsClear()
        {
            // portas fechadas bloqueiam de propósito (E abre): o caminho é checado com todas abertas
            var fechadas = Object.FindObjectsByType<Game.Props.DoorInteraction>(FindObjectsSortMode.None).Where(d => !d.IsOpen).ToList();
            foreach (var d in fechadas) { d.Player = null; d.Toggle(); }
            Physics.SyncTransforms();
            float lane = Loc01Plan.Corridor.center.y;
            // O topo da escada desemboca no hall, que liga ao corredor a leste do guarda-corpo
            var top = new Vector2(Loc01StairBuilder.CenterX, 2f);
            var passage = new Vector2(-6.1f, 2f);
            var corner = new Vector2(-6.1f, lane);
            var routes = new[]
            {
                new[] { top, passage, corner, new Vector2(Loc01Plan.BedroomDoorX, lane), new Vector2(Loc01Plan.BedroomDoorX, 1.3f) },   // quarto do casal
                new[] { corner, new Vector2(Loc01Plan.BathroomDoorX, lane), new Vector2(Loc01Plan.BathroomDoorX, -1.5f) },               // banheiro
                new[] { corner, new Vector2(Loc01Plan.StudyDoorX, lane), new Vector2(Loc01Plan.StudyDoorX, -1.6f) }                      // escritório
            };
            foreach (var route in routes)
                for (int s = 0; s < route.Length - 1; s++)
                {
                    float len = Vector2.Distance(route[s], route[s + 1]);
                    for (float d = 0f; d <= len; d += 0.1f)
                    {
                        var p = Vector2.Lerp(route[s], route[s + 1], d / len);
                        const float radius = 0.38f; // os vãos de porta têm 0,9 m
                        var foot = new Vector3(p.x, Y0 + 0.5f, p.y);
                        var hits = Physics.OverlapCapsule(foot, foot + Vector3.up * 1.0f, radius, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                        Assert.IsEmpty(hits.Select(h => h.name).ToArray(), "Caminho bloqueado em " + p + " (raio " + radius + ")");
                    }
                }
        }

        [Test]
        public void Study_IsClosedByPartitionsWithADoorToTheCorridor_StartingClosed()
        {
            foreach (var n in new[] { "DivEscritorioN1", "DivEscritorioN2", "DivEscritorioO" })
            {
                var d = Find(n);
                var col = d.Find("Colisor").GetComponent<BoxCollider>();
                Assert.AreEqual(Loc01UpperBuilder.WallH, col.size.y, 0.01f, n + ": colisão na altura inteira do andar");
                Assert.IsNotNull(d.Find("Corte"), n + ": sem visual cortado");
                Assert.AreEqual(Loc01Util.CutHeight, d.Find("Corte").localScale.y, 0.001f, n + ": mesma altura de corte das outras divisórias");
            }
            var door = Find(Loc01DoorBuilder.StudyDoorName).GetComponent<Game.Props.DoorInteraction>();
            Assert.IsNotNull(door);
            Assert.IsFalse(door.IsOpen, "Porta do escritório deve começar fechada");
            Assert.IsNotNull(Find(Loc01DoorBuilder.StudyDoorName).Find(Loc01DoorBuilder.PivotName + "/" + Loc01DoorBuilder.LeafName));
            // Mesa, cadeira e quadro estão dentro do escritório
            foreach (var n in new[] { Loc01UpperStudyBuilder.DeskName, Loc01UpperStudyBuilder.ChairName, Loc01UpperStudyBuilder.BoardName })
                Assert.IsTrue(Loc01Plan.Study.Contains(new Vector2(Find(n).position.x, Find(n).position.z)), n + " fora do escritório");
        }

        [Test]
        public void UpperFloor_WarmLightsInEveryRoomAndFurnitureStaysInsideTheHouse()
        {
            foreach (var n in new[] { "LuzEscrivaninha", "LuzAbajur", "LuzAbajurDireita", "LuzHall", "LuzCorredor", "LuzAparador", "LuzBanheiro" })
            {
                var l = Find(n).GetComponent<Light>();
                Assert.IsNotNull(l, n);
                Assert.GreaterOrEqual(l.color.r, l.color.b, n + " não é quente");
            }
            var upper = Find(Loc01UpperBuilder.UpperFloorName);
            foreach (var r in upper.GetComponentsInChildren<Renderer>().Where(r => r.name == "Livro" || r.name == "PastaCaso" || r.name == "PapelSolto"))
                Assert.That(r.bounds.center.y, Is.InRange(Y0, Y0 + 2.2f), r.name + " fora da altura do andar");
        }

        [Test]
        public void interruptor_banheiro_fora_do_vao()
        {
            float half = Loc01DoorBuilder.GapWidth / 2f, door = Loc01Plan.BathroomDoorX;
            var sw = Find(Loc01BathroomRoomName()).GetComponentsInChildren<Transform>().First(t => t.name == "Interruptor");
            float x = sw.position.x;
            // fora do vão e do giro da folha (folha ocupa o vão), com folga de 0,2 m
            Assert.That(x < door - half - 0.2f || x > door + half + 0.2f, "Interruptor do banheiro no vão da porta (x " + x + ")");
            Assert.That(x, Is.InRange(Loc01Plan.Bathroom.xMin, Loc01Plan.Bathroom.xMax), "Interruptor fora da parede do banheiro");
        }

        static string Loc01BathroomRoomName() => Loc01UpperRoomsBuilder.BathroomName;

        [Test]
        public void objetos_banheiro_escritorio_no_comodo_certo()
        {
            // bounds de cada objeto dentro do cômodo (x e z)
            void Dentro(string n, Rect room)
            {
                var rs = Find(n).GetComponentsInChildren<Renderer>();
                Assert.IsNotEmpty(rs, n);
                var b = rs[0].bounds;
                foreach (var r in rs) b.Encapsulate(r.bounds);
                const float tol = 0.05f;
                Assert.That(b.min.x, Is.GreaterThanOrEqualTo(room.xMin - tol), n + " x min");
                Assert.That(b.max.x, Is.LessThanOrEqualTo(room.xMax + tol), n + " x max");
                Assert.That(b.min.z, Is.GreaterThanOrEqualTo(room.yMin - tol), n + " z min");
                Assert.That(b.max.z, Is.LessThanOrEqualTo(room.yMax + tol), n + " z max");
            }
            foreach (var n in new[] { "Saboneteira", "CopoEscova", "Escova", "LixeiraBanheiro", "PapelHigienico", "PiaBanheiro", "VasoSanitario", "Banheira" })
                Dentro(n, Loc01Plan.Bathroom);
            Dentro("CanecaCafe", Loc01Plan.Study);
        }

        [Test]
        public void portas_do_corredor_afastadas()
        {
            var nomes = new[] { Loc01DoorBuilder.BedroomDoorName, Loc01DoorBuilder.NurseryDoorName, Loc01DoorBuilder.BathroomDoorName, Loc01DoorBuilder.StudyDoorName };
            for (int i = 0; i < nomes.Length; i++)
                for (int j = i + 1; j < nomes.Length; j++)
                {
                    var a = Find(nomes[i]).position; var b = Find(nomes[j]).position;
                    Assert.GreaterOrEqual(Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z)), 1.3f, nomes[i] + " perto demais de " + nomes[j]);
                }
        }

        [Test]
        public void corredor_tem_pelo_menos_1m_livre()
        {
            var bounds = Find(Loc01UpperRoomsBuilder.ConsoleName).GetComponent<BoxCollider>().bounds;
            Assert.GreaterOrEqual(Loc01Plan.Corridor.height, 1.0f, "Corredor estreito");
            // o aparador fica na ponta, depois da última porta: não entra na passagem
            Assert.GreaterOrEqual(bounds.min.x, Loc01Plan.NurseryDoorX + Loc01DoorBuilder.GapWidth / 2f + 0.1f, "Aparador no meio do corredor");
        }
    }
}
