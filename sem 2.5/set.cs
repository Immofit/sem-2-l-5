using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem_2._5
{
        public partial class SettingsForm : Form
        {
            public List<double> Masses { get; private set; }
            public List<double> Vxs { get; private set; }
            public List<double> Vys { get; private set; }
            public List<double> Xs { get; private set; }
            public List<double> Ys { get; private set; }

            public List<TextBox> txtMasses = new List<TextBox>();
            public List<TextBox> txtXs = new List<TextBox>();
            public List<TextBox> txtYs = new List<TextBox>();
            public List<TextBox> txtVxs = new List<TextBox>();
            public List<TextBox> txtVys = new List<TextBox>();

            public SettingsForm(List<Planet> currentPlanets)
            {
                InitializeComponent();
                GenerateInputs(currentPlanets);
            }

            public void GenerateInputs(List<Planet> planets)
            {
                FlowLayoutPanel panel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true };
                this.Controls.Add(panel);

                for (int i = 0; i < planets.Count; i++)
                {
                    GroupBox gb = new GroupBox { Text = $"Планета {i + 1}", Width = 300, Height = 180 };
                    int y = 20;

                    TextBox tM = new TextBox { Text = planets[i].Mass.ToString("F2"), Location = new System.Drawing.Point(140, y), Width = 60 };
                    TextBox tX = new TextBox { Text = planets[i].X.ToString("F2"), Location = new System.Drawing.Point(140, y + 30), Width = 60 };
                    TextBox tY = new TextBox { Text = planets[i].Y.ToString("F2"), Location = new System.Drawing.Point(140, y + 60), Width = 60 };
                    TextBox tVx = new TextBox { Text = planets[i].Vx.ToString("F2"), Location = new System.Drawing.Point(140, y + 90), Width = 60 };
                    TextBox tVy = new TextBox { Text = planets[i].Vy.ToString("F2"), Location = new System.Drawing.Point(140, y + 120), Width = 60 };

                    gb.Controls.AddRange(new Control[] {
                    new Label { Text = "Масса:", Location = new System.Drawing.Point(10, y), Width = 120 }, tM,
                    new Label { Text = "Координата по X:", Location = new System.Drawing.Point(10, y + 30), Width = 120 }, tX,
                    new Label { Text = "Координата по Y:", Location = new System.Drawing.Point(10, y + 60), Width = 120 }, tY,
                    new Label { Text = "Скорость по Vx:", Location = new System.Drawing.Point(10, y + 90), Width = 120 }, tVx,
                    new Label { Text = "Скорость по Vy:", Location = new System.Drawing.Point(10, y + 120), Width = 120 }, tVy
                });

                    txtMasses.Add(tM); txtXs.Add(tX); txtYs.Add(tY); txtVxs.Add(tVx); txtVys.Add(tVy);
                    panel.Controls.Add(gb);
                }

                FlowLayoutPanel btnPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50 };
                Button btnOk = new Button { Text = "OK", DialogResult = DialogResult.OK, Width = 100, Margin = new Padding(10) };
                Button btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 100, Margin = new Padding(10) };

                btnOk.Click += (s, e) => { ParseData(); this.Close(); };
                btnCancel.Click += (s, e) => { this.Close(); };

                btnPanel.Controls.Add(btnOk);
                btnPanel.Controls.Add(btnCancel);
                this.Controls.Add(btnPanel);
                this.ClientSize = new System.Drawing.Size(350, 500);
                this.Text = "Настройки Вселенной";
            }

            public void ParseData()
            {
                Masses = txtMasses.Select(t => double.TryParse(t.Text, out double val) ? val : 1.0).ToList();
                Xs = txtXs.Select(t => double.TryParse(t.Text, out double val) ? val : 0.0).ToList();
                Ys = txtYs.Select(t => double.TryParse(t.Text, out double val) ? val : 0.0).ToList();
                Vxs = txtVxs.Select(t => double.TryParse(t.Text, out double val) ? val : 0.0).ToList();
                Vys = txtVys.Select(t => double.TryParse(t.Text, out double val) ? val : 0.0).ToList();
            }

            public void InitializeComponent()
            {
                this.SuspendLayout();
                this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
                this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
                this.ClientSize = new System.Drawing.Size(350, 500);
                this.Name = "SettingsForm";
                this.Text = "SettingsForm";
                this.ResumeLayout(false);
            }
        }
    }

