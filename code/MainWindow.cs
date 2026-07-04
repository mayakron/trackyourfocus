using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace TrackYourFocus
{
    public partial class MainWindow : Form
    {
        private const uint FLASHW_ALL = FLASHW_CAPTION | FLASHW_TRAY;

        private const uint FLASHW_CAPTION = 0x00000001;

        private const uint FLASHW_TIMERNOFG = 0x0000000C;

        private const uint FLASHW_TRAY = 0x00000002;

        private const int IDI_APPLICATION = 32512;

        private int FocusSeconds = 0;

        public MainWindow()
        {
            InitializeComponent();

            this.Icon = GetExeIcon();
        }

        [DllImport("user32.dll")]
        private static extern bool FlashWindowEx(ref FLASHWINFO pwfi);

        private static Icon GetExeIcon()
        {
            return Icon.FromHandle(LoadIcon(GetModuleHandle(null), new IntPtr(IDI_APPLICATION)));
        }

        [DllImport("Kernel32", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string moduleName);

        [DllImport("User32", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr LoadIcon(IntPtr handle, IntPtr iconName);

        [DllImportAttribute("User32.dll")]
        private static extern bool ReleaseCapture();

        [DllImportAttribute("User32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private void ActionButton_Click(object sender, EventArgs e)
        {
            if (this.Timer.Enabled)
            {
                this.Timer.Stop();

                this.BackColor = Configuration.BreakBackgroundColor;

                this.ActiveTask.Enabled = true;

                this.ActionButton.Text = "Start Focus";

                this.Text = "Enjoy Your Break";

                if (!string.IsNullOrEmpty(Configuration.LogFilePath))
                {
                    File.AppendAllText(Configuration.LogFilePath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} END {this.ActiveTask.Text}{Environment.NewLine}");
                }
            }
            else
            {
                this.FocusSeconds = 0;

                this.BackColor = Configuration.FocusBackgroundColor;

                this.ActiveTask.SelectionStart = 0;

                this.ActiveTask.SelectionLength = 0;

                this.ActiveTask.Enabled = false;

                this.ActionButton.Text = "End Focus";

                this.Text = "Stay Focused";

                if (!string.IsNullOrEmpty(Configuration.LogFilePath))
                {
                    File.AppendAllText(Configuration.LogFilePath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} STA {this.ActiveTask.Text}{Environment.NewLine}");
                }

                this.Timer.Start();
            }
        }

        private void ActiveTask_TextChanged(object sender, EventArgs e)
        {
            this.ActionButton.Enabled = !string.IsNullOrWhiteSpace(this.ActiveTask.Text);
        }

        private void MainWindow_Load(object sender, EventArgs e)
        {
            this.BackColor = Configuration.BreakBackgroundColor;

            this.ActionButton.Text = "Start Focus";
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            this.FocusSeconds++;

            if (this.FocusSeconds >= Configuration.SuggestBreakAfterSeconds)
            {
                if (this.FocusSeconds == Configuration.SuggestBreakAfterSeconds)
                {
                    this.Text = "Time For A Break";

                    if (this.WindowState == FormWindowState.Minimized)
                    {
                        if (Configuration.RestoreWindowIfMinimizedOnBreak)
                        {
                            this.WindowState = FormWindowState.Normal;
                        }
                        else if (Configuration.FlashWindowIfMinimizedOnBreak)
                        {
                            FLASHWINFO flashWindow = new FLASHWINFO
                            {
                                cbSize = (uint)Marshal.SizeOf(typeof(FLASHWINFO)),
                                hwnd = this.Handle,
                                dwFlags = FLASHW_ALL | FLASHW_TIMERNOFG,
                                uCount = uint.MaxValue,
                                dwTimeout = 0
                            };

                            FlashWindowEx(ref flashWindow);
                        }
                    }
                }

                this.BackColor = (((this.FocusSeconds - Configuration.SuggestBreakAfterSeconds) % 2) == 0) ? Configuration.AlarmBackgroundColor : Configuration.FocusBackgroundColor;
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct FLASHWINFO
        {
            public uint cbSize;

            public IntPtr hwnd;

            public uint dwFlags;

            public uint uCount;

            public uint dwTimeout;
        }
    }
}