using System.Configuration;

namespace Pomodoro.Properties
{
    public sealed partial class Settings : ApplicationSettingsBase
    {
        private static readonly Settings _default = new Settings();

        public static Settings Default => _default;

        [UserScopedSetting]
        [DefaultSettingValue("25")]
        public int FocusMinutes
        {
            get => (int)this["FocusMinutes"];
            set => this["FocusMinutes"] = value;
        }

        [UserScopedSetting]
        [DefaultSettingValue("5")]
        public int BreakMinutes
        {
            get => (int)this["BreakMinutes"];
            set => this["BreakMinutes"] = value;
        }
    }
}
