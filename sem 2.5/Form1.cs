using sem_2._5;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace sem_2._5
{
    public partial class Form1 : Form
    {
        public Calc _engine;
        public bool _isRunning = false;
        public bool _showTrajectory = false;

        public Form1()
        {
            InitializeComponent();
            _engine = new Calc();
            SetupUI();
            InitializeSimulation();
        }

        public void SetupUI()
        {
            cmbBodyCount.Items.AddRange(new object[] { 2, 3, 5, 10, 20 });
            cmbBodyCount.SelectedIndex = 1;
            panelUniverse.DoubleBuffered(true);
        }

        public void InitializeSimulation()
        {
            int count = (int)cmbBodyCount.SelectedItem;
            _engine.InitializeValues(count, panelUniverse.Width, panelUniverse.Height);
            DrawScene();
            lblStatus.Text = "Готово к запуску";
            lblStatus.ForeColor = Color.Black;
        }

        public void btnStart_Click(object sender, EventArgs e)
        {
            if (!_isRunning)
            {
                _isRunning = true;
                timerSimulation.Start();
                lblStatus.Text = "Моделирование запущено...";
                lblStatus.ForeColor = Color.Green;
            }
        }

        public void btnStop_Click(object sender, EventArgs e)
        {
            _isRunning = false;
            timerSimulation.Stop();
            lblStatus.Text = "Остановлено";
            lblStatus.ForeColor = Color.Red;
        }

        public void btnSettings_Click(object sender, EventArgs e)
        {
            _isRunning = false;
            timerSimulation.Stop();

            using (var settingsForm = new SettingsForm(_engine.GetPlanets()))
            {
                if (settingsForm.ShowDialog() == DialogResult.OK)
                {
                    _engine.UpdateValuesFromSettings(
                        settingsForm.Masses,
                        settingsForm.Vxs,
                        settingsForm.Vys,
                        settingsForm.Xs,
                        settingsForm.Ys
                    );
                    DrawScene();
                }
            }
            lblStatus.Text = "Настройки применены";
        }

        public void cmbBodyCount_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnStop_Click(sender, e);
            InitializeSimulation();
        }

        public void chkTrajectory_CheckedChanged(object sender, EventArgs e)
        {
            _showTrajectory = chkTrajectory.Checked;
            if (!_isRunning) DrawScene();
        }

        public void timerSimulation_Tick(object sender, EventArgs e)
        {
            if (_isRunning)
            {
                _engine.CalculateForces();
                _engine.UpdatePositions(_showTrajectory);
                DrawScene();
            }
        }

        public void DrawScene()
        {
            Bitmap bmp = new Bitmap(panelUniverse.Width, panelUniverse.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Black);
                var planets = _engine.GetPlanets();

                foreach (var p in planets)
                {
                    if (_showTrajectory && p.Trajectory.Count > 1)
                    {
                        using (Pen pen = new Pen(Color.FromArgb(50, p.Color), 1))
                            g.DrawLines(pen, p.Trajectory.ToArray());
                    }

                    float radius = (float)Math.Sqrt(p.Mass) * 3;
                    RectangleF rect = new RectangleF(
                        (float)p.X - radius,
                        (float)p.Y - radius,
                        radius * 2,
                        radius * 2
                    );

                    using (SolidBrush brush = new SolidBrush(p.Color))
                        g.FillEllipse(brush, rect);
                }
            }

            if (panelUniverse.BackgroundImage != null)
                panelUniverse.BackgroundImage.Dispose();
            panelUniverse.BackgroundImage = bmp;
        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }


    public static class ControlExtensions
    {
        public static void DoubleBuffered(this Control control, bool enable)
        {
            var prop = control.GetType().GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            prop?.SetValue(control, enable, null);
        }
    }
}