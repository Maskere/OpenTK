namespace Practice;

public class ImGuiWindow{
    private static ImGuiWindow instance = new();
    public static ImGuiWindow Instance {get => instance;}

    public static void Render(ImGuiController imGuiController){
        imGuiController.Render();
    }
}
