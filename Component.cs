namespace Practice;

public abstract class Component{
    public Entity? Owner {get;set;}

    public virtual void Initialize(){}
    public virtual void Update(double deltaTime){}
    public virtual void Render(Shader shader){}
}
