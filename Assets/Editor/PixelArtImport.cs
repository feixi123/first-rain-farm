using UnityEditor;
using UnityEngine;

namespace FirstRain.EditorTools
{
    public class PixelArtImport : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Resources/PixelArt/") &&
                !assetPath.StartsWith("Assets/Resources/WorldArt/")) return;
            TextureImporter texture = (TextureImporter)assetImporter;
            texture.filterMode = FilterMode.Point;
            texture.mipmapEnabled = false;
            texture.textureCompression = TextureImporterCompression.Uncompressed;
            texture.alphaIsTransparency = true;
        }
    }
}
