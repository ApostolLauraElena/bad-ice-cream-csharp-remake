using Raylib_cs;

namespace BadIceCream.src.core.resources
{
    public static class AssetManager
    {

        private static readonly Dictionary<string, Texture2D> _textures = [];
        private static string _relativePath = "../../../assets/textures";
        private static string _absolutePath = "";
        private static Texture2D _errorTexture;


        public static void Init()
        {
            _errorTexture = GetErrorTexture();
            _absolutePath = Path.GetFullPath(_relativePath);
        }

        public static void Dispose()
        {
            foreach (Texture2D texture in _textures.Values)
                Raylib.UnloadTexture(texture);
            _textures.Clear();
            Raylib.UnloadTexture(_errorTexture);
        }
        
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

        public static void UnloadTexture(string relativePath)
        {
            string texturePath = Path.Combine(_absolutePath, relativePath);
            if (_textures.ContainsKey(relativePath))
            {
                Raylib.UnloadTexture(_textures[relativePath]);
                _textures.Remove(relativePath);
            }
        }

        public static Texture2D GetErrorTexture()
        {
            Image image = Raylib.GenImageColor(2, 2, Color.Magenta);
            Texture2D tex = Raylib.LoadTextureFromImage(image);
            Raylib.UnloadImage(image);
            return tex;
        }
    }
}
