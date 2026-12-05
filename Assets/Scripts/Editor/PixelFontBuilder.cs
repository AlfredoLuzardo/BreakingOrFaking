using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

// Editor-only: builds crisp bitmap TextMeshPro font assets for the pixel fonts in Assets/Resources/Fonts.
// Each font is rasterised at exactly one texel per font pixel, with no anti-aliasing and point filtering,
// so it never goes blurry. It looks cleanest at whole-number multiples of its pixel size
// (e.g. Jersey 15 at 27, 54, 81, 108). Running it again skips fonts that already have an asset.
public static class PixelFontBuilder
{
    private const string FontFolder = "Assets/Resources/Fonts";
    private const string AssetSuffix = " Bitmap";
    private const int AtlasSize = 512;
    private const int AtlasPadding = 2;
    private const char FirstPrintableAscii = ' ';
    private const char LastPrintableAscii = '~';
    private const string ExtraCharacters = "•°—–‘’“”…€£¢×";

    // Font file name -> pixels per em (the font's own pixel grid).
    private static readonly (string fileName, int pixelsPerEm)[] Fonts =
    {
        ("Jersey15-Regular.ttf", 27),
        ("Jersey20-Regular.ttf", 34),
        ("PressStart2P-Regular.ttf", 8),
        ("Jacquard12-Regular.ttf", 21),
    };

    [MenuItem("Breaking or Faking/Build Pixel Fonts")]
    public static void BuildAll()
    {
        int built = 0;
        foreach ((string fileName, int pixelsPerEm) in Fonts)
        {
            if (Build(fileName, pixelsPerEm))
            {
                built++;
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"Pixel fonts: built {built} bitmap font asset(s) in {FontFolder}.");
    }

    private static bool Build(string fileName, int pixelsPerEm)
    {
        string fontPath = $"{FontFolder}/{fileName}";
        Font font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
        if (font == null)
        {
            Debug.LogError($"Pixel fonts: no font at {fontPath}.");
            return false;
        }

        string assetPath = $"{FontFolder}/{System.IO.Path.GetFileNameWithoutExtension(fileName)}{AssetSuffix}.asset";
        if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath) != null)
        {
            Debug.Log($"Pixel fonts: {assetPath} already exists, skipping. Delete it to rebuild.");
            return false;
        }

        TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(font, pixelsPerEm, AtlasPadding,
            GlyphRenderMode.RASTER, AtlasSize, AtlasSize, AtlasPopulationMode.Dynamic, false);
        if (fontAsset == null)
        {
            Debug.LogError($"Pixel fonts: TextMeshPro could not create a font asset for {fileName}.");
            return false;
        }

        if (!fontAsset.TryAddCharacters(CharacterSet(), out string missing) && !string.IsNullOrEmpty(missing))
        {
            Debug.Log($"Pixel fonts: {fileName} has no glyph for: {missing}");
        }

        // Freeze the atlas so the glyphs (and the point filter) are saved with the asset.
        fontAsset.atlasPopulationMode = AtlasPopulationMode.Static;

        string baseName = System.IO.Path.GetFileNameWithoutExtension(fileName) + AssetSuffix;
        fontAsset.name = baseName;
        Texture2D atlas = fontAsset.atlasTexture;
        atlas.name = baseName + " Atlas";
        atlas.filterMode = FilterMode.Point;
        fontAsset.material.name = baseName + " Material";

        AssetDatabase.CreateAsset(fontAsset, assetPath);
        AssetDatabase.AddObjectToAsset(atlas, fontAsset);
        AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
        EditorUtility.SetDirty(fontAsset);
        return true;
    }

    private static string CharacterSet()
    {
        StringBuilder characters = new StringBuilder();
        for (char c = FirstPrintableAscii; c <= LastPrintableAscii; c++)
        {
            characters.Append(c);
        }

        return characters.Append(ExtraCharacters).ToString();
    }
}
