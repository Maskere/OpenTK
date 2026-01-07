namespace Practice;

public struct ScreenResolution{
    private int x;
    private int y;

    public ScreenResolution(int x, int y){
        this.x = x;
        this.y = y;
    }

    public override string ToString() {
        return $"{(x,y)}";
    }
}
