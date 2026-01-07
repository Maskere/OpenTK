using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;

namespace Practice{
    public class Model : IDisposable{
        public Mesh Mesh {get;set;}
        public Vector3 Position {get;set;} = Vector3.Zero;
        public Vector3 Scale {get;set;} = Vector3.One;
        public Quaternion Rotation {get;set;} = Quaternion.Identity;

        public Model(Mesh mesh, Vector3 position){
            Mesh = mesh;
            Position = position;
        }

        public void Dispose(){
        }

        public override string ToString() {
            return $"{Mesh} - {Position} - {Scale} - {Rotation}";
        }
    }
}
