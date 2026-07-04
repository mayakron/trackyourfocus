namespace TrackYourFocus
{
    partial class MainWindow
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.ActionButton = new System.Windows.Forms.Button();
            this.Timer = new System.Windows.Forms.Timer(this.components);
            this.ActiveTask = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // ActionButton
            // 
            this.ActionButton.Enabled = false;
            this.ActionButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ActionButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ActionButton.Location = new System.Drawing.Point(646, 16);
            this.ActionButton.Margin = new System.Windows.Forms.Padding(0);
            this.ActionButton.Name = "ActionButton";
            this.ActionButton.Size = new System.Drawing.Size(100, 27);
            this.ActionButton.TabIndex = 1;
            this.ActionButton.Text = "Action Button";
            this.ActionButton.UseVisualStyleBackColor = true;
            this.ActionButton.Click += new System.EventHandler(this.ActionButton_Click);
            // 
            // Timer
            // 
            this.Timer.Interval = 1000;
            this.Timer.Tick += new System.EventHandler(this.Timer_Tick);
            // 
            // ActiveTask
            // 
            this.ActiveTask.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ActiveTask.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ActiveTask.Location = new System.Drawing.Point(16, 18);
            this.ActiveTask.Margin = new System.Windows.Forms.Padding(0);
            this.ActiveTask.Name = "ActiveTask";
            this.ActiveTask.Size = new System.Drawing.Size(615, 23);
            this.ActiveTask.TabIndex = 0;
            this.ActiveTask.TextChanged += new System.EventHandler(this.ActiveTask_TextChanged);
            // 
            // MainWindow
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(764, 61);
            this.Controls.Add(this.ActiveTask);
            this.Controls.Add(this.ActionButton);
            this.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "MainWindow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Track Your Focus";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.MainWindow_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button ActionButton;
        private System.Windows.Forms.Timer Timer;
        private System.Windows.Forms.TextBox ActiveTask;
    }
}