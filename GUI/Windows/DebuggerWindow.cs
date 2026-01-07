using ImGuiNET;
using OpenTK.Windowing.Common;
namespace Practice;

public class DebuggerWindow : GuiWindow {
    private Camera camera => Camera.Instance;
    private IScreenConfig? screenConfig = ImGuiWorker.screenConfig;

    public override void SetWindow() {
        if(ImGui.Begin("Debugger")){
            ImGui.TextWrapped($"FPS: {Window.fps}");
            ImGui.Separator();

            if(ImGui.Button("Change performance mode")){
                screenConfig?.ChangeUpdateFrequency();
            }
            ImGui.Separator();

            ImGui.TextWrapped($"Current screen resolution:\n{screenConfig?.GetScreenResolution()}");
            if(ImGui.Button("Enforce fullscreen")){
                screenConfig?.SetWindowState(WindowState.Fullscreen);
            }
            if(ImGui.Button("Enforce maximized")){
                screenConfig?.SetWindowState(WindowState.Maximized);
            }
            if(ImGui.Button("Enforce FullHD")){
                screenConfig?.SetWindowSize(new ScreenResolution(1920,1080));
            }

            if(ImGui.Button("Reset camera")){
                camera.Setup();
            }
        }

        ImGui.End();
    }
}
