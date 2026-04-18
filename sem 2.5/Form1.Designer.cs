namespace sem_2._5
{
    partial class Form1
    {

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelUniverse = new Panel();
            cmbBodyCount = new ComboBox();
            lblCount = new Label();
            btnStart = new Button();
            btnStop = new Button();
            chkTrajectory = new CheckBox();
            btnSettings = new Button();
            lblStatus = new Label();
            timerSimulation = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // panelUniverse
            // 
            panelUniverse.BackColor = Color.Black;
            panelUniverse.BorderStyle = BorderStyle.FixedSingle;
            panelUniverse.Location = new Point(14, 58);
            panelUniverse.Margin = new Padding(4, 3, 4, 3);
            panelUniverse.Name = "panelUniverse";
            panelUniverse.Size = new Size(700, 461);
            panelUniverse.TabIndex = 0;
            // 
            // cmbBodyCount
            // 
            cmbBodyCount.FormattingEnabled = true;
            cmbBodyCount.Location = new Point(735, 69);
            cmbBodyCount.Margin = new Padding(4, 3, 4, 3);
            cmbBodyCount.Name = "cmbBodyCount";
            cmbBodyCount.Size = new Size(140, 23);
            cmbBodyCount.TabIndex = 1;
            cmbBodyCount.SelectedIndexChanged += cmbBodyCount_SelectedIndexChanged;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(735, 46);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(116, 15);
            lblCount.TabIndex = 7;
            lblCount.Text = "Количество планет:";
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.LightGreen;
            btnStart.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            btnStart.Location = new Point(734, 111);
            btnStart.Margin = new Padding(4, 3, 4, 3);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(141, 46);
            btnStart.TabIndex = 2;
            btnStart.Text = "СТАРТ";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.LightCoral;
            btnStop.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            btnStop.Location = new Point(735, 173);
            btnStop.Margin = new Padding(4, 3, 4, 3);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(141, 46);
            btnStop.TabIndex = 3;
            btnStop.Text = "СТОП";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // chkTrajectory
            // 
            chkTrajectory.AutoSize = true;
            chkTrajectory.Location = new Point(735, 242);
            chkTrajectory.Margin = new Padding(4, 3, 4, 3);
            chkTrajectory.Name = "chkTrajectory";
            chkTrajectory.Size = new Size(145, 19);
            chkTrajectory.TabIndex = 4;
            chkTrajectory.Text = "Показать траекторию";
            chkTrajectory.UseVisualStyleBackColor = true;
            chkTrajectory.CheckedChanged += chkTrajectory_CheckedChanged;
            // 
            // btnSettings
            // 
            btnSettings.Location = new Point(735, 288);
            btnSettings.Margin = new Padding(4, 3, 4, 3);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(141, 35);
            btnSettings.TabIndex = 5;
            btnSettings.Text = "Настройка параметров";
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += btnSettings_Click;
            // 
            // lblStatus
            // 
            lblStatus.BorderStyle = BorderStyle.FixedSingle;
            lblStatus.Location = new Point(14, 531);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(862, 29);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Ожидание...";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.Click += lblStatus_Click;
            // 
            // timerSimulation
            // 
            timerSimulation.Interval = 20;
            timerSimulation.Tick += timerSimulation_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(890, 573);
            Controls.Add(lblStatus);
            Controls.Add(btnSettings);
            Controls.Add(chkTrajectory);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(lblCount);
            Controls.Add(cmbBodyCount);
            Controls.Add(panelUniverse);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            Text = "Лабораторная №5: Параллельная Вселенная";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Panel panelUniverse;
        private System.Windows.Forms.ComboBox cmbBodyCount;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.CheckBox chkTrajectory;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Timer timerSimulation;
        private System.ComponentModel.IContainer components;
    }
}