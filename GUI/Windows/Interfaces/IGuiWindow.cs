namespace Practice;

public interface IGuiWindow{
    virtual void RenderWindow(){
        SetWindow();
    }

    abstract void SetWindow();
}
