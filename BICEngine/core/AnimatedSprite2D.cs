/******************************************************************************
 *
 *  File: AnimatedSprite2D.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Animates sprites based on a fixed FPS.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using Raylib_cs;
using System.Numerics;

namespace BICEngine.core;



/// <summary>
/// Sprite node that contains one or multiple textures to play for one or multiple animations.
/// Each texture can have it's own part displayed on the screen.
/// </summary>
public class AnimatedSprite2D : Sprite2D
{

    public readonly Signal AnimationChanged;
    public readonly Signal AnimationFinished;
    public readonly Signal AnimationLooped;


    /// <summary>
    /// General info related to an animation
    /// </summary>
    public struct AnimationInfo
    {
        public readonly Vector2 FrameSize;
        public readonly ushort FPS, FramesNr, TextureId;
        public readonly int AnimationRow, AnimationCollumn;
        public readonly Texture2D Texture;

        public AnimationInfo(Vector2 frameSize, int animationRow, int animationCollumn, ushort framesNr, ushort fps, ushort textureId)
        {
            FrameSize = frameSize;
            AnimationRow = animationRow;
            AnimationCollumn = animationCollumn;
            FramesNr = framesNr;
            TextureId = textureId;
            FPS = fps;
        }
    }

    private ushort _leftmostFrameIndex;
    private ushort _rightmostFrameIndex;
    private float _frameProgress = 0.0f;
    private float _fps = 60.0f;
    private int _animationPlaying = -1;
    private readonly List<Texture2D> _textures = [];
    private readonly Dictionary<int, AnimationInfo> _animationInfo = [];
    private bool _isRunning = false;


    /// <summary>
    /// Inits signals.
    /// </summary>
    /// <param name="game">Reference to the game this node is part off</param>
    /// <param name="position">Relative position</param>
    /// <param name="scale">Relative scale</param>
    /// <param name="rotation">Relative rotation</param>
    public AnimatedSprite2D(Game game, Vector2 position = default, Vector2? scale = null, float rotation = 0.0f) : base(game, position, scale, rotation)
    {
        AnimationChanged = new(this);
        AnimationFinished = new(this);
        AnimationLooped = new(this);
    }


    public bool IsPlaying { get; private set; } = false;

    public bool IsLooping { get; set; }

    public int AutoPlay { get; set; } = -1;

    public float PlayingSpeed { get; private set; }

    public float DeafultPlayingSpeed { get; set; } = 1.0f;


    /// <summary>
    /// Adds a new animation. Can reuse the same texture or add a new one.
    /// </summary>
    /// <param name="animationId">Used to uniquely identify an animation</param>
    /// <param name="texture">Texture used by this animation</param>
    /// <param name="frameSize">The size of a frame for this animation</param>
    /// <param name="animationRow">Fron which row does this animation start</param>
    /// <param name="animationCollumn">From which collumn does this animation start</param>
    /// <param name="framesNr">Nr of frames for this animation</param>
    /// <param name="fps">How fast this animation will update it's frames. The final animation speed also considers PlayingSpeed</param>
    public void AddAnimation(int animationId, Texture2D texture, Vector2 frameSize, int animationRow, int animationCollumn, ushort framesNr, ushort fps)
    {
        ushort id = (ushort)_textures.Count;
        for(ushort i = 0; i < _textures.Count; ++i)
            if (_textures[i].Id == texture.Id)
            {
                id = i;
                break;
            }
        if (id == _textures.Count)
            _textures.Add(texture);
        AnimationInfo animInfo = new(frameSize, animationRow, animationCollumn, framesNr, fps, id);
        _animationInfo[animationId] = animInfo;
    }


    /// <summary>
    /// Play new animation or change speed of current animation
    /// </summary>
    /// <param name="animationId">Used to uniquely identify an animation</param>
    /// <param name="customSpeed">If different than 0, sets PlayingSpeed to this value. If the value is negative, the animation will be played backwards. The final animation speed also considers AnimationInfo.FPS</param>
    /// <param name="isLooping">If this is true, the animation will start again when it was supposed to end</param>
    public void Play(int animationId = -1, float customSpeed = 0.0f, bool isLooping = false)
    {
        bool animationChanged = false;
        if (animationId != -1 && animationId != _animationPlaying)
        {
            animationChanged = true;
            if (!_animationInfo.ContainsKey(animationId))
                return;
            AnimationInfo animInfo = _animationInfo[animationId];
            FrameSize = animInfo.FrameSize;
            Texture = _textures[animInfo.TextureId];
            CalculateHAndVFrames(_textures[animInfo.TextureId].Width, _textures[animInfo.TextureId].Height);
            _leftmostFrameIndex = (ushort)(animInfo.AnimationRow * HFrames + animInfo.AnimationCollumn);
            _rightmostFrameIndex = (ushort)(_leftmostFrameIndex + animInfo.FramesNr - 1);
            IsLooping = isLooping;
            _frameProgress = 0.0f;
            _fps = animInfo.FPS;
            AnimationChanged.EmitSignal();
        }
        _isRunning = true;
        _animationPlaying = animationId;

        if (customSpeed == 0)
            PlayingSpeed = DeafultPlayingSpeed;
        else
            PlayingSpeed = customSpeed;

        if (animationChanged)
        {
            if (PlayingSpeed < 0)
                Frame = _rightmostFrameIndex;
            else
                Frame = _leftmostFrameIndex;
        }
    }

    /// <summary>
    /// Stops current animation playing
    /// </summary>
    public void Stop()
    {
        _frameProgress = 0.0f;
        _isRunning = false;
    }

    /// <summary>
    /// Pauses current animation playing
    /// </summary>
    public void Pause()
    {
        _isRunning = false;
    }

    /// <summary>
    /// Resumes current animation if it was paused or stopped
    /// </summary>
    public void Continue()
    {
        _isRunning = true;
    }

    /// <summary>
    /// Updates the progress of the animation
    /// </summary>
    public override void Update(float delta)
    {
        base.Update(delta);
        if (_isRunning)
        {
            _frameProgress += delta * PlayingSpeed * _fps;
            if (PlayingSpeed < 0.0f)
            {
                while (_frameProgress < 0.0f)
                {
                    _frameProgress += 1.0f;
                    if (Frame - 1 < _leftmostFrameIndex)
                    {
                        if (IsLooping)
                        {
                            Frame = _rightmostFrameIndex;
                            AnimationLooped.EmitSignal();
                        }
                        else
                        {
                            Stop();
                            AnimationFinished.EmitSignal();
                        }
                    }
                    else
                        --Frame;
                }
            }
            else
            {
                while (_frameProgress > 1.0f)
                {
                    _frameProgress -= 1.0f;
                    if (Frame + 1 > _rightmostFrameIndex)
                    {
                        if (IsLooping)
                        {
                            Frame = _leftmostFrameIndex;
                            AnimationLooped.EmitSignal();
                        }
                        else
                        {
                            Stop();
                            AnimationFinished.EmitSignal();
                        }
                    }
                    else
                        ++Frame;

                }
            }
        }
    }


    /// <summary>
    /// Set frame and progress for the animation, the progress is related to the current frame and can be between 0 and 1
    /// (for example if the FPS for the current animation is set to 
    /// </summary>
    /// <param name="frame">Which frame should be set as current frame</param>
    /// <param name="progress">Progress is the % of the time spent on the current frame, can be between 0 and 1</param>
    public void SetFrameAndProgress(ushort frame, float progress = 0)
    {
        Frame = frame;
        _frameProgress = progress;
    }

}
