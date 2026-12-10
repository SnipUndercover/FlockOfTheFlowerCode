using Celeste.Mod.Entities;
using Microsoft.Xna.Framework;
using Monocle;

namespace Celeste.Mod.FlockOfTheFlower;

[Tracked]
[CustomEntity($"{nameof(FlockOfTheFlower)}/{nameof(PinkNpc)}")]
public class PinkNpc : NPC
{
    private const string LogId = $"{nameof(FlockOfTheFlower)}/{nameof(PinkNpc)}";
    internal const string CutsceneCompleteFlag = $"{nameof(FlockOfTheFlower)}/{nameof(PinkNpc)}/CutsceneCompleted";

    private readonly TalkComponent _talker;

    public PinkNpc(EntityData data, Vector2 offset) : base(data.Position + offset)
    {
        Add(Sprite = GFX.SpriteBank.Create("pink"));
        Sprite.Scale.X = -1;

        const int TalkerSize = 3 * 8; // 3 tiles

        // justify the talker to bottom center
        const int TalkerX = -TalkerSize / 2;
        const int TalkerY = -TalkerSize;

        const float TalkUiOffsetX = 29.5f;
        const float TalkUiOffsetY = -38f;
        Add(_talker = new TalkComponent(
            new Rectangle(TalkerX, TalkerY, TalkerSize, TalkerSize),
            new Vector2(TalkUiOffsetX, TalkUiOffsetY),
            OnTalk));
    }

    public override void Added(Scene scene)
    {
        base.Added(scene);

        if (scene is not Level level)
        {
            // How Did We Get Here?
            Logger.Warn(LogId, $"Attempted to add a {nameof(PinkNpc)} to a non-{nameof(Level)} scene!");
            RemoveSelf();
            return;
        }

        if (!level.Session.GetFlag(CutsceneCompleteFlag))
            // nothing to do yet, wait for the player to complete the cutscene
            return;

        // set things up as if the cutscene already completed
        _talker.Enabled = false;
        Sprite.Play("idleA");
    }

    /// <inheritdoc />
    public override void Update()
    {
        base.Update();

        // yoinked from Player.orig_UpdateSprite
        Sprite.Scale.X = Calc.Approach(Sprite.Scale.X, -1f, 1.75f * Engine.DeltaTime);
        Sprite.Scale.Y = Calc.Approach(Sprite.Scale.Y, 1f, 1.75f * Engine.DeltaTime);
    }

    private void OnTalk(Player player)
    {
        _talker.Enabled = false;
        Scene.Add(new PinkShopCutscene(player, this));
    }
}
