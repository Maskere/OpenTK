namespace Practice;

public abstract class GuiWindow : IGuiWindow{
    public virtual void RenderWindow(){
        SetWindow();
    }

    public abstract void SetWindow();
}
