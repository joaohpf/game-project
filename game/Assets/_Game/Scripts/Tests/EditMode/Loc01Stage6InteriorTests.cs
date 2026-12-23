using System.Linq;
using Game.Editor;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Etapa 6 da Loc01, parte de dentro: 2º andar mobiliado (sala íntima, escritório, corredor, quartos, banheiro) com colisores e caminho livre da escada.</summary>
    public class Loc01Stage6InteriorTests : Loc01SceneFixture
    {
        const float Y0 = Loc01Util.UpperFloorY;

        [Test]
        public void UpperHall_HasDeskChairSofaArmchairBookshelfTvAndCorkboard()
        {
            foreach (var n in new[] { Loc01UpperStudyBuilder.DeskName, Loc01UpperStudyBuilder.ChairName, Loc01UpperHallBuilder.SofaName, Loc01UpperHallBuilder.ArmchairName, Loc01UpperHallBuilder.BookshelfName, Loc01UpperHallBuilder.CoffeeTableName, Loc01UpperStudyBuilder.BoardName })
            {
                var t = Find(n);
                Assert.IsNotEmpty(t.GetComponentsInChildren<BoxCollider>().Where(c => !c.isTrigger), n + " sem colisor");
                Assert.GreaterOrEqual(t.position.y, Y0 - 0.01f, n + " abaixo do piso do 2º andar");
            }
            Assert.IsNotNull(Find(Loc01UpperHallBuilder.TvName));
            Assert.IsNotNull(Find(Loc01UpperStudyBuilder.LaptopName));
            Assert.GreaterOrEqual(Find(Loc01UpperHallBuilder.BookshelfName).GetComponentsInChildren<Transform>().Count(t => t.name == "Livro"), 20, "Estante com livros");
            Assert.GreaterOrEqual(Find(Loc01UpperStudyBuilder.BoardName).GetComponentsInChildren<Transform>().Count(t => t.name == "FotoBorda"), 5, "Fotos no quadro de cortiça");
            Assert.GreaterOrEqual(Find(Loc01UpperStudyBuilder.BoardName).GetComponentsInChildren<Transform>().Count(t => t.name == "Barbante"), 4, "Barbante no quadro");
        }

        [Test]
        public void UpperHall_MovingBoxesAreFewAndInOneCorner()
        {
            var boxes = Find(Loc01UpperHallBuilder.HallName).GetComponentsInChildren<Transform>().Where(t => t.name.StartsWith("CaixaMudanca") || t.name == "CaixaEmpilhada").ToArray();
            Assert.That(boxes.Length, Is.InRange(1, 5));
            foreach (var b in boxes) Assert.That(b.position.x, Is.GreaterThan(0.5f), "Caixa fora do canto sudeste: " + b.name);
        }

        [Test]
        public void EveryUpperRoom_HasItsFurnitureWithColliders()
        {
            // Quarto do casal
            foreach (var n in new[] { "CadeiraRoupa", "CestoDeRoupa", Loc01BedroomBuilder.BedName, Loc01BedroomBuilder.WardrobeName, "Comoda" })
                Assert.IsNotNull(Find(n).GetComponentInChildren<BoxCollider>() ?? Find(n).GetComponent<BoxCollider>(), n + " sem colisor");
            foreach (var n in new[] { "AbajurDireita", "QuadroCasamento", "RetratoCasamento", "LuzAbajurDireita", "CamisaNoEncosto" }) Assert.IsNotNull(Find(n), n);
            Assert.AreEqual(2, Object.FindObjectsByType<Transform>().Count(t => t.name == Loc01BedroomBuilder.NightstandName), "Criados-mudos dos dois lados");
            // Banheiro
            foreach (var n in new[] { "ArmarioBanheiro", "Toalheiro", "ToalhaBanho", "CortinaBox", "VaraBox", "TapeteBanheiro", "EspelhoBanheiro" }) Assert.IsNotNull(Find(n), n);
            // Corredor
            Assert.IsNotNull(Find(Loc01UpperRoomsBuilder.ConsoleName).GetComponent<BoxCollider>());
            Assert.IsNotNull(Find("RetratoAparador1"));
            // Quartinho do bebê: obra mantida + itens novos
            foreach (var n in new[] { Loc01NurseryBuilder.LadderName, "LonaChao", "BichinhoDePelucia", "MobileBebe", "RoloPapelDeParede", "CaixaBerco", "PainelBerco1", "ManualBerco" }) Assert.IsNotNull(Find(n), n);
        }

        [Test]
        public void UpperFloor_PathFromStairTopToEveryRoomIsClear()
        {
            // portas fechadas bloqueiam de propósito (E abre): o caminho é checado com todas abertas
            var fechadas = Object.FindObjectsByType<Game.Props.DoorInteraction>(FindObjectsSortMode.None).Where(d => !d.IsOpen).ToList();
            foreach (var d in fechadas) { d.Player = null; d.Toggle(); }
            Physics.SyncTransforms();
            float bathX = Loc01DoorBuilder.BathroomDoorX, studyX = Loc01DoorBuilder.StudyDoorX;
            var doors = new[] { new Vector2(-9.75f, 1.4f), new Vector2(-2.75f, 1.4f), new Vector2(bathX, -0.05f), new Vector2(studyX, -0.05f) };
            const float lane = 0.45f; // centro do corredor: divisória do banheiro em z 0,01, aparador a partir de ~0,9 (sobra > 0,8 m)
            // O topo da escada (x -11,2; último degrau em z -0,15) desemboca na ponta oeste do corredor
            var top = new Vector2(Loc01StairBuilder.CenterX, lane);
            var routes = new[]
            {
                new[] { top, new Vector2(-9.75f, lane), new Vector2(-9.75f, 2.3f) },      // quarto do casal
                new[] { top, new Vector2(-2.75f, lane), new Vector2(-2.75f, 2.3f) },      // quartinho do bebê
                new[] { top, new Vector2(bathX, lane), new Vector2(bathX, -0.9f) },       // banheiro
                new[] { top, new Vector2(studyX, lane), new Vector2(studyX, -0.6f) },     // escritório
                new[] { top, new Vector2(-3.3f, lane), new Vector2(-3.3f, -3.0f) }       // sala íntima
            };
            foreach (var route in routes)
                for (int s = 0; s < route.Length - 1; s++)
                {
                    float len = Vector2.Distance(route[s], route[s + 1]);
                    for (float d = 0f; d <= len; d += 0.1f)
                    {
                        var p = Vector2.Lerp(route[s], route[s + 1], d / len);
                        float radius = doors.Any(o => Vector2.Distance(o, p) < 0.6f) ? 0.4f : 0.4f; // os vãos de porta têm 0,9 m
                        var foot = new Vector3(p.x, Y0 + 0.5f, p.y);
                        var hits = Physics.OverlapCapsule(foot, foot + Vector3.up * 1.0f, radius, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                        Assert.IsEmpty(hits.Select(h => h.name).ToArray(), "Caminho bloqueado em " + p + " (raio " + radius + ")");
                    }
                }
        }

        [Test]
        public void Study_IsClosedByPartitionsWithADoorToTheCorridor_StartingClosed()
        {
            foreach (var n in new[] { "DivEscritorioN1", "DivEscritorioN2", "DivEscritorioL" })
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
                Assert.That(Find(n).position.x, Is.InRange(Loc01UpperBuilder.BathroomX1, Loc01UpperBuilder.StudyX1), n + " fora do escritório");
        }

        [Test]
        public void UpperFloor_WarmLightsInEveryRoomAndFurnitureStaysInsideTheHouse()
        {
            foreach (var n in new[] { "LuzSalaIntima", "LuzEscrivaninha", "LuzLuminariaDePe", "LuzAbajurDireita", "LuzCorredor", "LuzAparador", "LuzObra" })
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
            float half = Loc01DoorBuilder.GapWidth / 2f, door = Loc01DoorBuilder.BathroomDoorX;
            var sw = Find(Loc01BathroomRoomName()).GetComponentsInChildren<Transform>().First(t => t.name == "Interruptor");
            float x = sw.position.x;
            // fora do vão e do giro da folha (folha ocupa o vão), com folga de 0,2 m
            Assert.That(x < door - half - 0.2f || x > door + half + 0.2f, "Interruptor do banheiro no vão da porta (x " + x + ")");
            Assert.That(x, Is.InRange(Loc01UpperBuilder.BathroomX0, Loc01UpperBuilder.BathroomX1), "Interruptor fora da parede do banheiro");
        }

        static string Loc01BathroomRoomName() => Loc01UpperRoomsBuilder.BathroomName;

        [Test]
        public void objetos_banheiro_escritorio_no_comodo_certo()
        {
            // bounds de cada objeto dentro do cômodo (x e z)
            void Dentro(string n, float x0, float x1, float z0, float z1)
            {
                var rs = Find(n).GetComponentsInChildren<Renderer>();
                Assert.IsNotEmpty(rs, n);
                var b = rs[0].bounds;
                foreach (var r in rs) b.Encapsulate(r.bounds);
                const float tol = 0.05f;
                Assert.That(b.min.x, Is.GreaterThanOrEqualTo(x0 - tol), n + " x min");
                Assert.That(b.max.x, Is.LessThanOrEqualTo(x1 + tol), n + " x max");
                Assert.That(b.min.z, Is.GreaterThanOrEqualTo(z0 - tol), n + " z min");
                Assert.That(b.max.z, Is.LessThanOrEqualTo(z1 + tol), n + " z max");
            }
            foreach (var n in new[] { "Saboneteira", "CopoEscova", "Escova", "LixeiraBanheiro", "PapelHigienico", "PiaBanheiro", "VasoSanitario", "Banheira" })
                Dentro(n, Loc01UpperBuilder.BathroomX0, Loc01UpperBuilder.BathroomX1, Loc01UpperBuilder.InZ0, -0.05f);
            Dentro("CanecaCafe", Loc01UpperBuilder.BathroomX1, Loc01UpperBuilder.StudyX1, Loc01UpperBuilder.InZ0, -0.05f);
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
            Assert.GreaterOrEqual(bounds.min.z - (-0.05f + Loc01UpperBuilder.PartitionThickness / 2f), 1.0f, "Aparador estreita o corredor");
        }
    }
}
