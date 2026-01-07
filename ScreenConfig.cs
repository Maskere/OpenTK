using OpenTK.Windowing.Common;
namespace Practice;

public class ScreenConfig : IScreenConfig{
    private ScreenResolution screenResolution;
    private Window window;
    private bool isPerformMode = false;

    public ScreenConfig(ScreenResolution screenResolution,Window window){
        this.screenResolution = screenResolution;
        this.window = window;
    }

    public ScreenResolution GetScreenResolution(){
        return screenResolution;
    }

    public void ChangeUpdateFrequency(){
        isPerformMode = !isPerformMode;
        window.UpdateFrequency = isPerformMode ? 170 : 30;
    }

    public void SetWindowState(WindowState state){
        if(window.WindowState != state)
            window.WindowState = state;
    }

    public void SetWindowSize(ScreenResolution screenResolution) {
        this.screenResolution = screenResolution;
    }
}
