namespace Practice;
using OpenTK.Mathematics;

public class RandomPOSAssetImporter : IImportAsset {
    private Random rnd = new();
    private List<Entity> Entities = SceneManager.Entities;

    public void ImportAsset(string path, string fileName){
        Mesh? importedMesh = MeshManager.Instance.GetMesh(path);

        if(importedMesh != null){
            string[] name = fileName.Split('.');
            Vector3 instantiatePos = new(rnd.Next(-100,100),rnd.Next(-100,100),rnd.Next(-100,100));

            Entity entity = new() {Name = name[0]};

            Transform transform = new Transform(instantiatePos,Quaternion.Identity,Vector3.One);

            entity.AddComponent(transform);
            entity.AddComponent(new MeshRenderer(importedMesh, new List<Texture>(){}));
            Entities.Add(entity);
        }
        else{
            throw new ArgumentException("No mesh found at: " + path);
        }
    }
}

public class DefaultAssetImporter : IImportAsset {
    private List<Entity> Entities = SceneManager.Entities;

    public void ImportAsset(string path, string fileName) {
        Mesh? importedMesh = MeshManager.Instance.GetMesh(path);

        if(importedMesh != null){
            string[] name = fileName.Split('.');
            Vector3  instantiatePos = new(0,0,0);

            Entity entity = new() {Name = name[0]};
            entity.AddComponent(new Transform(instantiatePos,Quaternion.Identity,Vector3.One));
            entity.AddComponent(new MeshRenderer(importedMesh,new List<Texture>(){}));
            Entities.Add(entity);
        }
        else{
            throw new ArgumentException("No mesh found at: " + path);
        }
    }
}
