using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;

namespace Practice{
    public class Mesh : IDisposable{
        public string? Name {get;set;}
        public string? FilePath {get;set;}
        private readonly float[] Vertices;
        private readonly uint[] Indices;
        private readonly List<Texture> Textures;

        // public List<Triangle> Triangles {get; private set; } = new();
        // public BVHNode? BVHRoot {get; private set;}

        private int VertexArrayObject;
        private int VertexBufferObject;
        private int ElementBufferObject;

        private int stride;
        public int IndexCount => Indices.Length;
        public int ReferenceCount {get;set;} = 1;

        public Mesh(float[] vertices, uint[] indices, List<Texture> textures, int vertexStrideBytes){
            Vertices = vertices;
            Indices = indices;
            Textures = textures;
            stride = vertexStrideBytes * sizeof(float);

            foreach(Texture t in textures){
                t.AddReference();
            }

            SetupMesh();
        }

        public int VAO{
            get => VertexArrayObject;
        }
        public int VBO{
            get => VertexBufferObject;
        }
        public int EBO{
            get => ElementBufferObject;
        }

        private void SetupMesh(){
            VertexArrayObject = GL.GenVertexArray();
            VertexBufferObject = GL.GenBuffer();
            ElementBufferObject = GL.GenBuffer();

            GL.BindVertexArray(VertexArrayObject);

            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);
            GL.BufferData(BufferTarget.ArrayBuffer, Vertices.Length * sizeof(float),Vertices, BufferUsageHint.StaticDraw);

            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ElementBufferObject);
            GL.BufferData(BufferTarget.ElementArrayBuffer, Indices.Length * sizeof(uint), Indices.ToArray(), BufferUsageHint.StaticDraw);

            // int stride = VertexStrideBytes;

            GL.EnableVertexAttribArray(0);
            GL.VertexAttribPointer(0,3,VertexAttribPointerType.Float, false, stride, 0);

            GL.EnableVertexAttribArray(1);
            GL.VertexAttribPointer(1,2,VertexAttribPointerType.Float, false, stride, 3 * sizeof(float));

            GL.EnableVertexAttribArray(2);
            GL.VertexAttribPointer(2,3,VertexAttribPointerType.Float, false, stride, 5 * sizeof(float));

            if(stride == 16 * sizeof(float)){
                GL.EnableVertexAttribArray(3);
                GL.VertexAttribPointer(3,4, VertexAttribPointerType.Float,false, stride, 8 * sizeof(float));

                GL.EnableVertexAttribArray(4);
                GL.VertexAttribPointer(4,4, VertexAttribPointerType.Float,false, stride, 12 * sizeof(float));
            }

            GL.BindVertexArray(0);
        }

        // public void GenerateTrainglesAndBVH(){
        //     if(BVHRoot != null) return;
        //     Console.WriteLine(BVHRoot);
        //
        //     List<Vector3> positions = new();
        //     for(int i = 0; i < Vertices.Length; i += stride){
        //         positions.Add(new Vector3(Vertices[i], Vertices[i+1],Vertices[i+2]));
        //     }
        //
        //     List<Triangle> triangles = new();
        //
        //     for(int i = 0; i < Indices.Length; i += 3){
        //         int triangleListIndex = i/3;
        //         triangles.Add(new Triangle(triangleListIndex,positions[(int)Indices[i]],positions[(int)Indices[i+1]], positions[(int)Indices[i+2]]));
        //     }
        //
        //     Triangles = triangles;
        //     BVHRoot = BuildBVH(Triangles);
        // }
        //
        // private BVHNode BuildBVH(List<Triangle> triangles){
        //     BVHNode node = new();
        //     node.Bounds = AABB.CreateBoundingBox(triangles);
        //
        //     if(triangles.Count <= 4){
        //         node.TriangleIndices = new List<int>(triangles.Select(t => t.LocalIndex));
        //         return node;
        //     }
        //
        //     Vector3 extent = node.Bounds.Max - node.Bounds.Min;
        //
        //     int splitAxis = 0;
        //     if(extent.Y > extent.X && extent.Y > extent.Z) splitAxis = 1;
        //     if(extent.Z > extent.X && extent.Z > extent.Y) splitAxis = 2;
        //
        //     triangles.Sort((a,b) => {
        //             float aCentroid = (a.A[splitAxis] + a.B[splitAxis] + a.C[splitAxis]) / 3f;
        //             float bCentroid = (b.A[splitAxis] + b.B[splitAxis] + b.C[splitAxis]) / 3f;
        //             return aCentroid.CompareTo(bCentroid);
        //             });
        //
        //     int left = 0; int right = triangles.Count - 1;
        //     // int midPoint = triangles.Count / 2;
        //     int midPoint = left + (right - left) / 2;
        //
        //     List<Triangle> leftTriangles = triangles.GetRange(0, midPoint);
        //     List<Triangle> rightTriangles = triangles.GetRange(midPoint, triangles.Count - midPoint);
        //
        //     node.Left = BuildBVH(leftTriangles);
        //     node.Right = BuildBVH(rightTriangles);
        //
        //     return node;
        // }
        //
        // public Vector3? IntersectBVH(Ray ray, BVHNode? node){
        //     if(node == null) return null;
        //
        //     if(!node.Bounds.Intersects(ray)) return null;
        //
        //     if(node.TriangleIndices != null){
        //         Vector3? closestHit = null;
        //         float minDistance = float.MaxValue;
        //
        //         foreach(int index in node.TriangleIndices){
        //             Triangle tri = Triangles[index];
        //             Vector3? hitPoint = ray.TriangleIntersect(tri);
        //
        //             if(hitPoint.HasValue){
        //                 float distance = Vector3.DistanceSquared(ray.Origin, hitPoint.Value);
        //                 if(distance < minDistance){
        //                     minDistance = distance;
        //                     closestHit = hitPoint.Value;
        //                 }
        //             }
        //         }
        //         return closestHit;
        //     }
        //
        //     float tLeft = node.Left != null ? node.Left.Bounds.GetintersectionDistance(ray) : float.MaxValue;
        //     float tRight = node.Right != null ? node.Right.Bounds.GetintersectionDistance(ray) : float.MaxValue;
        //
        //     BVHNode? first = (tLeft < tRight) ? node.Left : node.Right;
        //     BVHNode? second = (tLeft < tRight) ? node.Right : node.Left;
        //     float tFirst = Math.Min(tLeft,tRight);
        //     float tSecond = Math.Max(tLeft, tRight);
        //
        //     Vector3? hit = first != null ? IntersectBVH(ray, first) : null;
        //     float tHit = hit.HasValue ? Vector3.Distance(ray.Origin, hit.Value) : float.MaxValue;
        //
        //     if(second != null && tSecond < tHit){
        //         Vector3? secondHit = IntersectBVH(ray, second);
        //
        //         if(secondHit.HasValue){
        //             float tSecondHit = Vector3.Distance(ray.Origin, secondHit.Value);
        //
        //             if(tSecondHit < tHit){
        //                 hit = secondHit;
        //             }
        //         }
        //     }
        //
        //     return hit;
        // }
        //
        // public Vector3? Intersect(Ray ray){
        //     if(BVHRoot == null){
        //         GenerateTrainglesAndBVH();
        //     }
        //
        //     if(BVHRoot == null) return null;
        //
        //     return IntersectBVH(ray,BVHRoot);
        // }

        ~Mesh(){
            Console.WriteLine($"WARNING! Mesh '{Name}' was finalized without Dispose() being called. GPU resources may be leaking.");
        }

        public void Dispose(){
            GL.DeleteBuffer(VertexBufferObject);
            GL.DeleteBuffer(ElementBufferObject);
            GL.DeleteVertexArray(VertexArrayObject);

            foreach(Texture t in Textures){
                t.Dispose();
            }

            // Triangles.Clear();
            GC.SuppressFinalize(this);
        }

        public override string ToString() {
            return $"{Name}";
        }
    }
}
