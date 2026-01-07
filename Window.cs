using System.Diagnostics;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Windowing.Desktop;

namespace Practice{
    public class Window : GameWindow{
        private string? basePath = "C:/Users/Mus/Programmering/OpenTKPractice";
        //Light
        private Entity? lampEntity;

        private ImGuiController? imGuiController;
        private Camera camera => Camera.Instance;
        private Shader? shader;
        private Shader? gridShader;

        private Vector2 lastPos;

        private const float movementSpeed = 5f;

        private readonly List<string> droppedFilePaths = new();
        private string statusMessage = "Ready";
        private string? errorMessage = string.Empty;

        private List<Entity> Entities = SceneManager.Entities;
        private Stopwatch stopwatch = Stopwatch.StartNew();
        private int frameCount;
        public static double fps;

        public Window(int width, int height, string title) : base(GameWindowSettings.Default, new NativeWindowSettings() {
                ClientSize = (width,height), Title = title}){
        }

        protected override void OnLoad(){
            base.OnLoad();
            VSync = VSyncMode.On;
            TextureManager.InitializeDefaultTextures();

            imGuiController = new(this,Size);

            float lightMul = 0.3f;
            Color4 light = new(lightMul,lightMul,lightMul,1.0f);
            Color4 bckGrndColor = new(1.0f,1.0f,1.0f,1.0f);

            bckGrndColor.R *= light.R;
            bckGrndColor.G *= light.G;
            bckGrndColor.B *= light.B;

            ImGuiWorker.AddWindow(new DebuggerWindow());
            ImGuiWorker.AddWindow(new AssetImporterWindow());
            ImGuiWorker.AddWindow(new SceneObjectsWindow());

            GL.ClearColor(bckGrndColor);

            GL.Enable(EnableCap.DepthTest);
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

            //Light
            {
                Mesh? cubeMesh = MeshManager.Instance.GetMesh(basePath + "/Resources/CubeWave.obj");
                if(cubeMesh == null) throw new Exception("Cube mesh for lamp not found");

                Vector3 lampPos = new(2.0f,2.0f, 2.0f);
                lampEntity = new(){Name = "Lamp"};

                Transform transform = new Transform(lampPos, Quaternion.Identity,Vector3.One * 0.2f);

                lampEntity.AddComponent(transform);

                Shader? lampShader = new(basePath + "/Shaders/lighting.vert", basePath + "/Shaders/lighting.frag");
                lampEntity.AddComponent(new MeshRenderer(cubeMesh, new List<Texture>()));
                Entities.Add(lampEntity);
            }

            gridShader = new(basePath + "/Shaders/gridShader.vert", basePath + "/Shaders/gridShader.frag");
            gridShader.Use();
            SceneSetup.SetWorldGrid();

            shader = new(basePath + "/Shaders/shader.vert", basePath + "/Shaders/shader.frag");
            shader.Use();

            int res = shader.GetAttribLocation("light.ambient");
            shader.SetVector3("light.ambient", new Vector3(0.2f, 0.2f, 0.2f));

            camera.Setup();

            CursorState = CursorState.Grabbed;
        }

        //Main thread. Sender direkte til GPU
        protected override void OnRenderFrame(FrameEventArgs e){
            //Her er e.Time, tiden siden sidste render
            if(camera == null) throw new Exception("Camera not found");
            if(imGuiController == null) throw new Exception("ImGuiController not found");
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            if(gridShader == null) throw new NullReferenceException("GridShader not found");
            if(shader == null) throw new NullReferenceException("Shader not found");
            shader.Use();

            if(lampEntity != null && lampEntity.GetComponent<Transform>() is Transform lampTransform){
                shader.SetVector3("light.position", lampTransform.Position);
                shader.SetVector3("viewPos", camera.Position);
            }

            shader.SetMatrix4("view",camera.GetViewMatrix());
            shader.SetMatrix4("projection",camera.GetProjectionMatrix());

            MeshRenderer? renderer = null;
            foreach(Entity entity in Entities){
                renderer = entity.GetComponent<MeshRenderer>();
                if(renderer != null){
                    renderer.Render(shader);
                }
            }
            SceneSetup.RenderWorldGrid(gridShader,camera.GetViewMatrix(),camera.GetProjectionMatrix(),camera.Position);

            imGuiController.Update((float)e.Time);
            ImGuiWorker.ImGuiWork();
            ImGuiWindow.Render(imGuiController);

            SwapBuffers();
            frameCount++;
            if(stopwatch.ElapsedMilliseconds >= 1000){
                fps = frameCount;

                frameCount = 0;
                stopwatch.Restart();
            }
            base.OnRenderFrame(e);
        }
        //KØRER PÅ EN TRÅD!!! OnUpdateFrame kaldes først. OnRenderFrame tegner scenen igen efter OnUpdateFrame opdateringer

        float counter = 0;
        bool shouldSwitch = false;
        //Håndtere alle physics, input, game lokik og state ændringer. Kører KUN på CPU
        protected override void OnUpdateFrame(FrameEventArgs e){
            //Her er e.Time siden sidste update
            base.OnUpdateFrame(e);
            // if(!IsFocused) return;
            if(shader == null) throw new Exception("Shader not found");
            if(imGuiController == null) throw new Exception("ImGuiController not found");
            const float sensitivity = 0.2f;

            KeyboardState input = KeyboardState;
            MouseState mouse = MouseState;

            if(mouse.IsButtonDown(MouseButton.Middle)){
                CameraController(input,out Vector3 move);
                camera.Position += move * (float)e.Time * movementSpeed;

                CursorState = CursorState.Grabbed;
                float deltaX = mouse.X - lastPos.X;
                float deltaY = mouse.Y - lastPos.Y;
                lastPos = new Vector2(mouse.X, mouse.Y);

                float pitchAngle = MathHelper.DegToRad * deltaY * sensitivity;
                float yawAngle = MathHelper.DegToRad * deltaX * sensitivity;

                Quaternion pitchDelta = Quaternion.FromAxisAngle(camera.Right, -pitchAngle);
                Quaternion yawDelta = Quaternion.FromAxisAngle(Vector3.UnitY, -yawAngle);

                camera.Rotation = pitchDelta * camera.Rotation;
                camera.Rotation = yawDelta * camera.Rotation;
                camera.UpdateVectors();
            }
            else{
                CursorState = CursorState.Normal;
            }

            if(counter == 100) shouldSwitch = true;
            if(counter == 0) shouldSwitch = false;

            if(shouldSwitch == false && counter < 100){
                counter++;
            }
            if(shouldSwitch == true && counter > 0){
                counter--;
            }

            Transform? entT = null;
            foreach(Entity en in Entities){
                if(en.Id == 0) continue;

                entT = en.GetComponent<Transform>();

                entT.Position = new Vector3(entT.Position.X,entT.Position.Y,counter);
            }

            // Ray ray = new(camera.Position, camera.Front);
            // Entity? toRemove = null;
            // Vector3? closestWorldHit = null;
            // float minWorldDistance = float.MaxValue;
            //
            // foreach(Entity en in SceneManager.Entities){
            //     Transform? transform = en.GetComponent<Transform>();
            //     MeshRenderer? renderer = en.GetComponent<MeshRenderer>();
            //     if(transform == null || renderer == null) continue;
            //     Matrix4 modelMatrix = transform.GetModelMatrix();
            //
            //     Mesh? mesh = renderer.Mesh;
            //     if(mesh == null) continue;
            //     mesh.GenerateTrainglesAndBVH();
            //
            //     Matrix4 inverseModel = Matrix4.Invert(modelMatrix);
            //     Vector4 localRayOrigin4 = new Vector4(ray.Origin, 1.0f) * inverseModel;
            //     Vector4 localRayDirection4 = new Vector4(ray.Direction, 0.0f) * inverseModel;
            //
            //     Ray localRay = new(localRayOrigin4.Xyz / localRayOrigin4.W,localRayDirection4.Xyz.Normalized());
            //     Vector3? localHit = mesh.Intersect(localRay);
            //
            //     if(localHit.HasValue){
            //         Vector4 worldHit4 = new Vector4(localHit.Value, 1.0f) * modelMatrix;
            //         Vector3 worldHit = worldHit4.Xyz / worldHit4.W;
            //
            //         float currentDistance = Vector3.Distance(ray.Origin, worldHit);
            //         if(currentDistance < minWorldDistance){
            //             minWorldDistance = currentDistance;
            //             closestWorldHit = worldHit;
            //             toRemove = en;
            //         }
            //     }
            // }
            // if(toRemove != null){
            //     Console.WriteLine($"Hit and removed '{toRemove}' at {closestWorldHit}");
            //     toRemove.Dispose();
            //     SceneManager.Entities.Remove(toRemove);
            // }
        }

        protected override void OnUnload(){
            base.OnUnload();
            shader?.Dispose();
            gridShader?.Dispose();
            imGuiController?.Dispose();
        }

        protected override void OnResize(ResizeEventArgs e) {
            base.OnResize(e);
            imGuiController?.Resize(e.Size);

            GL.Viewport(0,0,Size.X,Size.Y);
            camera.AspectRatio = Size.X / (float)Size.Y;
        }

        protected override void OnFileDrop(FileDropEventArgs e){
            lock(droppedFilePaths){
                foreach(string path in e.FileNames){
                    droppedFilePaths.Add(path);
                    statusMessage = $"File droppped: {System.IO.Path.GetFileName(path)}";
                }
            }
        }

        private void CameraController(KeyboardState input, out Vector3 move){
            move = new();
            Vector3 front = camera.Front;
            Vector3 right = camera.Right;

            if(input.IsKeyDown(Keys.W)){
                move += front;
            }
            if(input.IsKeyDown(Keys.S)){
                move -=front;
            }
            if(input.IsKeyDown(Keys.A)){
                move -= right;
            }
            if(input.IsKeyDown(Keys.D)){
                move += right;
            }
        }
    }
}
