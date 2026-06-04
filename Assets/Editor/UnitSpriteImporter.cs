using UnityEditor;

public class UnitSpriteImporter : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if (!assetPath.Contains("/Resources/UnitSprites/")
            && !assetPath.Contains("/Resources/GeneralPortraits/")
            && !assetPath.Contains("/Resources/UI/")
            && !assetPath.Contains("/Resources/Maps/"))
        {
            return;
        }

        TextureImporter importer = assetImporter as TextureImporter;
        if (importer == null)
        {
            return;
        }

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.filterMode = UnityEngine.FilterMode.Bilinear;
        importer.textureCompression = TextureImporterCompression.Compressed;
        importer.maxTextureSize = assetPath.Contains("/Resources/Maps/") ? 2048 : 1024;
        importer.spritePixelsPerUnit = assetPath.Contains("/Resources/Maps/") ? 100f : 1024f;
    }
}
