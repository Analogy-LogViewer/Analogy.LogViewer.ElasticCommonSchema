using Analogy.LogViewer.Template.Managers;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Text.Json;

namespace Analogy.LogViewer.ElasticCommonSchema.Managers
{
    public class UserSettingsManager
    {
        private static readonly Lazy<UserSettingsManager> Instance = new Lazy<UserSettingsManager>(() => new UserSettingsManager());
        private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
        {
            AllowTrailingCommas = true,
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
        };
        private static readonly ECSSettingsWinFormsJsonSerializerContext SerializerContext = new ECSSettingsWinFormsJsonSerializerContext(SerializerOptions);

        public static UserSettingsManager UserSettings { get; set; } = Instance.Value;

        private string LocalSettingFileName { get; } = "Analogy.ElasticCommonSchema.Settings.json";

        public string SerilogPerUserFileSetting => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Analogy.LogViewer", LocalSettingFileName);

        public ECSSettings Settings { get; set; } = new ECSSettings();

        public UserSettingsManager()
        {
            var loaded = LoadFileSettings(LocalSettingFileName, true);
            if (!loaded)
            {
                LoadFileSettings(SerilogPerUserFileSetting, false);
            }
        }

        private bool LoadFileSettings(string localSettingFileName, bool optional)
        {
            if (File.Exists(localSettingFileName))
            {
                try
                {
                    string data = File.ReadAllText(localSettingFileName);
                    Settings = JsonSerializer.Deserialize(data, SerializerContext.ECSSettings) ?? new ECSSettings();
                    EnsureDefaultSettings();
                    return true;
                }
                catch (Exception ex)
                {
                    LogManager.Instance.LogWarning($"Error loading user setting file: {ex.Message}", "Analogy Serilog Parser");
                    Settings = new ECSSettings();
                    EnsureDefaultSettings();
                    return true;
                }
            }

            if (!optional)
            {
                Settings = new ECSSettings();
                EnsureDefaultSettings();
            }

            return false;
        }

        public void Save()
        {
            try
            {
                if (File.Exists(LocalSettingFileName))
                {
                    try
                    {
                        File.Delete(LocalSettingFileName);
                    }
                    catch (Exception e)
                    {
                        LogManager.Instance.LogError($"Error deleting local file: {e.Message}");
                    }
                }

                File.WriteAllText(SerilogPerUserFileSetting, JsonSerializer.Serialize(Settings, SerializerContext.ECSSettings));
            }
            catch (Exception e)
            {
                LogManager.Instance.LogError(e, "Error saving settings: " + e.Message);
            }
        }

        private void EnsureDefaultSettings()
        {
            if (string.IsNullOrEmpty(Settings.FileOpenDialogFilters))
            {
                Settings.FileOpenDialogFilters = "All Supported formats (*.Clef;*.log;*.gz)|*.clef;*.log;*.gz|Clef format (*.clef)|*.clef|Plain log text file (*.log)|*.log|GZIP file (*.gz)|*.gz";
            }
        }
    }
}