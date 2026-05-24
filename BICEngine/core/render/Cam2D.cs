/******************************************************************************
 *
 *  File: Cam2D.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Follows target and determines what is shown on the screen.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using Raylib_cs;
using System.Diagnostics;
using System.Numerics;

namespace BICEngine.core.render;


/// <summary>
/// Class used to handle Camera2D following its target.
/// It doesn't automatically follow it's parent, meaning it's not enough to add the camera
/// as player's child, its target needs to be set manually. 
/// </summary>
public class Cam2D : Node2D
{

    private Node2D? _target;
    private Viewport2D? _viewport;
    private Vector2 _finalPosition = new(0, 0);


    /// <summary>
    /// Inits offset and Node2D params
    /// </summary>
    /// <param name="game">Reference to the game this node is part off</param>
    /// <param name="position">Relative position</param>
    /// <param name="scale">Relative scale</param>
    /// <param name="rotation">Relative rotation</param>
    /// <param name="offset">Value added to FinalPosition of Camera2D</param>
    public Cam2D(Game game, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f, Vector2 offset = default) : base(game, position, scale, rotation)
    {
        Target = null;
        Offset = offset;
    }

    /// <summary>
    /// Inits target, offset and Node2D params
    /// </summary>
    /// <param name="game">Reference to the game this node is part off</param>
    /// <param name="position">Relative position</param>
    /// <param name="scale">Relative scale</param>
    /// <param name="rotation">Relative rotation</param>
    /// <param name="offset">Value added to FinalPosition of Camera2D</param>
    /// <param name="target">The target camera follows</param>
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


    /// <summary>
    /// Helper function to set the limits of the camera, camera finalposition can't pass these limits
    /// </summary>
    /// <param name="left">left limit</param>
    /// <param name="top">top limit</param>
    /// <param name="right">right limit</param>
    /// <param name="bottom">bottom limit</param>
    public void SetLimits(int left, int top, int right, int bottom)
    {
        Debug.Assert(left <= right && top <= bottom, "Error, inside Cam2D, boundaries are incorrect (left needs to be <= right and top <= bottom)");
        LeftLimit = left;
        TopLimit = top;
        RightLimit = right;
        BottomLimit = bottom;
    }


    
    /// <inheritdoc/>
    public override void Update(float delta)
    {
        base.Update(delta);
        UpdateFinalPos();
    }


    /// <summary>
    /// Creates a Camera2D struct, which has Camera finalposition, camera offset, camera rotation and zoom.
    /// (it's Raylib.Camera2D)
    /// </summary>
    /// <returns>the Raylib.Camera2D with all it's values set</returns>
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


    /// <summary>
    /// Update the FinalPosition camera is set to. It considers target global position,
    /// camera offset, and dragging camera to the center if the flag is set to true.
    /// It also considers the DeadZone and its boundaries
    /// </summary>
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
    //        if (position.x - target.getPosition().x > deadZoneSize.x / 2)
    //            position.x = target.getPosition().x + deadZoneSize.x / 2;
    //        else if (position.x - target.getPosition().x < -deadZoneSize.x / 2)
    //            position.x = target.getPosition().x - deadZoneSize.x / 2;

    //        if (position.y - target.getPosition().y > deadZoneSize.y / 2)
    //            position.y = target.getPosition().y + deadZoneSize.y / 2;
    //        else if (position.y - target.getPosition().y < -deadZoneSize.y / 2)
    //            position.y = target.getPosition().y - deadZoneSize.y / 2;
    //    }


    /// <summary>
    /// Moves camera after the player only if it passed the dead zone
    /// </summary>
    private void HandleDeadZone()
    {

    }

    /// <summary>
    /// moves camera after the player only if Camera position is inside its limits
    /// </summary>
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