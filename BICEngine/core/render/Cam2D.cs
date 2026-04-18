using Raylib_cs;
using System.Numerics;

namespace BICEngine.core.render;


public class Cam2D : Node2D
{

    private Node2D? _target;
    private Viewport2D? _viewport;
    private Vector2 _finalPosition = new(0, 0);

    public Cam2D(Game game, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f, Vector2 offset = default) : base(game, position, scale, rotation)
    {
        Target = null;
        Offset = offset;
    }

    public Cam2D(Game game, Vector2 position, Vector2? scale, float rotation, Vector2 offset, Node2D target) : base(game, position, scale, rotation)
    {
        Target = target;
        Offset = offset;
    }

    public Vector2 FinalPosition {
        get => _finalPosition; 
        private set
        {
            _finalPosition = value;
        }
    }


    public Vector2 Offset { get; set; }
    public int LeftLimit { get; set; }
    public int RightLimit { get; set; }
    public int BottomLimit { get; set; }
    public int TopLimit { get; set; }

    public bool HasLimit { get; set; } = false;

    public bool IgnoreRotation { get; set; } = true;

    public bool DragCenter { get; set; } = true;

    public float Zoom { get; set; } = 1.0f;

    public Vector2 DeadZoneSize { get; set; }

    public Node2D? Target {
        get => _target;
        set
        {
            _target = value;
        }
    }

    public Viewport2D? Viewport
    {
        get => _viewport;
        set
        {
            _viewport = value;
        }
    }
    
    
    public void SetLimits(int left, int top, int right, int bottom)
    {
        LeftLimit = left;
        TopLimit = top;
        RightLimit = right;
        BottomLimit = bottom;
    }

    public override void Update(float delta)
    {
        base.Update(delta);
        UpdateFinalPos();
    }

    public Camera2D CreateCamera2D()
    {
        float rotation;
        if (IgnoreRotation)
            rotation = 0;
        else
            rotation = GlobalRotation;
        Camera2D camera2D = new(new(0, 0), FinalPosition, rotation, Zoom);
        return camera2D;
    }

    private void UpdateFinalPos()
    {
        
        if (Node.IsValid(ref _target))
        {
            FinalPosition = _target!.GlobalPosition + Offset;    
        }
        else
        {
            FinalPosition = Offset;
        }
        if (DragCenter && Node.IsValid(ref _viewport))
        {
            FinalPosition += new Vector2(-_viewport!.DestRect.Width / 2 / _viewport!.GlobalScale.X / Zoom, -_viewport!.DestRect.Height / 2 / _viewport!.GlobalScale.Y / Zoom);
        }
        HandleDeadZone();
        if (HasLimit)
            HandleBoundaries();
    }



    // moves camera after the player only if it passed the dead zone
    //    private void handleDeadZone()
    //    {
    //        if (target == null)
    //        {
    //            /*
    //            System.gc();
    //            if (weakRef.get() == null) {
    //                System.out.println("Player has been garbage collected.");
    //            } else {
    //                System.out.println("Player is still referenced somewhere.");
    //            } */
    //            return;
    //        }
    //        if (position.x - target.getPosition().x > deadZoneSize.x / 2)
    //            position.x = target.getPosition().x + deadZoneSize.x / 2;
    //        else if (position.x - target.getPosition().x < -deadZoneSize.x / 2)
    //            position.x = target.getPosition().x - deadZoneSize.x / 2;

    //        if (position.y - target.getPosition().y > deadZoneSize.y / 2)
    //            position.y = target.getPosition().y + deadZoneSize.y / 2;
    //        else if (position.y - target.getPosition().y < -deadZoneSize.y / 2)
    //            position.y = target.getPosition().y - deadZoneSize.y / 2;
    //    }
    private void HandleDeadZone()
    {

    }

    private void HandleBoundaries()
    {
        if (_finalPosition.X < LeftLimit)
            _finalPosition.X = LeftLimit;
        else if (_finalPosition.X > RightLimit)
            _finalPosition.X = RightLimit;

        if (_finalPosition.Y < TopLimit)
            _finalPosition.Y = TopLimit;
        else if (_finalPosition.Y > BottomLimit)
            _finalPosition.Y = BottomLimit;
    }

    // TODO: add screen shake
}