namespace Celeste.Mod.FlockOfTheFlower;

public class FlockOfTheFlowerModule : EverestModule
{
    public static FlockOfTheFlowerModule Instance { get; private set; }

    public FlockOfTheFlowerModule()
    {
        Instance = this;
    #if DEBUG
        // debug builds use verbose logging
        Logger.SetLogLevel(nameof(FlockOfTheFlower), LogLevel.Verbose);
    #else
        // release builds use info logging to reduce spam in log files
        Logger.SetLogLevel(nameof(FlockOfTheFlower), LogLevel.Info);
    #endif
    }

    public override void Load()
    {
    }

    public override void Unload()
    {
    }
}
