namespace PyScript.Run.GUI
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gbxInut = new GroupBox();
            btnSearchInputFile = new Button();
            tbxInputFileName = new TextBox();
            gpxOutput = new GroupBox();
            btnSelectOutputFile = new Button();
            tbxOutputFileName = new TextBox();
            btnRun = new Button();
            statusStrip = new StatusStrip();
            tsProgressBar = new ToolStripProgressBar();
            tsslDuration = new ToolStripStatusLabel();
            gbxInut.SuspendLayout();
            gpxOutput.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // gbxInut
            // 
            gbxInut.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbxInut.Controls.Add(btnSearchInputFile);
            gbxInut.Controls.Add(tbxInputFileName);
            gbxInut.Location = new Point(12, 12);
            gbxInut.Name = "gbxInut";
            gbxInut.Size = new Size(600, 60);
            gbxInut.TabIndex = 0;
            gbxInut.TabStop = false;
            gbxInut.Text = "Input file";
            // 
            // btnSearchInputFile
            // 
            btnSearchInputFile.Location = new Point(514, 20);
            btnSearchInputFile.Name = "btnSearchInputFile";
            btnSearchInputFile.Size = new Size(80, 25);
            btnSearchInputFile.TabIndex = 1;
            btnSearchInputFile.Text = "&Open";
            btnSearchInputFile.UseVisualStyleBackColor = true;
            btnSearchInputFile.Click += BtnSearchInputFile_Click;
            // 
            // tbxInputFileName
            // 
            tbxInputFileName.Location = new Point(6, 22);
            tbxInputFileName.Name = "tbxInputFileName";
            tbxInputFileName.Size = new Size(502, 23);
            tbxInputFileName.TabIndex = 0;
            // 
            // gpxOutput
            // 
            gpxOutput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gpxOutput.Controls.Add(btnSelectOutputFile);
            gpxOutput.Controls.Add(tbxOutputFileName);
            gpxOutput.Location = new Point(12, 78);
            gpxOutput.Name = "gpxOutput";
            gpxOutput.Size = new Size(600, 60);
            gpxOutput.TabIndex = 1;
            gpxOutput.TabStop = false;
            gpxOutput.Text = "Output file";
            // 
            // btnSelectOutputFile
            // 
            btnSelectOutputFile.Location = new Point(514, 20);
            btnSelectOutputFile.Name = "btnSelectOutputFile";
            btnSelectOutputFile.Size = new Size(80, 25);
            btnSelectOutputFile.TabIndex = 1;
            btnSelectOutputFile.Text = "&Select";
            btnSelectOutputFile.UseVisualStyleBackColor = true;
            btnSelectOutputFile.Click += BtnSelectOutputFile_Click;
            // 
            // tbxOutputFileName
            // 
            tbxOutputFileName.Location = new Point(6, 22);
            tbxOutputFileName.Name = "tbxOutputFileName";
            tbxOutputFileName.Size = new Size(502, 23);
            tbxOutputFileName.TabIndex = 0;
            // 
            // btnRun
            // 
            btnRun.Location = new Point(526, 144);
            btnRun.Name = "btnRun";
            btnRun.Size = new Size(80, 25);
            btnRun.TabIndex = 0;
            btnRun.Text = "&Run";
            btnRun.UseVisualStyleBackColor = true;
            btnRun.Click += BtnRun_Click;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { tsProgressBar, tsslDuration });
            statusStrip.Location = new Point(0, 179);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(624, 22);
            statusStrip.TabIndex = 3;
            statusStrip.Text = "statusStrip1";
            // 
            // tsProgressBar
            // 
            tsProgressBar.Name = "tsProgressBar";
            tsProgressBar.Size = new Size(100, 16);
            tsProgressBar.Style = ProgressBarStyle.Marquee;
            tsProgressBar.Visible = false;
            // 
            // tsslDuration
            // 
            tsslDuration.Name = "tsslDuration";
            tsslDuration.Size = new Size(34, 17);
            tsslDuration.Text = "00:00";
            tsslDuration.Visible = false;
            tsslDuration.VisibleChanged += TsslDuration_VisibleChanged;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(624, 201);
            Controls.Add(statusStrip);
            Controls.Add(btnRun);
            Controls.Add(gpxOutput);
            Controls.Add(gbxInut);
            MinimumSize = new Size(640, 240);
            Name = "MainForm";
            Text = "Python Script Runner";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            gbxInut.ResumeLayout(false);
            gbxInut.PerformLayout();
            gpxOutput.ResumeLayout(false);
            gpxOutput.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gbxInut;
        private Button btnSearchInputFile;
        private TextBox tbxInputFileName;
        private GroupBox gpxOutput;
        private Button btnSelectOutputFile;
        private TextBox tbxOutputFileName;
        private Button btnRun;
        private StatusStrip statusStrip;
        private ToolStripProgressBar tsProgressBar;
        private ToolStripStatusLabel tsslDuration;
    }
}
