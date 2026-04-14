namespace BICEngine.core.render;


// TODO: finish camera, should inherit Node2D
public class Camera2D
{
//    // Used for drawing on some parts of the screen (or the entire screen)
//    // The cameras are stored in a static array in Game class, needed by all other Nodes when drawing on the screen
//    // to know their camera
//    public class Camera2D extends Node
//    {
//    public Vector2 size;
//    public Vector2 screenPosition;
//    private Vector2 topLeftBoundary;
//    private Vector2 bottomRightBoundary;
//    private Vector2 deadZoneSize = null;
//    private Node target;
//    private boolean debug = false;
//    private WeakReference<Node> weakRef;


//    public Camera2D(Vector2 screenPosition, Vector2 size, Node target)
//    {
//        super(Vector2.ZERO);
//        this.screenPosition = screenPosition.copy();
//        this.size = size.copy();
//        this.target = target;
//        this.target.treeExiting.connectSignal(this, this::onTargetDestroyed);
//        setBoundaries(0, 0, 33 * 48, 17 * 48);
//        this.deadZoneSize = new Vector2(200, 200);
//        Game.cameras.add(this);
//    }

//    // when the target is destroyed, remove the reference so it can get garbage collected
//    public void onTargetDestroyed()
//    {
//        weakRef = new WeakReference<>(this.target);
//        this.target = null;
//    }


//    // set boundaries for camera not to pass
//    public void setBoundaries(int x1, int y1, int x2, int y2)
//    {
//        topLeftBoundary = new Vector2(x1, y1);
//        bottomRightBoundary = new Vector2(x2, y2);
//    }


//    // get global position, used by all objects to get their position on camera
//    public Vector2 getGlobalPos(Vector2 pos)
//    {
//        Vector2 finalPos = new Vector2(pos.x, pos.y);
//        finalPos.x -= position.x - size.x / 2;
//        finalPos.y -= position.y - size.y / 2;

//        return finalPos;
//    }

//    @Override
//    public void update(UpdateContext updateContext)
//    {
//        handleDeadZone();
//        // clamp camera to it's boundaries
//        this.position.clamp(topLeftBoundary.add(size.div(2)), bottomRightBoundary.sub(size.div(2)));
//        super.update(updateContext);
//    }

//    // it's only for debugging for now
//    @Override
//    public void draw(RenderContext renderContext)
//    {
//        if (debug)
//        {
//            if (deadZoneSize != null)
//            {
//                int debugDeadZoneX = (int)((size.x - deadZoneSize.x) / 2);
//                int debugDeadZoneY = (int)((size.y - deadZoneSize.y) / 2);
//                renderContext.g.drawRect(debugDeadZoneX, debugDeadZoneY, (int)deadZoneSize.x, (int)deadZoneSize.y);
//            }
//        }
//        super.draw(renderContext);
//    }

//    // moves camera after the player only if it passed the dead zone
//    private void handleDeadZone()
//    {
//        if (target == null)
//        {
//            // TODO: fix references remaining after queueFree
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

//    // TODO: add screen shake
//}

}


//#include "raylib.h"
//#include <math.h>

//#define MAX_BUILDINGS   100

////------------------------------------------------------------------------------------
//// Program main entry point
////------------------------------------------------------------------------------------
//int main(void)
//    {
//        // Initialization
//        //--------------------------------------------------------------------------------------
//        const int screenWidth = 800;
//        const int screenHeight = 450;

//        InitWindow(screenWidth, screenHeight, "raylib [core] example - 2d camera");

//        Rectangle player = { 400, 280, 40, 40 };
//        Rectangle buildings[MAX_BUILDINGS] = { 0 };
//        Color buildColors[MAX_BUILDINGS] = { 0 };

//        int spacing = 0;

//        for (int i = 0; i < MAX_BUILDINGS; i++)
//        {
//            buildings[i].width = (float)GetRandomValue(50, 200);
//            buildings[i].height = (float)GetRandomValue(100, 800);
//            buildings[i].y = screenHeight - 130.0f - buildings[i].height;
//            buildings[i].x = -6000.0f + spacing;

//            spacing += (int)buildings[i].width;

//            buildColors[i] = (Color){
//                (unsigned char)GetRandomValue(200, 240),
//            (unsigned char)GetRandomValue(200, 240),
//            (unsigned char)GetRandomValue(200, 250),
//            255}
//            ;
//        }

//        Camera2D camera = { 0 };
//        camera.target = (Vector2){ player.x + 20.0f, player.y + 20.0f }
//        ;
//        camera.offset = (Vector2){ screenWidth / 2.0f, screenHeight / 2.0f }
//        ;
//        camera.rotation = 0.0f;
//        camera.zoom = 1.0f;

//        SetTargetFPS(60);                   // Set our game to run at 60 frames-per-second
//                                            //--------------------------------------------------------------------------------------

//        // Main game loop
//        while (!WindowShouldClose())        // Detect window close button or ESC key
//        {
//            // Update
//            //----------------------------------------------------------------------------------
//            // Player movement
//            if (IsKeyDown(KEY_RIGHT)) player.x += 2;
//            else if (IsKeyDown(KEY_LEFT)) player.x -= 2;

//            // Camera target follows player
//            camera.target = (Vector2){ player.x + 20, player.y + 20 }
//            ;

//            // Camera rotation controls
//            if (IsKeyDown(KEY_A)) camera.rotation--;
//            else if (IsKeyDown(KEY_S)) camera.rotation++;

//            // Limit camera rotation to 80 degrees (-40 to 40)
//            if (camera.rotation > 40) camera.rotation = 40;
//            else if (camera.rotation < -40) camera.rotation = -40;

//            // Camera zoom controls
//            // Uses log scaling to provide consistent zoom speed
//            camera.zoom = expf(logf(camera.zoom) + ((float)GetMouseWheelMove() * 0.1f));

//            if (camera.zoom > 3.0f) camera.zoom = 3.0f;
//            else if (camera.zoom < 0.1f) camera.zoom = 0.1f;

//            // Camera reset (zoom and rotation)
//            if (IsKeyPressed(KEY_R))
//            {
//                camera.zoom = 1.0f;
//                camera.rotation = 0.0f;
//            }
//            //----------------------------------------------------------------------------------

//            // Draw
//            //----------------------------------------------------------------------------------
//            BeginDrawing();

//            ClearBackground(RAYWHITE);

//            BeginMode2D(camera);

//            DrawRectangle(-6000, 320, 13000, 8000, DARKGRAY);

//            for (int i = 0; i < MAX_BUILDINGS; i++) DrawRectangleRec(buildings[i], buildColors[i]);

//            DrawRectangleRec(player, RED);

//            DrawLine((int)camera.target.x, -screenHeight * 10, (int)camera.target.x, screenHeight * 10, GREEN);
//            DrawLine(-screenWidth * 10, (int)camera.target.y, screenWidth * 10, (int)camera.target.y, GREEN);

//            EndMode2D();

//            DrawText("SCREEN AREA", 640, 10, 20, RED);

//            DrawRectangle(0, 0, screenWidth, 5, RED);
//            DrawRectangle(0, 5, 5, screenHeight - 10, RED);
//            DrawRectangle(screenWidth - 5, 5, 5, screenHeight - 10, RED);
//            DrawRectangle(0, screenHeight - 5, screenWidth, 5, RED);

//            DrawRectangle(10, 10, 250, 113, Fade(SKYBLUE, 0.5f));
//            DrawRectangleLines(10, 10, 250, 113, BLUE);

//            DrawText("Free 2D camera controls:", 20, 20, 10, BLACK);
//            DrawText("- Right/Left to move player", 40, 40, 10, DARKGRAY);
//            DrawText("- Mouse Wheel to Zoom in-out", 40, 60, 10, DARKGRAY);
//            DrawText("- A / S to Rotate", 40, 80, 10, DARKGRAY);
//            DrawText("- R to reset Zoom and Rotation", 40, 100, 10, DARKGRAY);

//            EndDrawing();
//            //----------------------------------------------------------------------------------
//        }

//        // De-Initialization
//        //--------------------------------------------------------------------------------------
//        CloseWindow();        // Close window and OpenGL context
//                              //--------------------------------------------------------------------------------------

//        return 0;
//    }