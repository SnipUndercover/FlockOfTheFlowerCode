using System.Collections;
using Celeste.Mod.MaxHelpingHand.Entities;
using Microsoft.Xna.Framework;
using Monocle;

namespace Celeste.Mod.FlockOfTheFlower;

internal class PinkShopCutscene(Player player, PinkNpc pink) : CutsceneEntity
{
    private const string MoveHeartFlag = "testmove";

    private bool MovementCompleted;

    public override void OnBegin(Level level)
        => Add(new Coroutine(Cutscene(level)));

    private IEnumerator Cutscene(Level level)
    {
        player.StateMachine.State = Player.StDummy;
        player.Facing = Facings.Right;
        yield return 0.2f;
        yield return level.ZoomTo(new Vector2(120, 120), zoom: 1.8f, duration: 0.5f);
        yield return Textbox.Say("dewdrop_cliffs_shopconvo",
            PinkNoticesPlayer, PinkHopsOffCounter, PinkSummonsCrystalHeart, MadelinePaysPink);
        yield return level.ZoomBack(0.3f);

        EndCutscene(level);
    }

    private IEnumerator PinkNoticesPlayer()
    {
        pink.Sprite.Play("notice");
        yield break;
    }

    private IEnumerator PinkHopsOffCounter()
    {
        yield return player.DummyWalkTo(470, walkBackwards: true, speedMultiplier: 0.7f);

        pink.Sprite.Play("dismount");
        pink.Sprite.OnFrameChange = _ =>
        {
            if (pink.Sprite.CurrentAnimationFrame != 14)
                return;
            pink.Sprite.Scale = new Vector2(-1.4f, 0.6f);
            Dust.Burst(pink.Position, Calc.Up, 8);
            pink.Sprite.OnFrameChange = null;
        };
        yield return 0.1f;
        Audio.Play("event:/dewdrop_sunsetcliffs/shop/pink_getoffofdesk");
        yield return CameraTo(new Vector2(365, -1808), duration: 0.85f);

        yield return 0.1f;
    }

    private IEnumerator PinkSummonsCrystalHeart()
    {
        pink.Sprite.Play("summon");
        Audio.Play("event:/dewdrop_sunsetcliffs/shop/pink_summon");
        yield return 0.8f;

        Level.Session.SetFlag(MoveHeartFlag);
        yield return CameraTo(new Vector2(365, -1818), duration: 0.85f);
        Audio.Play("event:/dewdrop_sunsetcliffs/shop/heart_appear");

        player.DummyAutoAnimate = false;
        player.Sprite.Play(PlayerSprite.LookUp);
        yield return 1.5f;

        player.DummyAutoAnimate = true;
        yield return 0.2f;
    }

    private IEnumerator MadelinePaysPink()
    {
        yield return player.DummyWalkTo(486, speedMultiplier: 0.7f);
        yield return 0.45f;

        yield return player.DummyWalkTo(450, speedMultiplier: 0.7f);
        MovementCompleted = true;
        yield return 0.9f;

        player.Facing = Facings.Right;
        yield return 0.5f;
    }

    public override void OnEnd(Level level)
    {
        player.StateMachine.State = Player.StNormal;
        if (!MovementCompleted)
            player.MoveToX(450);
        level.Session.SetFlag(PinkNpc.CutsceneCompleteFlag);
        if (!WasSkipped)
            return;

        level.ResetZoom();
        player.Facing = Facings.Right;
        pink.Sprite.Play("idleA");

        if (!level.Session.GetFlag(MoveHeartFlag))
        {
            level.Session.SetFlag(MoveHeartFlag);
            Audio.Play("event:/dewdrop_sunsetcliffs/shop/heart_appear");
        }
    }
}
