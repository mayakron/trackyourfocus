using System.Configuration;
using System.Drawing;

namespace TrackYourFocus
{
    internal static class Configuration
    {
        public static readonly Color AlarmBackgroundColor = ColorTranslator.FromHtml(ConfigurationManager.AppSettings["AlarmBackgroundColor"]);

        public static readonly Color BreakBackgroundColor = ColorTranslator.FromHtml(ConfigurationManager.AppSettings["BreakBackgroundColor"]);

        public static readonly bool FlashWindowIfMinimizedOnBreak = ConfigurationManager.AppSettings["FlashWindowIfMinimizedOnBreak"].Equals("True", System.StringComparison.OrdinalIgnoreCase);

        public static readonly Color FocusBackgroundColor = ColorTranslator.FromHtml(ConfigurationManager.AppSettings["FocusBackgroundColor"]);

        public static readonly string LogFilePath = ConfigurationManager.AppSettings["LogFilePath"];

        public static readonly bool RestoreWindowIfMinimizedOnBreak = ConfigurationManager.AppSettings["RestoreWindowIfMinimizedOnBreak"].Equals("True", System.StringComparison.OrdinalIgnoreCase);

        public static readonly int SuggestBreakAfterSeconds = int.Parse(ConfigurationManager.AppSettings["SuggestBreakAfterSeconds"]);
    }
}