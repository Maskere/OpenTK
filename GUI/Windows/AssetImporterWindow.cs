using ImGuiNET;
namespace Practice;

public class AssetImporterWindow : GuiWindow {
    private string? basePath = "C:/Users/Mus/Programmering/OpenTKPractice";
    private static readonly List<string> droppedFilePaths = new();
    private static string statusMessage = "Ready";
    private static string? errorMessage = string.Empty;
    private static bool showErrorPopup = false;

    public override void SetWindow() {
        if(ImGui.Begin("Import mesh",ImGuiWindowFlags.AlwaysAutoResize)){
                ImGui.SetWindowSize(new System.Numerics.Vector2(500,500), ImGuiCond.Once); {
                    ImGui.Text("Local Resources (Click to Import)");
                    ImGui.Separator();

                    try{
                        IEnumerable<string> files = System.IO.Directory.GetFiles(basePath + "/Resources").Where(n => !n.Contains(".mtl"));

                        foreach(string fi in files){
                            string fiName = Path.GetFileName(fi);
                            ImGui.Text(fiName);
                            ImGui.SameLine();
                            if(ImGui.Button($"Import##{fiName}")){
                                try{
                                    for(int t = 0; t < 9999; t++){
                                        ImGuiWorker.importAsset?.ImportAsset(fi,fiName);
                                    }
                                }
                                catch(Exception ex){
                                    ImGui.OpenPopup("Error message");
                                    errorMessage = ex.Message;
                                    showErrorPopup = true;
                                }
                            }
                        }

                        if(ImGui.BeginPopupModal("Error message", ref showErrorPopup, ImGuiWindowFlags.AlwaysAutoResize)){
                            ImGui.Text("An error occured");
                            ImGui.Separator();
                            ImGui.TextWrapped(errorMessage);

                            if(ImGui.Button("Close", new System.Numerics.Vector2(120,0))){
                                ImGui.CloseCurrentPopup();
                                showErrorPopup = false;
                                errorMessage = string.Empty;
                            }
                            ImGui.EndPopup();
                        }
                    }
                    catch(DirectoryNotFoundException ex){
                        Console.WriteLine(ex.Message);
                    }
                    catch(Exception ex){
                        Console.WriteLine("Import failed: "+ex.Message);
                    }
                ImGui.Separator();

                lock(droppedFilePaths){
                    if(droppedFilePaths.Count > 0){
                        ImGui.BeginChild("FileDropList", new System.Numerics.Vector2(0,150),ImGuiChildFlags.Borders);

                        for(int i = droppedFilePaths.Count - 1; i >= 0; i--){
                            string path = droppedFilePaths[i];
                            string fileName = System.IO.Path.GetFileName(path);

                            ImGui.TextWrapped($"{fileName}");
                            ImGui.SameLine();

                            if(ImGui.Button($"Import##{i}")){
                                statusMessage = $"Importing {fileName}...";
                                Mesh? importedMesh = MeshManager.Instance.GetMesh(path);

                                if(importedMesh != null){
                                    string[] name = fileName.Split(".");
                                    Entity entity = new() {Name = name[0]};
                                    entity.AddComponent(new MeshRenderer(mesh: importedMesh, new List<Texture>{}));
                                    SceneManager.Entities.Add(entity);

                                    statusMessage = $"Successfully imported {fileName}.";
                                }
                                else{
                                    statusMessage = $"Failed to import {fileName}.";
                                }

                                droppedFilePaths.RemoveAt(i);
                            }
                        }
                        ImGui.EndChild();
                    }
                    else{
                        ImGui.Text("Drop files here");
                    }
                }
                ImGui.End();
            }
        }
    }
}
