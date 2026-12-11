using UnityEditor;
using UnityEngine;

// Every new image imports as a crisp pixel-art sprite: 16 pixels = 1 tile, no blur, no compression.
// Only on first import, so anything you change per image in the Inspector sticks.
class PixelArtImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetImporter.importSettingsMissing) return;
        var t = (TextureImporter)assetImporter;
        t.textureType = TextureImporterType.Sprite;
        t.spriteImportMode = SpriteImportMode.Single; // whole image, not trimmed to its pixels, so tiles line up on the grid
        t.spritePixelsPerUnit = 16;
        t.filterMode = FilterMode.Point;
        t.textureCompression = TextureImporterCompression.Uncompressed;
        t.mipmapEnabled = false;
    }
}
