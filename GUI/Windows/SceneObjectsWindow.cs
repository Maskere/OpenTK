using ImGuiNET;
namespace Practice;

public class SceneObjectsWindow : GuiWindow {
    public override void SetWindow() {
        if(ImGui.Begin("Scene",ImGuiWindowFlags.AlwaysAutoResize)){

            ImGui.Separator();

            ImGui.Text($"Scene Objects: {Entity.NextId}");
            ImGui.Text("Entities:");

            List<Entity> entities = new(SceneManager.Entities);
            List<Entity> entitiesToRemove = new();

            for(int i = 0; i < entities.Count; i++){
                Entity ent = entities[i];
                if(ent.Name == null) return;
                string deleteButtonId = $"Delete##{ent.Name}_{i}";
                string lookAtId = $"LookAt##{ent.Name}_{i}";

                ImGui.Text($"   {ent.Name}");
                if(!ent.Name.Contains("Camera",StringComparison.OrdinalIgnoreCase)){
                    ImGui.SameLine();
                    if(ImGui.Button(deleteButtonId, new System.Numerics.Vector2(60,0))){
                        entitiesToRemove.Add(ent);
                    }
                }
            }

            foreach(Entity ent in entitiesToRemove){
                SceneManager.RemoveEntity(ent.Id);
            }
        }

        ImGui.Separator();
        if(ImGui.Button("Delete all entities")){
            SceneManager.RemoveAllEntities();
        }

        ImGui.End();
    }
}
