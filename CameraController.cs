using Brutal.GlfwApi;
using Brutal.Numerics;

public sealed class CameraController
{
    private readonly GlfwWindow _window;
    private readonly OrbitCamera _camera;
    private MeshBounds _bounds;

    private bool _orbiting;
    private bool _panning;
    private bool _frameKeyHeld;

    private double2 _lastCursor;

    public CameraController(GlfwWindow window, OrbitCamera camera, MeshBounds bounds)
    {
        _window = window;
        _camera = camera;
        _bounds = bounds;

        _lastCursor = window.CursorPos;

        _window.OnScroll += (_, offset) =>
        {
            _camera.Zoom(offset.Y);
        }; 
    }

    public void Update(float aspectRatio)
    {
        HandleKeyboard(aspectRatio);
        HandleMouse();
    }

    public void SetMeshBounds(MeshBounds bounds, float aspectRatio)
    {
        _bounds = bounds;

        // Automatically frame the new model.
        _camera.Frame(bounds, aspectRatio);

        _lastCursor = _window.CursorPos;
        _orbiting = false;
        _panning = false;
    }

    private void HandleKeyboard(float aspectRatio)
    {
        if(_window.GetKey(GlfwKey.Escape) == GlfwKeyAction.Press)  _window.ShouldClose = true;

        bool framePressed = _window.GetKey(GlfwKey.F) == GlfwKeyAction.Press;

        if (framePressed && !_frameKeyHeld) _camera.Frame(_bounds, aspectRatio);

        _frameKeyHeld = framePressed;
    }

    private void HandleMouse()
    {
        var cursor = _window.CursorPos;

        double deltaX = cursor.X - _lastCursor.X;
        double deltaY = cursor.Y - _lastCursor.Y;

        bool leftPressed = _window.GetMouseButton(GlfwMouseButton.Number1) == GlfwButtonAction.Press;
        bool rightPressed = _window.GetMouseButton(GlfwMouseButton.Number2) == GlfwButtonAction.Press;

        if (rightPressed)
        {
            if(_panning) _camera.Pan(deltaX, deltaY);

            _panning = true;
            _orbiting = false;

        } else if (leftPressed)
        {
            if(_orbiting) _camera.Orbit(deltaX,deltaY);

            _panning = false;
            _orbiting = true;
        } else
        {
            _orbiting = false;
            _panning = false;
        }

        _lastCursor= cursor;

    }
}