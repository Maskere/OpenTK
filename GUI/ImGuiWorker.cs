using ImGuiNET;
namespace Practice;

public class ImGuiWorker{
    private static List<IGuiWindow> guiWindows = new();
    public static IScreenConfig? screenConfig;
    public static IImportAsset? importAsset;
    private static Camera camera => Camera.Instance;

    public static void AddWindow(IGuiWindow window){
        guiWindows.Add(window);
    }

    public static void ImGuiWork(){
        ImGuiIOPtr io = ImGui.GetIO();

        foreach(IGuiWindow window in guiWindows){
            window.RenderWindow();
        }
    }
}
