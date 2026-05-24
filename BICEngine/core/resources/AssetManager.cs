/******************************************************************************
 *
 *  File: AssetManager.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Caches loaded textures for multiple usages.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using Raylib_cs;
namespace BICEngine.core.resources;


/// <summary>
/// Handles loading textures only once from disk to RAM and GPU memory
/// </summary>
public static class AssetManager
{

    private static readonly Dictionary<string, Texture2D> _textures = [];
    private static string _absolutePath = "";
    private static Texture2D _errorTexture;


    /// <summary>
    /// Sets path to textures
    /// </summary>
    /// <param name="assetsPath">Path to textures</param>
    public static void Init(string assetsPath)
    {
        _errorTexture = GetErrorTexture();
        _absolutePath = assetsPath;
    }

    /// <summary>
    /// Called when the Game is closed, removes all textures data from RAM and GPU
    /// </summary>
    public static void Dispose()
    {
        foreach (Texture2D texture in _textures.Values)
            Raylib.UnloadTexture(texture);
        _textures.Clear();
        Raylib.UnloadTexture(_errorTexture);
    }
    

    /// <summary>
    /// Loads texture to RAM and GPU only once. If the texture was already loaded, returns a reference to
    /// the loaded texture.
    /// </summary>
    /// <param name="relativePath">Path to the texture, relative to AssetManager path</param>
    /// <returns>the texture loaded or a placeholder texture to represent an error to loading</returns>
    public static Texture2D LoadTexture(string relativePath)
    {
        string texturePath = Path.Combine(_absolutePath, relativePath);
        if (_textures.ContainsKey(relativePath))
            return _textures[relativePath];
        Texture2D texture = Raylib.LoadTexture(texturePath);

        if (texture.Id == 0) // texture couldn't be loaded
        {
            return _errorTexture;
        }
        else
        {
            _textures[relativePath] = texture;
            return texture;
        }
    }

    /// <summary>
    /// Loads texture to RAM and GPU only once. If the texture was already loaded, returns a reference to
    /// the loaded texture.
    /// </summary>
    /// <param name="relativePath">relative path to the texture to unload, the path is relative to the AssetManager.assetsPath initialized on AssetManager.Init</param>
    public static void UnloadTexture(string relativePath)
    {
        string texturePath = Path.Combine(_absolutePath, relativePath);
        if (_textures.ContainsKey(relativePath))
        {
            Raylib.UnloadTexture(_textures[relativePath]);
            _textures.Remove(relativePath);
        }
    }

    /// <summary>
    /// Used to represent an error to LoadTexture 
    /// </summary>
    /// <returns>a 2x2 Magenta texture</returns>
    public static Texture2D GetErrorTexture()
    {
        Image image = Raylib.GenImageColor(2, 2, Color.Magenta);
        Texture2D tex = Raylib.LoadTextureFromImage(image);
        Raylib.UnloadImage(image);
        return tex;
    }
}
