using System;

namespace PlayerBadge
{
    public class BadgeData
    {
        public string UserId { get; }

        public string Color { get; }

        public string Text { get; }

        public bool IsRainbow { get; }

        public BadgeData(string userId, string color, string text)
        {
            UserId = userId;
            Color = color;
            Text = text;
            IsRainbow = color.Equals("rainbow", StringComparison.OrdinalIgnoreCase);
        }

        public static BadgeData ParseFromConfigLine(string configLine)
        {
            if (string.IsNullOrWhiteSpace(configLine))
                return null;

            var trimmed = configLine.Trim();
            if (trimmed.StartsWith("#"))
                return null;

            var parts = trimmed.Split(new[] { ':' }, 3);
            if (parts.Length < 3)
                return null;

            var userId = parts[0].Trim();
            var atIndex = userId.LastIndexOf('@');
            if (atIndex <= 0 || atIndex == userId.Length - 1)
                return null;

            var color = parts[1].Trim();
            var text = parts[2].Trim();
            if (string.IsNullOrEmpty(color) || string.IsNullOrEmpty(text))
                return null;

            return new BadgeData(userId, color, text);
        }

        public override string ToString()
        {
            return $"{UserId}:{Color}:{Text}";
        }
    }
}
