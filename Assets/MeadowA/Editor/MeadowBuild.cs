using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;
namespace FirstRain.MeadowPreview
{
    public sealed class MeadowImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if(!assetPath.StartsWith("Assets/MeadowA/Resources/MeadowA/")) return;
            var t=(TextureImporter)assetImporter;
            t.textureType=TextureImporterType.Default;
            t.npotScale=TextureImporterNPOTScale.None;
            t.maxTextureSize=4096;
            t.mipmapEnabled=false;
            t.filterMode=FilterMode.Point;
            t.wrapMode=TextureWrapMode.Clamp;
            t.isReadable=assetPath.EndsWith("Cast.png");
            t.alphaIsTransparency=t.isReadable;
            t.textureCompression=TextureImporterCompression.Uncompressed;
        }
    }
    public static class MeadowBuild
    {
        [MenuItem("FirstRain/Build Meadow A Preview")]
        public static void Windows()
        {
            string dir=Path.GetFullPath("Builds/MeadowA");
            Directory.CreateDirectory(dir);
            var settings=new BuildPlayerOptions {
                scenes=new[]{"Assets/MeadowA/MeadowA.unity"},
                locationPathName=Path.Combine(dir,"MeadowA.exe"),
                target=BuildTarget.StandaloneWindows64
            };
            var report=BuildPipeline.BuildPlayer(settings);
            if(report.summary.result!=BuildResult.Succeeded) throw new System.Exception(report.summary.result.ToString());
            Debug.Log("Meadow A build ready: "+dir);
        }
    }
}