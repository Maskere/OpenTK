namespace Practice;

public class Entity : IDisposable{
    public static int NextId = 0;
    public int Id {get;set;}
    public string? Name {get;set;} = "New Entity";

    public Entity(){
        Id = NextId++;
    }

    private readonly List<Component> components = new();

    public void AddComponent(Component component){
        components.Add(component);
        component.Owner = this;
        component.Initialize();
    }

    public T GetComponent<T>() where T : Component{
        T? toReturn = components.OfType<T>().FirstOrDefault();
        if(toReturn == null) throw new Exception("Component not found");
        return toReturn;

    }

    public void Dispose(){
        MeshRenderer? meshRenderer = GetComponent<MeshRenderer>();

        if(meshRenderer?.Mesh != null){
            MeshManager.Instance.Cleanup(meshRenderer.Mesh);
        }

        GC.SuppressFinalize(this);
    }

    public override string ToString() {
        return $"{Name}";
    }
}
