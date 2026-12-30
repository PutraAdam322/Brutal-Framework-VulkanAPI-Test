using Brutal.GlfwApi;
using Brutal.Numerics;
using Brutal.NativeFileDialogApi;
using System.Diagnostics;

if (!Glfw.Init()) throw new Exception("Failed to initialize GLFW");

try
{
    if (!Glfw.VulkanSupported()) throw new Exception("Vulkan is not available");

    Glfw.WindowHint(
        GlfwWindowHint.ClientApi,
        Glfw.Constants.GLFW_NO_API
    );

    NativeFileDialog.Initialize();
    
    try
    {

        using var window = Glfw.CreateWindow(
            new GlfwWindow.CreateInfo
            {
                Title = "BRUTAL Vulkan Triangle",
                Size = new int2(1280, 720)
            }
        );

        var mesh = MeshImport.OpenDialogAndLoad();

        if (mesh is null)
        {
            return;
        }

        // Initialize Vulkan using our renderer.
        using var renderer = new VulkanRenderer(window, mesh);

        var bounds = MeshBounds.Calculate(mesh);

        Console.WriteLine("Application is running.");

        var camera = new OrbitCamera();
        //var stopwatch = Stopwatch.StartNew();

        float aspectRatio = (float)renderer.Width/renderer.Height;

        camera.Frame(bounds, aspectRatio);

        var controller = new CameraController(window, camera, bounds);

        Console.WriteLine("Controls:");
        Console.WriteLine("Left drag: Orbit");
        Console.WriteLine("Right drag: Pan");
        Console.WriteLine("Scroll: Zoom");
        Console.WriteLine("F: Frame model");
        Console.WriteLine("Esc: Exit");

        while (!window.ShouldClose)
        {
            Glfw.PollEvents();

            if (window.ShouldClose) break;

            var framebufferSize = window.FramebufferSize;

            if (framebufferSize.X == 0 || framebufferSize.Y == 0)
            {
                System.Threading.Thread.Sleep(16);
                continue;
            }

            aspectRatio = (float)renderer.Width/renderer.Height;

            controller.Update(aspectRatio);

            var mvp = camera.ViewProjection(aspectRatio);

            renderer.DrawFrame(mvp);
        }
    } finally
    {
        NativeFileDialog.Shutdown();
    }
}
finally
{
    Glfw.Terminate();
}