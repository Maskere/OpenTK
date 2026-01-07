using OpenTK.Mathematics;
namespace Practice;

public struct Triangle{
    public int LocalIndex {get;private set;}
    public Vector3 A;
    public Vector3 B;
    public Vector3 C;

    public Triangle(int index, Vector3 a, Vector3 b, Vector3 c){
        LocalIndex = index;
        A = a;
        B = b;
        C = c;
    }
}
