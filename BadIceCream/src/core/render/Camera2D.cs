namespace BadIceCream.src.core.render;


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
