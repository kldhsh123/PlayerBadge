using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Console;

namespace PlayerBadge
{
    public class EventHandlers : CustomEventsHandler
    {
        public override void OnPlayerJoined(PlayerJoinedEventArgs ev)
        {
            if (ev.Player == null)
                return;

            Logger.Debug($"Player {ev.Player.Nickname} ({ev.Player.UserId}) joined, checking badge configuration.", PlayerBadgePlugin.Instance.Config.Debug);
            PlayerBadgePlugin.Instance.BadgeManager.ApplyBadgeToPlayer(ev.Player);
        }

        public override void OnPlayerLeft(PlayerLeftEventArgs ev)
        {
            if (ev.Player == null)
                return;

            PlayerBadgePlugin.Instance.BadgeManager.RemoveRainbowPlayer(ev.Player);
            Logger.Debug($"Player {ev.Player.Nickname} left, cleaned up rainbow badge state.", PlayerBadgePlugin.Instance.Config.Debug);
        }

        public override void OnServerWaitingForPlayers()
        {
            Logger.Debug("Waiting for players, reloading badge configuration.", PlayerBadgePlugin.Instance.Config.Debug);
            PlayerBadgePlugin.Instance.BadgeManager.LoadBadges();
        }
    }
}
