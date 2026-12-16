// LibreCanvas - The AI-enabled simple image editor for everyone, born as a school project by GeniusPilot2016
// Copyright (C) 2025 GeniusPilot2016
//
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program. If not, see <https://www.gnu.org/licenses/>.

using Carpathia;
using Carpathia.Properties;
using System.Media;
using static UIHelper;

namespace Carpathia
{
    public partial class CrashReportingForm : Form
    {
        string crashType;
        string crashMessage;
        string stackTrace;
        DateTime CrashTime;
        bool darkTheme = false;
        public CrashReportingForm(string CrashType, string CrashMessage, string StackTrace)
        {
            InitializeComponent();
            richTextBoxCrashReport.Font = new Font("Courier New", richTextBoxCrashReport.Font.Size);
            SetTheme();
            SetFonts();
            GenerateCrashReport(CrashType, CrashMessage, StackTrace);
        }

        private void SetFonts()
        {
            UIFonts uiFonts = UIFonts.Instance;
            foreach (Control control in Controls)
            {
                if (control == richTextBoxCrashReport)
                {
                    break; // Skip setting font for richTextBoxCrashReport to preserve its monospaced font
                }
                control.Font = uiFonts.SetUIFont(control.Font.Size, control.Font.Style);
                foreach (Control childControl in control.Controls)
                {
                    if(childControl == richTextBoxCrashReport)
                    {
                        break; // Skip setting font for richTextBoxCrashReport to preserve its monospaced font
                    }
                    childControl.Font = uiFonts.SetUIFont(childControl.Font.Size, childControl.Font.Style);
                }
            }
        }

        private void ThemeManager_ThemeChanged(object? sender, EventArgs e)
        {
            if (this.IsHandleCreated && !this.IsDisposed)
            {
                if (Settings1.Default.PreferredTheme == 0 && (darkTheme != CheckSystemTheme.IsDarkTheme()))
                {
                    SetTheme();
                }
            }
        }

        /// <summary>
        /// Applies the current application theme to the control based on user or system settings.
        /// </summary>
        /// <remarks>This method updates the control's appearance according to the selected theme in
        /// application settings. If the theme is set to follow the system, the method applies a dark or light theme
        /// based on the system's current theme preference. The method also enables double buffering to improve
        /// rendering performance and forces a UI update to ensure changes take effect immediately.</remarks>
        private void SetTheme()
        {
            this.SuspendLayout(); // Suspend layout to batch updates
            this.DoubleBuffered = true; // Enable double buffering for smoother rendering

            switch (Settings1.Default.PreferredTheme)
            {
                case 0:
                    if (CheckSystemTheme.IsDarkTheme())
                    {
                        DarkTheme();
                    }
                    else
                    {
                        LightTheme();
                    }
                    break;

                case 1:
                    LightTheme();
                    break;

                case 2:
                    DarkTheme();
                    break;
            }
            UIHelper.SetFormBackgroundFluent(this, darkTheme);
        }
        private void DarkTheme()
        {
            darkTheme = true;
            this.BackColor = Color.FromArgb(32, 32, 32);
            this.ForeColor = Color.White;
            richTextBoxCrashReport.BackColor = Color.Black;
            richTextBoxCrashReport.ForeColor = Color.White;
            buttonCopyCrashReport.BackColor = Color.FromArgb(32, 32, 32);
            buttonCopyCrashReport.ForeColor = Color.White;
            UIHelper.ApplyCustomTitleBar(this, darkTheme);
        }


        private void LightTheme()
        {
            darkTheme = false;
            this.BackColor = SystemColors.Control;
            this.ForeColor = SystemColors.ControlText;
            richTextBoxCrashReport.BackColor = SystemColors.Window;
            richTextBoxCrashReport.ForeColor = SystemColors.WindowText;
            buttonCopyCrashReport.BackColor = Color.Transparent;
            buttonCopyCrashReport.ForeColor = SystemColors.ControlText;
            UIHelper.ApplyCustomTitleBar(this, darkTheme);
        }

        /// <summary>
        /// Generates a detailed crash report and updates the crash report display with the provided crash information.
        /// </summary>
        /// <remarks>This method also plays a system notification sound to alert the user when a crash
        /// occurs. The generated report includes application version, system information, and the supplied crash
        /// details. The crash report is displayed in the user interface for review or further action.</remarks>
        /// <param name="crashType">The type or category of the crash. Used to identify the nature of the error that occurred.</param>
        /// <param name="crashMessage">A descriptive message explaining the cause or context of the crash.</param>
        /// <param name="stackTrace">The stack trace associated with the crash, providing call sequence details for debugging purposes.</param>
        private void GenerateCrashReport(string crashType, string crashMessage, string stackTrace)
        {
            SystemSounds.Hand.Play(); // Play a sound to notify the user of the crash
            string completeReport = string.Empty;
            CrashTime = DateTime.Now;
            this.crashType = crashType;
            this.crashMessage = crashMessage;
            this.stackTrace = stackTrace;
            completeReport = "  _      _ _               _____                          \r\n" +
                " | |    (_) |             / ____|                         \r\n" +
                " | |     _| |__  _ __ ___| |     __ _ _ ____   ____ _ ___ \r\n" +
                " | |    | | '_ \\| '__/ _ \\ |    / _` | '_ \\ \\ / / _` / __|\r\n" +
                " | |____| | |_) | | |  __/ |___| (_| | | | \\ V / (_| \\__ \\\r\n" +
                " |______|_|_.__/|_|  \\___|\\_____\\__,_|_| |_|\\_/ \\__,_|___/\r\n" +
                "                                                          \r\n" +
                "                                                          ";
            completeReport += "\nNew Dimension of Digital Art\r\n";
            completeReport += "\nhttps://github.com/GeniusPilot2016/LibreCanvas \r\n\n";
            completeReport += $"LibreCanvas Version {GetInformations.GetVersionAndStatus().version} {GetInformations.GetVersionAndStatus().status}\r\n";
            completeReport += GetInformations.GlobalSystemInfo;
            completeReport += "Crash Report Generated on: " + CrashTime.ToString() + "\r\n";
            completeReport += "--- LibreCanvas Crash Report ---\r\n";
            completeReport += $"Crash Type: {crashType}\r\n";
            completeReport += $"Crash Message: {crashMessage}\r\n";
            completeReport += $"Stack Trace: {stackTrace}\r\n";
            richTextBoxCrashReport.Text = completeReport;
        }

        /// <summary>
        /// Displays a crash report dialog with the specified crash type, message, and stack trace information.
        /// </summary>
        /// <param name="CrashType">The category or type of the crash to display in the report. This value is shown to help identify the nature
        /// of the error.</param>
        /// <param name="CrashMessage">The error message describing the cause or details of the crash. This message is presented to the user in the
        /// crash report dialog.</param>
        /// <param name="StackTrace">The stack trace associated with the crash, providing context for debugging. This information is included in
        /// the crash report dialog.</param>
        public static void GenerateAndShowCrashReport(string CrashType, string CrashMessage, string StackTrace)
        {
            CrashReportingForm crashForm = new CrashReportingForm(CrashType, CrashMessage, StackTrace);
            crashForm.ShowDialog();
        }

        private void buttonCopyCrashReport_Click(object sender, EventArgs e)
        {
            try
            {
                Clipboard.SetText(richTextBoxCrashReport.Text);
                Toast.ShowToast(this, "Crash report copied to clipboard.", 2000, Toast.ToastIcon.Success);
            }
            catch (Exception ex)
            {
                Logger.Log($"Failed to copy crash report to clipboard: {ex.Message}", Logger.LogTypes.Error);
                Toast.ShowToast(this, "Failed to copy crash report to clipboard.", 2000, Toast.ToastIcon.Error);
            }
        }

        private void CrashReportingForm_SystemColorsChanged(object sender, EventArgs e)
        {
            SetTheme();
        }

        private void richTextBoxCrashReport_LinkClicked(object sender, LinkClickedEventArgs e)
        {
            LinkHelper.OpenLink(e.LinkText, this);
        }
    }
}
