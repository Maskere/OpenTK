using OpenTK.Mathematics;
namespace Practice;

public class SceneManager{
    private SceneManager instance = new SceneManager();
    public SceneManager Instance {get => instance;}

    public static List<Entity> Entities {get;} = new();
    public static List<Texture> LoadedTextures {get;} = new();
    public static Entity? SelectedEntity {get;set;}

    ///DOD
    public Vector3[] allPositions = new Vector3[10000];
    public Quaternion[] allRotations = new Quaternion[10000];
    public Vector3[] allScales = new Vector3[10000];
    public Matrix4[] allModelMatrices = new Matrix4[10000];

    public static void SaveScene(string? filePath){
    }

    private static Entity? GetEntity(int id){
        int left = 0;
        int right = Entities.Count - 1;

        while(left <= right){
            int mid = left + (right - left)/2;
            if(Entities[mid].Id == id){
                return Entities[mid];
            }
            else if(Entities[mid].Id < id){
                left = mid + 1;
            }
            else{
                right = mid - 1;
            }
        }
        return null;
    }

    public static void RemoveEntity(int id){
        Entity? toRemove = GetEntity(id);
        if(toRemove == null) throw new ArgumentException("Entity not found");
        Entities.Remove(toRemove);
        toRemove.Dispose();
    }

    public static void RemoveAllEntities(){
        Entities.Clear();

        foreach(Entity e in Entities){
            e.Dispose();
        }
    }
}
