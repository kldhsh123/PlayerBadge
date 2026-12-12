using System;
using LabApi.Events.CustomHandlers;
using LabApi.Features;
using LabApi.Features.Console;
using LabApi.Loader.Features.Plugins;

namespace PlayerBadge
{
    public class PlayerBadgePlugin : Plugin<Config>
    {
        public static PlayerBadgePlugin Instance { get; private set; }

        public BadgeManager BadgeManager { get; private set; }

        private EventHandlers _eventHandlers;

        public override string Name => "PlayerBadge";

        public override string Description => "Provides custom server badges for players.";

        public override string Author => "kldhsh123";

        public override Version Version => new Version(2, 0, 0);

        public override Version RequiredApiVersion => new Version(LabApiProperties.CompiledVersion);

        public override void Enable()
        {
            Instance = this;
            BadgeManager = new BadgeManager();
            _eventHandlers = new EventHandlers();

            CustomHandlersManager.RegisterEventsHandler(_eventHandlers);

            Logger.Info("PlayerBadge has been enabled.");
        }

        public override void Disable()
        {
            if (_eventHandlers != null)
                CustomHandlersManager.UnregisterEventsHandler(_eventHandlers);

            BadgeManager?.StopRainbowBadges();

            _eventHandlers = null;
            BadgeManager = null;
            Instance = null;

            Logger.Info("PlayerBadge has been disabled.");
        }
    }
}
