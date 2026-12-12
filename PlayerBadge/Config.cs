using System.ComponentModel;

namespace PlayerBadge
{
    public class Config
    {
        [Description("Whether debug logging is enabled.")]
        public bool Debug { get; set; } = false;

        [Description("Path to the badge configuration file. Relative paths are resolved inside the LabAPI configs root directory.")]
        public string ConfigFilePath { get; set; } = "PlayerBadge.txt";

        [Description("Color transition interval in seconds for rainbow badges.")]
        public float RainbowInterval { get; set; } = 0.6f;
    }
}
