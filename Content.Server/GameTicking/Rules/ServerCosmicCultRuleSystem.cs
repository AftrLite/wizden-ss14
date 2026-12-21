using Content.Server.RoundEnd;
using Content.Shared.Audio;
using Content.Shared.CosmicCult.Components;
using Content.Shared.GameTicking.Components;
using Content.Shared.GameTicking.Rules;
using Content.Shared.GameTicking.Rules.Components;
using Content.Shared.Mobs;
using Content.Shared.RoundEnd;

namespace Content.Server.GameTicking.Rules;

public sealed partial class ServerCosmicCultRuleSystem : CosmicCultRuleSystem
{
    [Dependency] private RoundEndSystem _roundEnd = default!;

    protected override void ActiveTick(EntityUid uid, CosmicCultRuleComponent component, GameRuleComponent gameRule, float frameTime)
    {
        base.ActiveTick(uid, component, gameRule, frameTime);
        if (component.CultWinTimer is { } winTimer && Timing.CurTime >= winTimer)
            CultWin(uid, component);
    }

    private void CultWin(EntityUid uid, CosmicCultRuleComponent component)
    {
        component.CultWinTimer = null;
        component.CultWin = true;
        AdjustCultObjectiveFinality(1);
        GlobalSound.StopStationEventMusic(component.StationGrid, StationEventMusicType.CosmicCult);
        _roundEnd.EndRound();
    }

    private bool CultistsAlive(CosmicCultRuleComponent cult)
    {
        foreach (var cultist in cult.Cultists)
        {
            if (MobStateSys.IsAlive(cultist))
                return true;
        }
        return false;
    }

    [SubscribeLocalEvent]
    private void OnMobStateChanged(Entity<CosmicCultistComponent> ent, ref MobStateChangedEvent args)
    {
        if (AssociatedGamerule(ent.Owner) is not { } cult || args.NewMobState is MobState.Alive || CultistsAlive(cult))
            return;

        GlobalSound.StopStationEventMusic(cult.Comp.StationGrid, StationEventMusicType.CosmicCult);
        _roundEnd.DoRoundEndBehavior(cult.Comp.RoundEndBehavior, cult.Comp.EvacShuttleTime, cult.Comp.RoundEndTextSender, cult.Comp.RoundEndTextShuttleCall, cult.Comp.RoundEndTextAnnouncement);
        cult.Comp.RoundEndBehavior = RoundEndBehavior.Nothing; // prevent this being called multiple times.
        cult.Comp.CultWin = false;
        cult.Comp.Tier2Timer = null;
        cult.Comp.Tier3Timer = null;
        cult.Comp.FinaleTimer = null;
        cult.Comp.CultWinTimer = null;
        cult.Comp.RiftTimer = null;
        cult.Comp.StigmaTimer = null;
        cult.Comp.BreachTimer = null;
    }
}
