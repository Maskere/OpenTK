using OpenTK.Windowing.Common;
namespace Practice;

public interface IScreenConfig{
    ScreenResolution GetScreenResolution();
    void ChangeUpdateFrequency();
    void SetWindowState(WindowState windowState);
    void SetWindowSize(ScreenResolution screenResolution);
}
