namespace Practice;

public class BVHNode{
    public AABB Bounds;

    public BVHNode? Left;
    public BVHNode? Right;

    public List<int>? TriangleIndices;
}
