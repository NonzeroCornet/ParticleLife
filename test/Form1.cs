using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Media;

namespace test
{
    public partial class ParticleLife : Form
    {
        private Timer repaintTimer = new Timer();
        private BufferedGraphics bufferedGraphics;

        private int worldSize = 800;

        public ParticleLife()
        {
            InitializeComponent();
            createParticles();

            repaintTimer.Interval = 1;
            repaintTimer.Tick += RepaintTimer_Tick;
            repaintTimer.Start();

            bufferedGraphics = BufferedGraphicsManager.Current.Allocate(this.CreateGraphics(), this.ClientRectangle);
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);

            this.MouseDown += ParticleLife_MouseDown;
            this.Paint += new PaintEventHandler(ParticleLife_Paint);

            SoundPlayer music = new SoundPlayer(Properties.Resources.music);
            music.PlayLooping();
        }

        /* Drag */
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        private void ParticleLife_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
        /* =========================== */

        private class Particle
        {
            public float x;
            public float y;
            public float vx = 0;
            public float vy = 0;
            public Color c;
            public string type;
            public Particle(float x1, float y1, Color c1, string typein)
            {
                x = x1;
                y = y1;
                c = c1;
                type = typein;
            }
        }

        private Particle[] particles = new Particle[800];
        Random rnd = new Random();
        private float gravityIntensity = 1.0f;

        private Dictionary<string, Dictionary<string, float>> RULES = new Dictionary<string, Dictionary<string, float>>
        {
            {"lime", new Dictionary<string, float>
                {
                    {"lime", 1},
                    {"red", -1},
                    {"white", -1},
                    {"cyan", 1}
                }
            },
            {"red", new Dictionary<string, float>
                {
                    {"lime", -1},
                    {"red", 1},
                    {"white", 1},
                    {"cyan", -1}
                }
            },
            {"white", new Dictionary<string, float>
                {
                    {"lime", -1},
                    {"red", 1},
                    {"white", 1},
                    {"cyan", -1}
                }
            },
            {"cyan", new Dictionary<string, float>
                {
                    {"lime", 1},
                    {"red", -1},
                    {"white", -1},
                    {"cyan", 1}
                }
            }
        };

        private void createParticles()
        {
            for (int i = 0; i < 200; i++)
            {
                particles[i] = new Particle(10, 10, Color.White, "white");
                particles[i+200] = new Particle(10, 10, Color.Red, "red");
                particles[i+400] = new Particle(10, 10, Color.Lime, "lime");
                particles[i+600] = new Particle(10, 10, Color.Cyan, "cyan");
            }
        }

        private void ParticleLife_Paint(object sender, PaintEventArgs e)
        {
            bufferedGraphics.Graphics.Clear(Color.FromArgb(20, 20, 20));

            for (int i = 0; i < particles.Length; i++)
            {
                float fx = 0;
                float fy = 0;

                for (int j = 0; j < particles.Length; j++)
                {
                    if (j != i)
                    {
                        float gr = RULES[particles[i].type][particles[j].type]*gravityIntensity;
                        float dx = particles[i].x - particles[j].x;
                        float dy = particles[i].y - particles[j].y;
                        if(dx != 0 || dy != 0)
                        {
                            float d = dx * dx + dy * dy;
                            if (d < 6400)
                            {
                                float F = gr / (float)Math.Sqrt(d);
                                fx += F * dx;
                                fy += F * dy;
                            }
                        }
                    }
                }

                particles[i].vx = (particles[i].vx + fx) / 2;
                particles[i].vy = (particles[i].vy + fy) / 2;
                particles[i].x += particles[i].vx + rnd.Next(-1, 2);
                particles[i].y += particles[i].vy + rnd.Next(-1, 2);
                if (particles[i].x <= 0)
                {
                    particles[i].vx *= -1;
                    particles[i].x = 0;
                }
                if (particles[i].x >= worldSize - 1)
                {
                    particles[i].vx *= -1;
                    particles[i].x = worldSize - 1;
                }
                if (particles[i].y <= 0)
                {
                    particles[i].vy *= -1;
                    particles[i].y = 0;
                }
                if (particles[i].y >= worldSize - 1)
                {
                    particles[i].vy *= -1;
                    particles[i].y = worldSize - 1;
                }

                using (SolidBrush brush = new SolidBrush(particles[i].c))
                {
                    bufferedGraphics.Graphics.FillRectangle(brush, particles[i].x, particles[i].y, 1, 1);
                }
            }

            using (SolidBrush brush = new SolidBrush(Color.FromArgb(50, 50, 50)))
            {
                bufferedGraphics.Graphics.FillRectangle(brush, worldSize, 0, worldSize, worldSize);
            }

            bufferedGraphics.Render(e.Graphics);
        }

        private void RepaintTimer_Tick(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void trackBar_Scroll(object sender, EventArgs e)
        {
            int sliderID = Convert.ToInt16(((TrackBar)sender).Name.Remove(0, 8));
            float sliderValue = (float)((TrackBar)sender).Value/100;
            sliderChanged(sliderID, sliderValue);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            foreach (Control control in Controls)
            {
                if(control is TrackBar && control.Name != "trackBar17")
                {
                    ((TrackBar)control).Value = rnd.Next(-100, 100);
                    sliderChanged(Convert.ToInt16(((TrackBar)control).Name.Remove(0, 8)), (float)((TrackBar)control).Value/100);
                }
            }
        }

        private void sliderChanged(int id, float value)
        {
            switch (id)
            {
                case 1:
                    RULES["lime"]["lime"] = value;
                    break;
                case 2:
                    RULES["lime"]["red"] = value;
                    break;
                case 3:
                    RULES["lime"]["white"] = value;
                    break;
                case 4:
                    RULES["lime"]["cyan"] = value;
                    break;
                case 5:
                    RULES["red"]["lime"] = value;
                    break;
                case 6:
                    RULES["red"]["red"] = value;
                    break;
                case 7:
                    RULES["red"]["white"] = value;
                    break;
                case 8:
                    RULES["red"]["cyan"] = value;
                    break;
                case 9:
                    RULES["white"]["lime"] = value;
                    break;
                case 10:
                    RULES["white"]["red"] = value;
                    break;
                case 11:
                    RULES["white"]["white"] = value;
                    break;
                case 12:
                    RULES["white"]["cyan"] = value;
                    break;
                case 13:
                    RULES["cyan"]["lime"] = value;
                    break;
                case 14:
                    RULES["cyan"]["red"] = value;
                    break;
                case 15:
                    RULES["cyan"]["white"] = value;
                    break;
                case 16:
                    RULES["cyan"]["cyan"] = value;
                    break;
                case 17:
                    gravityIntensity = value;
                    break;
            }
        }
    }
}
