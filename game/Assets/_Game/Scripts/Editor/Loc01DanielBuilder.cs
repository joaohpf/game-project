using System;
using Game.Characters;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Editor
{
    /// <summary>
    /// Daniel igual ao chr_daniel.tscn do Godot: cápsula 0,3 x 1,7, Sprite3D pixel_size 0,0175 (quadro 64x108),
    /// billboard em Y, sem luz (unshaded), filtro nearest, mais a sombra em disco (cilindro 0,38 x 0,01).
    /// A parte comum com a Bruna fica em Loc01SpriteCharacter.
    /// </summary>
    public static class Loc01DanielBuilder
    {
        public const string DanielName = "Daniel";
        public const string SpriteName = Loc01SpriteCharacter.SpriteName;
        public const string SheetPath = "Assets/_Game/Art/Characters/SPR_Daniel_Casa.png";
        public const string WalkSheetPath = "Assets/_Game/Art/Characters/SPR_Daniel_Casa_Andar.png";
        const string ControlsPath = "Assets/_Game/Input/GameControls.inputactions";

        public const float PixelSize = Loc01SpriteCharacter.PixelSize;
        public const float FrameWidthPx = Loc01SpriteCharacter.FrameWidthPx;
        public const float FrameHeightPx = Loc01SpriteCharacter.FrameHeightPx;
        public const float SpriteHeight = Loc01SpriteCharacter.SpriteHeight;
        public const float SpriteWidth = Loc01SpriteCharacter.SpriteWidth;
        // Prólogo: começa na cozinha, a ~2,2 m da frente da geladeira (precisa andar até ela). A escada fica colada na parede oeste (x < -10,7) e a mesa em x -8,3..-7,3, z -2,7..-1,1: a reta câmera-Daniel (câmera a +x,-z) passa longe dos dois e sem móveis; a geladeira fica à esquerda na tela.
        public static readonly Vector3 StartPosition = new Vector3(-9.2f, 0.03f, 3.0f);

        public static GameObject Build(Transform parent)
        {
            var sheet = ConfigureSheet();
            var mat = Loc01SpriteCharacter.CreateMaterial("M_Daniel_Casa", sheet, 0);

            var root = new GameObject(DanielName);
            root.transform.SetParent(parent, false);
            root.transform.position = StartPosition;
            var cc = root.AddComponent<CharacterController>();
            cc.radius = 0.3f;
            cc.height = 1.7f;
            cc.center = new Vector3(0f, 0.85f, 0f);
            cc.skinWidth = 0.02f;
            cc.stepOffset = 0.3f;
            cc.slopeLimit = 45f; // a rampa da escada tem 37,5 graus

            var mr = Loc01SpriteCharacter.BuildSprite(root.transform, mat);
            Loc01SpriteCharacter.BuildShadowBlob(root.transform);

            var ctrl = root.AddComponent<DanielController>();
            var so = new SerializedObject(ctrl);
            so.FindProperty("moveAction").objectReferenceValue = FindAction("Player/Move");
            so.FindProperty("sprintAction").objectReferenceValue = FindAction("Player/Sprint");
            so.FindProperty("spriteRenderer").objectReferenceValue = mr;
            so.FindProperty("walkSheet").objectReferenceValue = Loc01SpriteCharacter.ConfigureSheet(WalkSheetPath);
            so.ApplyModifiedPropertiesWithoutUndo();
            return root;
        }

        /// <summary>Importa a folha com filtro Point, sem mipmap, sem compressão e com borda Clamp (olhos nítidos).</summary>
        public static Texture2D ConfigureSheet() => Loc01SpriteCharacter.ConfigureSheet(SheetPath);

        static InputActionReference FindAction(string name)
        {
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(ControlsPath))
                if (o is InputActionReference r && r.name == name) return r;
            throw new InvalidOperationException("InputActionReference '" + name + "' não encontrada em " + ControlsPath);
        }
    }
}
