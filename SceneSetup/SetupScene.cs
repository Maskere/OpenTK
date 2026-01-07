using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
namespace Practice;

public class SceneSetup{
        static int vaoHandle;
        static int vboHandle;
        static float[] planeVerticies = new float[]{
            -1.0f,0.0f,-1.0f,
            -1.0f,0.0f,1.0f,
            1.0f,0.0f,-1.0f,
            1.0f,0.0f,1.0f
        };

        public static void SetWorldGrid(){
            vaoHandle = GL.GenVertexArray();
            GL.BindVertexArray(vaoHandle);

            vboHandle = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, vboHandle);

            GL.BufferData(BufferTarget.ArrayBuffer,planeVerticies.Length * sizeof(float),
                    planeVerticies, BufferUsageHint.StaticDraw);

            GL.VertexAttribPointer(0,3,VertexAttribPointerType.Float,false, 3 * sizeof(float),0);
            GL.EnableVertexAttribArray(0);

            GL.BindBuffer(BufferTarget.ArrayBuffer,0);
            GL.BindVertexArray(0);
        }

        public static void RenderWorldGrid(Shader gridShader, Matrix4 view, Matrix4 projection, Vector3 cameraPosition){
            if(gridShader == null) return;
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

            GL.Enable(EnableCap.DepthTest);

            GL.DepthFunc(DepthFunction.Lequal);
            GL.DepthMask(false);

            GL.Disable(EnableCap.CullFace);

            gridShader.Use();

            gridShader.SetMatrix4("view", view);
            gridShader.SetMatrix4("projection", projection);
            gridShader.SetVector3("cameraWorldPos", cameraPosition);
            gridShader.SetFloat("gridScale", 1.0f);
            gridShader.SetFloat("subdivisions", 1.0f);

            Color4 majorColor = new(1.0f,1.0f,1.0f,0.1f);
            Color4 minorColor = new(0.5f,0.5f,0.5f,0.1f);

            gridShader.SetVector4("majorColor", majorColor);
            gridShader.SetVector4("minorColor", minorColor);

            GL.BindVertexArray(vaoHandle);
            GL.DrawArrays(PrimitiveType.TriangleStrip,0,4);
            GL.BindVertexArray(0);

            GL.UseProgram(0);
            GL.DepthFunc(DepthFunction.Less);

            GL.DepthMask(true);
        }
}
