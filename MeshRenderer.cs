using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
namespace Practice;

public class MeshRenderer : Component, IDisposable{
    private readonly Mesh mesh;
    private readonly List<Texture> textures;

    public MeshRenderer(Mesh? mesh, List<Texture> textures){
        if(mesh == null) throw new Exception("Mesh not found");
        this.mesh = mesh;
        this.textures = textures;

        foreach(Texture t in textures){
            t.AddReference();
        }
    }

    public Mesh Mesh{
        get => mesh;
    }

    public override void Render(Shader shader){
        if(Owner == null) throw new Exception("Owner not found");

        Transform? transform = Owner.GetComponent<Transform>();
        if(transform == null){
            throw new InvalidOperationException($"Entity '{Owner.Name}' is missing a Transform.");
        }
        Matrix4 model = transform.GetModelMatrix();

        shader.SetMatrix4("model",model);

        if(textures.Count > 0){
            int diffuseNr = 0;
            int specularNr = 0;

            for(int i = 0; i < textures.Count; i++){
                GL.ActiveTexture(TextureUnit.Texture0 + i);

                string? number = "";
                string? name = textures[i].Type;

                if(name == "texture_diffuse"){
                    number = diffuseNr++.ToString();
                }
                else if(name == "texture_specular"){
                    number = specularNr++.ToString();
                }

                GL.BindTexture(TextureTarget.Texture2D, textures[i].Handle);
                shader.SetInt($"{name}{number}",i);
            }

            GL.ActiveTexture(TextureUnit.Texture0);
        }
        else{
            Texture? defaultTex = TextureManager.DefaultTexture;
            if(defaultTex == null) throw new Exception("Default texture not initialized");
            GL.ActiveTexture(TextureUnit.Texture0);
            GL.BindTexture(TextureTarget.Texture2D, defaultTex.Handle);
            shader.SetInt("texture_diffuse0",0);
        }

        GL.BindVertexArray(mesh.VAO);
        GL.DrawElements(PrimitiveType.Triangles, mesh.IndexCount, DrawElementsType.UnsignedInt,0);

        GL.BindVertexArray(0);
    }

    public void Dispose(){
        foreach(Texture t in textures){
            t.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}
