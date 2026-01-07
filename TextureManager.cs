using OpenTK.Graphics.OpenGL4;
using StbImageSharp;
namespace Practice;

public static class TextureManager{
    public static Texture? DefaultTexture {get;private set;}
    private static readonly string? checkerFile = "C:\\Users\\Mus\\Programmering\\OpenTKPractice\\Resources\\Textures\\Tiles012_4K-JPG/Tiles012_4K-JPG_Color.jpg";

    public static void InitializeDefaultTextures(){
        DefaultTexture = CreateDefaultTexture();
    }

    private static Texture CreateDefaultTexture(){
        int handle = GL.GenTexture();

        GL.BindTexture(TextureTarget.Texture2D, handle);

        if(checkerFile == null) throw new ArgumentNullException("Checker file not found");

        using(Stream stream = File.OpenRead(checkerFile)){
            ImageResult image = ImageResult.FromStream(stream,ColorComponents.RedGreenBlueAlpha);

            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);

            GL.TexImage2D(
                    TextureTarget.Texture2D,
                    0,
                    PixelInternalFormat.Rgba,
                    image.Width,
                    image.Height,
                    0,
                    PixelFormat.Rgba,
                    PixelType.UnsignedByte,
                    image.Data
                    );
        };

        GL.BindTexture(TextureTarget.Texture2D,0);
        return new Texture(handle);
    }

    private static readonly Dictionary<string, Texture> LoadedTextures = new();
    private static readonly object lockObj = new();

    public static Texture GetTexture(string? filePath){
        if(filePath == null) throw new ArgumentException("Invalid file path");
        if(LoadedTextures.TryGetValue(filePath, out Texture? texture)){
            texture.AddReference();
            return texture;
        }

        Texture newTexture = Texture.LoadFromFile(filePath);
        newTexture.AddReference();

        LoadedTextures.Add(filePath, newTexture);
        return newTexture;
    }
}
