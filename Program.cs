namespace Practice{
    public class Program{
        static void Main(string[] args){
            int width = 1920;
            int height = 1080;
            string? title = "Practice";

            Window newGame = new(width,height,title);

            IImportAsset assetImporter = new RandomPOSAssetImporter();

            IScreenConfig screenConfig = new ScreenConfig(new ScreenResolution(1920,1080),newGame);
            ImGuiWorker guiWorker = new ImGuiWorker();
            ImGuiWorker.screenConfig = screenConfig;
            ImGuiWorker.importAsset = assetImporter;

            using(newGame){
                newGame.Run();
            }
        }
    }
}
