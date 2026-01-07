using OpenTK.Graphics.OpenGL4;
namespace Practice;

public class LightShader{
    public void Initialize(int vertexBufferObject,Shader lampShader){
        int vaoLamp = GL.GenVertexArray();

        GL.BindBuffer(BufferTarget.ArrayBuffer, vertexBufferObject);
        int vertexLocation = lampShader.GetAttribLocation("aPos");
        GL.EnableVertexAttribArray(vertexBufferObject);
        GL.VertexAttribPointer(vertexBufferObject,3,VertexAttribPointerType.Float,false, 3 * sizeof(float),0);
    }
}
