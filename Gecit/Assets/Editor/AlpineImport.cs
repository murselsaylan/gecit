using UnityEngine;
using UnityEditor;
sealed class AlpineImport:AssetPostprocessor {
 void OnPreprocessTexture(){
  if(!assetPath.StartsWith("Assets/Resources/AlpineData/"))return;
  var t=(TextureImporter)assetImporter;
  t.textureType=TextureImporterType.Default;
  t.textureShape=TextureImporterShape.Texture2D;
  t.sRGBTexture=false;
  t.maxTextureSize=4096;
  t.filterMode=FilterMode.Trilinear;
  t.mipmapEnabled=true;
  t.anisoLevel=6;
  t.wrapMode=TextureWrapMode.Repeat;
  if(assetPath.EndsWith(".hdr"))t.wrapModeV=TextureWrapMode.Clamp;
  t.textureCompression=TextureImporterCompression.CompressedHQ;
 }
}
