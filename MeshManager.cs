using MeshDataExtract;
namespace Practice;

public class MeshManager{
    private static MeshManager instance = new();
    public static MeshManager Instance {get => instance;}

    private MeshDataExtractor extracter = new();
    private readonly Dictionary<string, Mesh> LoadedMeshes = new();

    public Mesh? GetMesh(string? filePath){
        if(filePath == null) throw new ArgumentException("Invalid filePath");

        if(LoadedMeshes.TryGetValue(filePath,out Mesh? mesh)){
            mesh.ReferenceCount++;
            return mesh;
        }

        List<float> verts = new();
        List<uint> inds = new();
        List<string> texturesFilePaths = new();
        List<Texture> textures = new();

        int objType = 0;
        if(filePath.Contains(".obj",StringComparison.OrdinalIgnoreCase)){
            objType = 1;
            extracter.WavefrontObjDataExtractor(filePath, out verts, out inds);
        }
        else if(filePath.Contains(".glb",StringComparison.OrdinalIgnoreCase)){
            objType = 2;
            extracter.GlftDataExtractor(filePath, out  verts, out inds, out texturesFilePaths);

            foreach(string? texFilePath in texturesFilePaths){
                textures.Add(TextureManager.GetTexture(texFilePath));
            }
        }
        else{
            throw new Exception($"Error: File format not supported for path: {filePath}");
        }

        if(verts.Count == 0 && inds.Count == 0) return null;

        int vertexStrideFloats;

        if(objType == 1){
            vertexStrideFloats = 8;
        }
        else if(objType == 2){
            if(verts.Count % 16 == 0){
                vertexStrideFloats = 16;
            }
            else if(verts.Count % 8 == 0){
                vertexStrideFloats = 8;
            }
            else{
                throw new Exception($"Error: GLB data has an unsupported stride: {verts.Count} floats.");
            }
        }
        else{
            vertexStrideFloats = 0;
        }

        string[] meshName = filePath.Split("/");
        string[] meshFinalName = meshName[2].Split(".");
        float[] arrVerts = verts.ToArray();
        uint[] arrInds = inds.ToArray();

        Mesh? newMesh = new(arrVerts,arrInds,textures,vertexStrideFloats) {Name = meshFinalName[0]};

        newMesh.FilePath = filePath;
        LoadedMeshes.Add(filePath,newMesh);
        return newMesh;
    }

    public void Cleanup(Mesh mesh){
        mesh.ReferenceCount--;

        if(mesh.ReferenceCount <= 0){
            mesh.Dispose();

            if(mesh.FilePath != null){
                LoadedMeshes.Remove(mesh.FilePath);
            }
        }
    }
}
