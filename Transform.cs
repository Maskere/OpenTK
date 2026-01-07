using OpenTK.Mathematics;
namespace Practice;

public class Transform : Component{
    public Vector3 Position {get;set;} = Vector3.Zero;
    public Quaternion Rotation {get;set;} = Quaternion.Identity;
    public Vector3 Scale {get;set;} = Vector3.One;

    public Transform(Vector3 postion, Quaternion rotation, Vector3 scale){
        Position = postion;
        Rotation = rotation;
        Scale = scale;
    }

    public Matrix4 GetModelMatrix(){
        return Matrix4.CreateTranslation(Position) *
            Matrix4.CreateFromQuaternion(Rotation) *
            Matrix4.CreateScale(Scale);
    }

    public Matrix4 GetInverseModelMatrix(){
        return Matrix4.Invert(GetModelMatrix());
    }
}
