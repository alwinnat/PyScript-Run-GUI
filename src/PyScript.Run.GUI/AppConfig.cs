using System.Text.Json;
using System.Text.Json.Serialization;

namespace PyScript.Run.GUI
{
    internal sealed class AppSettings
    {
        #region Statics
        private static readonly JsonSerializerOptions _options = CreateOptions();

        private static JsonSerializerOptions CreateOptions() => new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        #endregion

        #region Public API
        public static string? ApplicationConfigFileName { get; set; }

        [JsonPropertyName("scriptFile")]
        public string? ScriptFileName { get; set; } = @".\PyScript\testrunner.py";

        [JsonPropertyName("pyDllPath")]
        public string? PythonDllPath { get; set; }

        [JsonPropertyName("inputFile")]
        public string? InputFileName { get; set; }

        [JsonPropertyName("outputFile")]
        public string? outputFileName { get; set; }

        /// <summary>
        /// Speichert die Anwendungseinstellungen auf die Festplatte.
        /// </summary>
        public async Task SaveAsync(CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(ApplicationConfigFileName))
                throw new InvalidOperationException("Konfigurationsdatei nicht festgelegt!");

            var directory = Path.GetDirectoryName(ApplicationConfigFileName);

            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            using var stream = File.Create(ApplicationConfigFileName);
            await JsonSerializer.SerializeAsync(stream, this, _options, cancellationToken);
        }

        public static AppSettings Load(string configFileName)
        {
            ApplicationConfigFileName = configFileName;

            try
            {
                if (!File.Exists(ApplicationConfigFileName))
                    throw new FileNotFoundException();

                using var stream = File.OpenRead(ApplicationConfigFileName);
                var settings = JsonSerializer.Deserialize<AppSettings>(stream, _options) ?? new AppSettings();

                return settings;
            }
            catch (Exception)
            {
                return new AppSettings();
            }
        }
        #endregion
    }
}
