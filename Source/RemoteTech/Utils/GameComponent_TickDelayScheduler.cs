using Verse;

namespace RemoteTech;

public class GameComponent_TickDelayScheduler : GameComponent
{
    public DistributedTickScheduler distScheduler;
    public TickDelayScheduler scheduler;

    public GameComponent_TickDelayScheduler(Game game)
    {
    }

    public override void GameComponentTick()
    {
        if (scheduler == null)
        {
            InitTDS(); // Initialize scheduler if it’s null
        }

        if (distScheduler == null)
        {
            InitDTS(); // Initialize scheduler if it’s null
        }

        var ticksGame = Find.TickManager.TicksGame;
        scheduler?.Tick(ticksGame);
        distScheduler?.Tick(ticksGame);
    }

    public void InitTDS()
    {
        if (scheduler != null)
        {
            return;
        }

        scheduler = new TickDelayScheduler();
        var ticks = Find.TickManager.TicksGame;
        scheduler.Initialize(ticks);
    }

    public void InitDTS()
    {
        if (distScheduler != null)
        {
            return;
        }

        distScheduler = new DistributedTickScheduler();
        var ticks = Find.TickManager.TicksGame;
        distScheduler.Initialize(ticks);
    }

    public override void StartedNewGame()
    {
        InitTDS();
        InitDTS();
    }

    public override void LoadedGame()
    {
        InitTDS();
        InitDTS();
    }
}