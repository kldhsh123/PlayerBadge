using System;
using System.Collections.Generic;
using System.IO;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using LabApi.Loader.Features.Paths;
using MEC;

namespace PlayerBadge
{
    public class BadgeManager
    {
        private static readonly string[] AvailableColors = { "red", "yellow", "cyan", "green", "aqua", "pink", "white", "orange" };

        private readonly Dictionary<string, BadgeData> _badges = new Dictionary<string, BadgeData>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<Player> _rainbowPlayers = new HashSet<Player>();

        private CoroutineHandle _rainbowCoroutine;
        private int _currentColorIndex;

        public void LoadBadges()
        {
            try
            {
                var configPath = ResolveConfigPath();
                var directory = Path.GetDirectoryName(configPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                if (!File.Exists(configPath))
                    CreateExampleConfigFile(configPath);

                _badges.Clear();
                _rainbowPlayers.Clear();

                var hasRainbow = false;
                var debug = PlayerBadgePlugin.Instance.Config.Debug;

                foreach (var line in File.ReadAllLines(configPath))
                {
                    var badge = BadgeData.ParseFromConfigLine(line);
                    if (badge == null)
                        continue;

                    _badges[badge.UserId] = badge;
                    if (badge.IsRainbow)
                        hasRainbow = true;

                    Logger.Debug($"Loaded badge: {badge}", debug);
                }

                Logger.Debug($"Loaded {_badges.Count} player badge entries.", debug);

                if (hasRainbow)
                    StartRainbowBadges();
                else
                    StopRainbowBadges();
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to load badge configuration: {ex.Message}");
            }
        }

        public void ApplyBadgeToPlayer(Player player)
        {
            if (player == null || string.IsNullOrEmpty(player.UserId) || !_badges.TryGetValue(player.UserId, out var badge))
                return;

            try
            {
                var debug = PlayerBadgePlugin.Instance.Config.Debug;
                player.GroupName = badge.Text;

                if (badge.IsRainbow)
                {
                    _rainbowPlayers.Add(player);
                    player.GroupColor = AvailableColors[_currentColorIndex];
                    Logger.Debug($"Applied rainbow badge to {player.Nickname}: {badge.Text}", debug);
                }
                else
                {
                    player.GroupColor = badge.Color;
                    Logger.Debug($"Applied badge to {player.Nickname}: {badge.Text} ({badge.Color})", debug);
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to apply badge to {player.Nickname}: {ex.Message}");
            }
        }

        public void StopRainbowBadges()
        {
            if (_rainbowCoroutine.IsRunning)
                Timing.KillCoroutines(_rainbowCoroutine);

            _rainbowPlayers.Clear();
        }

        public void RemoveRainbowPlayer(Player player)
        {
            if (player != null)
                _rainbowPlayers.Remove(player);
        }

        private string ResolveConfigPath()
        {
            var configuredPath = PlayerBadgePlugin.Instance.Config.ConfigFilePath;
            var fileName = string.IsNullOrWhiteSpace(configuredPath) ? "PlayerBadge.txt" : configuredPath;
            return Path.IsPathRooted(fileName)
                ? fileName
                : Path.Combine(PathManager.Configs.FullName, fileName);
        }

        private void CreateExampleConfigFile(string configPath)
        {
            var exampleContent =
                "# PlayerBadge Configuration\n" +
                "# Format: PlayerId@Platform:Color:BadgeText\n" +
                "# Colors: red, yellow, cyan, green, aqua, pink, white, orange, rainbow\n" +
                "# Examples:\n" +
                "# 76561198000000000@steam:red:Admin\n" +
                "# 123456789@discord:rainbow:VIP\n" +
                "# 76561198111111111@steam:green:Tester\n";

            File.WriteAllText(configPath, exampleContent);
            Logger.Info($"Created example badge configuration file: {configPath}");
        }

        private void StartRainbowBadges()
        {
            if (_rainbowCoroutine.IsRunning)
                Timing.KillCoroutines(_rainbowCoroutine);

            _rainbowCoroutine = Timing.RunCoroutine(RainbowBadgeCoroutine());
        }

        private IEnumerator<float> RainbowBadgeCoroutine()
        {
            while (true)
            {
                var interval = Math.Max(0.1f, PlayerBadgePlugin.Instance.Config.RainbowInterval);
                yield return Timing.WaitForSeconds(interval);

                if (_rainbowPlayers.Count == 0)
                    continue;

                _currentColorIndex = (_currentColorIndex + 1) % AvailableColors.Length;
                var currentColor = AvailableColors[_currentColorIndex];

                List<Player> playersToRemove = null;
                foreach (var player in _rainbowPlayers)
                {
                    if (player == null || !player.IsOnline)
                    {
                        if (playersToRemove == null)
                            playersToRemove = new List<Player>();

                        playersToRemove.Add(player);
                        continue;
                    }

                    try
                    {
                        player.GroupColor = currentColor;
                    }
                    catch (Exception ex)
                    {
                        Logger.Error($"Failed to update rainbow badge for {player.Nickname}: {ex.Message}");
                        if (playersToRemove == null)
                            playersToRemove = new List<Player>();

                        playersToRemove.Add(player);
                    }
                }

                if (playersToRemove == null)
                    continue;

                foreach (var player in playersToRemove)
                    _rainbowPlayers.Remove(player);
            }
        }
    }
}
