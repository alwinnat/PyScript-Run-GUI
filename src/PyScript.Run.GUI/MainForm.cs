using Python.Runtime;
using System.Diagnostics;
using Timer = System.Windows.Forms.Timer;

namespace PyScript.Run.GUI
{
    public partial class MainForm : Form
    {
        private readonly AppSettings _settings;
        private readonly Timer _timer;
        private readonly Stopwatch _stopwatch;

        public MainForm()
        {
            InitializeComponent();

            _settings = AppSettings.Load(
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "PyScriptRunner", "AppConfig.json"));

            _stopwatch = new();

            _timer = new() { Interval = 1000 };
            _timer.Tick += (s, e) =>
            {
                tsslDuration.Text = $"{_stopwatch.Elapsed:mm\\:ss}";
            };
        }

        public void ShowError(string text) => MessageBox.Show(this, text, "Error...", MessageBoxButtons.OK, MessageBoxIcon.Error);

        #region Event-Handling Methods
        private void MainForm_Load(object sender, EventArgs e)
        {
            tbxInputFileName.Text = _settings.InputFileName;
            tbxOutputFileName.Text = _settings.outputFileName;
        }

        private async void MainForm_FormClosing(object sender, FormClosingEventArgs e) => await _settings.SaveAsync();

        private void BtnSearchInputFile_Click(object sender, EventArgs e)
        {
            using var openFileDialog = new OpenFileDialog
            {
                Title = "Open input file...",
                Filter = "All Files (*.*)|*.*",
            };
            if (!string.IsNullOrWhiteSpace(tbxInputFileName.Text))
            {
                var inputFile = new FileInfo(tbxInputFileName.Text);

                if (Directory.Exists(inputFile.DirectoryName))
                    openFileDialog.InitialDirectory = inputFile.DirectoryName;

                if (inputFile.Exists)
                    openFileDialog.FileName = inputFile.Name;
            }
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                tbxInputFileName.Text = openFileDialog.FileName;
                _settings.InputFileName = openFileDialog.FileName;
            }
        }

        private void BtnSelectOutputFile_Click(object sender, EventArgs e)
        {
            using var saveFileDialog = new SaveFileDialog
            {
                Title = "Select output file...",
                Filter = "All Files (*.*)|*.*",
            };
            if (!string.IsNullOrWhiteSpace(tbxOutputFileName.Text))
            {
                var outputFile = new FileInfo(tbxOutputFileName.Text);

                if (Directory.Exists(outputFile.DirectoryName))
                    saveFileDialog.InitialDirectory = outputFile.DirectoryName;

                saveFileDialog.FileName = outputFile.Name;
            }
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                tbxOutputFileName.Text = saveFileDialog.FileName;
                _settings.outputFileName = saveFileDialog.FileName;
            }
        }

        private async void BtnRun_Click(object sender, EventArgs e)
        {
            try
            {
                #region Input Guards
                string inputFileName = tbxInputFileName.Text;

                if (string.IsNullOrWhiteSpace(inputFileName) || !File.Exists(inputFileName))
                {
                    ShowError("Input file does not exist.");
                    return;
                }
                string outputFileName = tbxOutputFileName.Text;

                if (string.IsNullOrWhiteSpace(outputFileName))
                {
                    ShowError("Output file is not specified.");
                    return;
                }
                string? dllPath = _settings.PythonDllPath;

                if (string.IsNullOrWhiteSpace(dllPath))
                {
                    const string PYDLL_ENV_VAR = "PYTHONNET_PYDLL";
                    dllPath = Environment.GetEnvironmentVariable(PYDLL_ENV_VAR);

                    if (!string.IsNullOrWhiteSpace(dllPath))
                        throw new InvalidOperationException("Environment variable 'PYTHONNET_PYDLL' with the path to 'python3xx.dll' is not specified.");
                }
                if (!File.Exists(dllPath))
                    throw new InvalidOperationException($"Library '{dllPath}' does not exist.");
                #endregion

                tsProgressBar.Visible = true;
                tsslDuration.Visible = true;

                await Task.Run(() =>
                {
                    Runtime.PythonDLL = dllPath;
                    PythonEngine.Initialize();
                    PythonEngine.BeginAllowThreads();

                    var scriptPath = Path.GetDirectoryName(_settings.ScriptFileName) ?? ".";

                    using (Py.GIL())
                    {
                        var sys = Py.Import("sys");
                        sys.GetAttr("path").InvokeMethod("append", new PyString(scriptPath));

                        var scriptModule = Py.Import(Path.GetFileNameWithoutExtension(_settings.ScriptFileName)!);
                        scriptModule!.GetAttr("run").Invoke(new PyString(inputFileName), new PyString(outputFileName));
                    }
                });
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
            finally
            {
                tsProgressBar.Visible = false;
                tsslDuration.Visible = false;
            }
        }

        private void TsslDuration_VisibleChanged(object sender, EventArgs e)
        {
            if (tsProgressBar.Visible)
            {
                _timer.Start();
                _stopwatch.Start();
            }
            else
            {
                _timer.Stop();
                _stopwatch.Stop();
            }
        }
        #endregion
    }
}
