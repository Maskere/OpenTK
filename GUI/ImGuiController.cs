using System.Runtime.CompilerServices;
using ImGuiNET;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Practice;
/// <summary>
/// A utility class to wrap the ImGui.NET library for use with OpenTK/OpenGL.
/// It handles resource creation, input mapping, and rendering.
/// </summary>
public class ImGuiController : IDisposable {
    private bool _frameBegan;

    // OpenGL Resources
    private int _vertexArrayObject;
    private int _vertexBuffer;
    private int _indexBuffer;
    private int _shaderProgram;
    private int _fontTexture;

    // Shader Uniform Locations
    private int _uniformProjMatrix;
    private int _uniformTexture;

    // Window properties
    private Vector2i _windowSize;
    private readonly GameWindow _window;

    // Input state management
    // private int _mouseX;
    // private int _mouseY;
    // private bool _mousePressed;
    // private bool _keysDown;

    private Dictionary<Keys, ImGuiKey> _keyMap = new();

    public ImGuiController(GameWindow window, Vector2i windowSize) {
        _window = window;
        _windowSize = windowSize;

        // 1. Initialize ImGui Context
        ImGui.CreateContext();
        ImGui.StyleColorsDark();

        // 2. Map OpenTK keys to ImGui keys
        SetupKeyMappings();

        // 3. Set up the OpenGL rendering resources (Shaders, VAO, VBO, etc.)
        SetupGraphics();

        // 4. Load the font atlas
        RecreateFontDeviceTexture();
    }

    private void SetupKeyMappings() {
        // This maps the physical keys (OpenTK) to the virtual keys (ImGui)
        // We populate the dictionary to use in UpdateKeys for AddKeyEvent calls.
        _keyMap[Keys.Tab] = ImGuiKey.Tab;
        _keyMap[Keys.Left] = ImGuiKey.LeftArrow;
        _keyMap[Keys.Right] = ImGuiKey.RightArrow;
        _keyMap[Keys.Up] = ImGuiKey.UpArrow;
        _keyMap[Keys.Down] = ImGuiKey.DownArrow;
        _keyMap[Keys.PageUp] = ImGuiKey.PageUp;
        _keyMap[Keys.PageDown] = ImGuiKey.PageDown;
        _keyMap[Keys.Home] = ImGuiKey.Home;
        _keyMap[Keys.End] = ImGuiKey.End;
        _keyMap[Keys.Delete] = ImGuiKey.Delete;
        _keyMap[Keys.Backspace] = ImGuiKey.Backspace;
        _keyMap[Keys.Enter] = ImGuiKey.Enter;
        _keyMap[Keys.Escape] = ImGuiKey.Escape;
        _keyMap[Keys.A] = ImGuiKey.A;
        _keyMap[Keys.C] = ImGuiKey.C;
        _keyMap[Keys.V] = ImGuiKey.V;
        _keyMap[Keys.X] = ImGuiKey.X;
        _keyMap[Keys.Y] = ImGuiKey.Y;
        _keyMap[Keys.Z] = ImGuiKey.Z;

        // NOTE: The obsolete io.KeyMap array access was removed to fix CS1061.
        // Key state is handled in UpdateKeys using io.AddKeyEvent.
    }

    private void SetupGraphics() {
        // Shaders used to render ImGui
        string vertexShader = @"
#version 330 core
            layout (location = 0) in vec2 aPos;
        layout (location = 1) in vec2 aUV;
        layout (location = 2) in vec4 aColor;
        uniform mat4 ProjMatrix;
        out vec2 TexCoords;
        out vec4 Color;
        void main()
        {
            Color = aColor;
            TexCoords = aUV;
            gl_Position = ProjMatrix * vec4(aPos, 0.0, 1.0);
        }";

        string fragmentShader = @"
#version 330 core
            in vec2 TexCoords;
        in vec4 Color;
        uniform sampler2D ourTexture;
        out vec4 FragColor;
        void main()
        {
            FragColor = Color * texture(ourTexture, TexCoords);
        }";

        // 1. Compile Shaders
        int vs = GL.CreateShader(ShaderType.VertexShader);
        GL.ShaderSource(vs, vertexShader);
        GL.CompileShader(vs);

        int fs = GL.CreateShader(ShaderType.FragmentShader);
        GL.ShaderSource(fs, fragmentShader);
        GL.CompileShader(fs);

        // 2. Link Program
        _shaderProgram = GL.CreateProgram();
        GL.AttachShader(_shaderProgram, vs);
        GL.AttachShader(_shaderProgram, fs);
        GL.LinkProgram(_shaderProgram);

        GL.DetachShader(_shaderProgram, vs);
        GL.DetachShader(_shaderProgram, fs);
        GL.DeleteShader(vs);
        GL.DeleteShader(fs);

        // 3. Get Uniform Locations
        _uniformProjMatrix = GL.GetUniformLocation(_shaderProgram, "ProjMatrix");
        _uniformTexture = GL.GetUniformLocation(_shaderProgram, "ourTexture");

        // 4. Create VAO, VBO, EBO
        _vertexArrayObject = GL.GenVertexArray();
        _vertexBuffer = GL.GenBuffer();
        _indexBuffer = GL.GenBuffer();

        GL.BindVertexArray(_vertexArrayObject);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBuffer);
        GL.BindBuffer(BufferTarget.ElementArrayBuffer, _indexBuffer);

        // Setup vertex attribute pointers (ImDrawVert structure: Pos(2f), UV(2f), Color(4ub))

        // aPos (Position, 2 floats) - Offset 0
        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, Unsafe.SizeOf<ImDrawVert>(), 0);

        // aUV (UV, 2 floats) - Offset 8 bytes
        GL.EnableVertexAttribArray(1);
        GL.VertexAttribPointer(1, 2, VertexAttribPointerType.Float, false, Unsafe.SizeOf<ImDrawVert>(), 8);

        // aColor (Color, 4 unsigned bytes, normalized) - Offset 16 bytes
        GL.EnableVertexAttribArray(2);
        GL.VertexAttribPointer(2, 4, VertexAttribPointerType.UnsignedByte, true, Unsafe.SizeOf<ImDrawVert>(), 16);

        GL.BindVertexArray(0);
    }

    private void RecreateFontDeviceTexture() {
        var io = ImGui.GetIO();

        // Get ImGui's font data
        io.Fonts.GetTexDataAsRGBA32(out IntPtr pixels, out int width, out int height);

        // Upload texture to the GPU
        _fontTexture = GL.GenTexture();
        GL.BindTexture(TextureTarget.Texture2D, _fontTexture);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);

        GL.TexImage2D(TextureTarget.Texture2D, 
                0, 
                PixelInternalFormat.Rgba, 
                width, 
                height, 
                0, 
                PixelFormat.Rgba, 
                PixelType.UnsignedByte, 
                pixels);

        // Store texture ID for ImGui
        io.Fonts.SetTexID((IntPtr)_fontTexture);

        GL.BindTexture(TextureTarget.Texture2D, 0);
    }

    /// <summary>
    /// Call this at the start of your Frame event (e.g., OnUpdateFrame).
    /// </summary>
    public void Update(float deltaTime) {
        // This is necessary to handle cases where UpdateFrame might be called 
        // without a subsequent RenderFrame, preventing memory leaks in ImGui.
        // if (_frameBegan) {
        //     ImGui.Render();
        // }

        ImGuiIOPtr io = ImGui.GetIO();

        // Fix CS0104: Use System.Numerics.Vector2 explicitly for ImGui's IO structure
        io.DisplaySize = new System.Numerics.Vector2(_windowSize.X, _windowSize.Y);
        io.DisplayFramebufferScale = new System.Numerics.Vector2(1.0f, 1.0f);

        io.DeltaTime = deltaTime;

        UpdateMouse();
        UpdateKeys();

        ImGui.NewFrame();
        _frameBegan = true;
    }

    private void UpdateMouse() {
        var io = ImGui.GetIO();
        var mouseState = _window.MouseState;

        // Fix CS0104: Use System.Numerics.Vector2 explicitly for ImGui's IO structure
        io.MousePos = new System.Numerics.Vector2(mouseState.X, mouseState.Y);

        // Update mouse buttons
        io.MouseDown[0] = mouseState.IsButtonDown(MouseButton.Left);
        io.MouseDown[1] = mouseState.IsButtonDown(MouseButton.Right);
        io.MouseDown[2] = mouseState.IsButtonDown(MouseButton.Middle);

        // Update mouse wheel (scrolling)
        io.MouseWheel += mouseState.ScrollDelta.Y;
        io.MouseWheelH += mouseState.ScrollDelta.X;
    }

    private void UpdateKeys() {
        var io = ImGui.GetIO();
        var keyboardState = _window.KeyboardState;

        // Fix CS1061: Use AddKeyEvent() instead of non-existent io.KeysDown array

        // Update regular keys
        foreach (var pair in _keyMap) {
            // OpenTK Key -> ImGuiKey, then set the down state
            io.AddKeyEvent(pair.Value, keyboardState.IsKeyDown(pair.Key));
        }

        // Set modifier keys using ImGuiKey.Mod* flags
        io.AddKeyEvent(ImGuiKey.ModCtrl, keyboardState.IsKeyDown(Keys.LeftControl) || keyboardState.IsKeyDown(Keys.RightControl));
        io.AddKeyEvent(ImGuiKey.ModShift, keyboardState.IsKeyDown(Keys.LeftShift) || keyboardState.IsKeyDown(Keys.RightShift));
        io.AddKeyEvent(ImGuiKey.ModAlt, keyboardState.IsKeyDown(Keys.LeftAlt) || keyboardState.IsKeyDown(Keys.RightAlt));
        io.AddKeyEvent(ImGuiKey.ModSuper, keyboardState.IsKeyDown(Keys.LeftSuper) || keyboardState.IsKeyDown(Keys.RightSuper));
    }

    // Call this from your OnKeyDown event handler to support text input
    public void PressChar(char keyChar) {
        if (keyChar > 0 && keyChar < 0x10000) {
            ImGui.GetIO().AddInputCharacter(keyChar);
        }
    }

    /// <summary>
    /// Renders the ImGui command lists generated during the frame.
    /// </summary>

    public void Render() {
        if (!_frameBegan) return; // Must have called Update() first

        ImGui.Render();
        _frameBegan = false;

        ImDrawDataPtr drawData = ImGui.GetDrawData();

        if (drawData.CmdListsCount == 0) return;

        // Backup current GL state (important!)
        GL.GetInteger(GetPName.Viewport, _viewport);
        GL.GetInteger(GetPName.ActiveTexture, out int lastActiveTexture);
        // ... (Many other state backups omitted for brevity, but necessary for a robust engine) ...

        // Setup render state: alpha blending, disable culling/depth, enable scissor test
        GL.Enable(EnableCap.Blend);
        GL.BlendEquation(BlendEquationMode.FuncAdd);
        GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
        GL.Disable(EnableCap.CullFace);
        GL.Disable(EnableCap.DepthTest);
        GL.Enable(EnableCap.ScissorTest);

        // Setup viewport
        GL.Viewport(0, 0, _windowSize.X, _windowSize.Y);

        // Setup orthographic projection matrix
        var io = ImGui.GetIO();
        var projectionMatrix = Matrix4.CreateOrthographicOffCenter(
                0.0f, 
                io.DisplaySize.X, 
                io.DisplaySize.Y, 
                0.0f, 
                -1.0f, 
                1.0f);

        // Use the ImGui shader
        GL.UseProgram(_shaderProgram);
        GL.Uniform1(_uniformTexture, 0); // Set texture sampler to unit 0

        // Set projection matrix
        GL.UniformMatrix4(_uniformProjMatrix, false, ref projectionMatrix);

        // Bind VAO
        GL.BindVertexArray(_vertexArrayObject);

        // Loop through command lists
        for (int i = 0; i < drawData.CmdListsCount; i++) {
            ImDrawListPtr cmdList = drawData.CmdLists[i];

            // Upload vertex and index buffers
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBuffer);
            GL.BufferData(BufferTarget.ArrayBuffer, cmdList.VtxBuffer.Size * Unsafe.SizeOf<ImDrawVert>(), cmdList.VtxBuffer.Data, BufferUsageHint.DynamicDraw);

            GL.BindBuffer(BufferTarget.ElementArrayBuffer, _indexBuffer);
            GL.BufferData(BufferTarget.ElementArrayBuffer, cmdList.IdxBuffer.Size * sizeof(ushort), cmdList.IdxBuffer.Data, BufferUsageHint.DynamicDraw);

            ushort idxOffset = 0;

            // Loop through commands in the command list
            for (int j = 0; j < cmdList.CmdBuffer.Size; j++) {
                ImDrawCmdPtr pcmd = cmdList.CmdBuffer[j];

                // Set scissor rectangle
                GL.Scissor(
                        (int)pcmd.ClipRect.X,
                        (int)(_windowSize.Y - pcmd.ClipRect.W), // OpenGL Y origin is bottom
                        (int)(pcmd.ClipRect.Z - pcmd.ClipRect.X),
                        (int)(pcmd.ClipRect.W - pcmd.ClipRect.Y)
                        );

                // Bind texture and draw
                GL.BindTexture(TextureTarget.Texture2D, (int)pcmd.TextureId);
                GL.DrawElements(PrimitiveType.Triangles, (int)pcmd.ElemCount, DrawElementsType.UnsignedShort, (IntPtr)(idxOffset * sizeof(ushort)));

                idxOffset += (ushort)pcmd.ElemCount;
            }
        }

        // Restore modified GL state
        GL.Disable(EnableCap.Blend);
        GL.Enable(EnableCap.CullFace);
        GL.Enable(EnableCap.DepthTest);
        GL.Disable(EnableCap.ScissorTest);

        GL.BindVertexArray(0);
        GL.UseProgram(0);
        GL.BindTexture(TextureTarget.Texture2D, 0);
        GL.ActiveTexture((TextureUnit)lastActiveTexture);
        GL.Viewport(_viewport[0], _viewport[1], _viewport[2], _viewport[3]);
    }

    // Helper for GL state restoration
    private int[] _viewport = new int[4]; 

    public void Resize(Vector2i size) {
        _windowSize = size;
    }

    public void Dispose() {
        GL.DeleteVertexArray(_vertexArrayObject);
        GL.DeleteBuffer(_vertexBuffer);
        GL.DeleteBuffer(_indexBuffer);
        GL.DeleteProgram(_shaderProgram);
        GL.DeleteTexture(_fontTexture);
        ImGui.DestroyContext();
    }
}
