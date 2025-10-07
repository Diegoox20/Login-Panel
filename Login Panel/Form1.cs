using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KeyAuth;
namespace Login_Panel
{
   
    public partial class Form1 : Form
    {
        public static api KeyAuthApp = new api(
    name: "Sensi HeadshotX", // App name
    secret: "8f8318204cc6a305a6f1f40f30dd76579f31e75d044a1f57fa79fcbe10d44b0e",
    ownerid: "kh5atAQ9Dq", // Account ID
    version: "1.0" // Application version. Used for automatic downloads see video here https://www.youtube.com/watch?v=kW195PLCBKs
                   //path: @"Your_Path_Here" // (OPTIONAL) see tutorial here https://www.youtube.com/watch?v=I9rxt821gMk&t=1s
);
        private const int ParticleCount = 200;
        private const int DrawCount = 130; // Number of particles to draw
        private readonly Random _random = new Random();
        private readonly PointF[] _particlePositions = new PointF[ParticleCount];
        private readonly PointF[] _particleTargetPositions = new PointF[ParticleCount];
        private readonly float[] _particleSpeeds = new float[ParticleCount];
        private readonly float[] _particleSizes = new float[ParticleCount];
        private readonly float[] _particleRadii = new float[ParticleCount];
        private readonly float[] _particleRotations = new float[ParticleCount];
        private readonly PointF[] _vertices = new PointF[3]; // Reuse vertices array
        public Form1()
        {
            InitializeComponent();
            KeyAuthApp.init();
            Timer timer = new Timer
            {
                Interval = 3 // Roughly 60 FPS
            };
            timer.Tick += (sender, args) =>
            {
                UpdateParticles();
                Invalidate(); // Causes the form to be redrawn
            };
            timer.Start();
        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {
            // Tu código para manejar el click va aquí, o lo dejas vacío por ahora
        }

        private void LoginSucces()
        {
            this.Hide();
            Main frm = new Main();
            frm.Show();
        }

private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateParticles();
        Invalidate();
       UpdateParticles();
        }

        private void UpdateParticles()
        {
            Size screenSize = Screen.PrimaryScreen.Bounds.Size;
            for (int i = 0; i < ParticleCount; i++)
            {
                if (_particlePositions[i].X == 0 || _particlePositions[i].Y == 0)
                {
                    _particlePositions[i] = new PointF(_random.Next(screenSize.Width + 1), 15f);
                    _particleSpeeds[i] = 1 + _random.Next(25);
                    _particleRadii[i] = _random.Next(4);
                    _particleSizes[i] = _random.Next(8);
                    _particleTargetPositions[i] = new PointF(_random.Next(screenSize.Width), screenSize.Height * 2);
                }

                float deltaTime = 1.0f / 60; // Assuming 60 FPS
                _particlePositions[i] = Lerp(_particlePositions[i], _particleTargetPositions[i], deltaTime * (_particleSpeeds[i] / 60));
                _particleRotations[i] += deltaTime;

                if (_particlePositions[i].Y > screenSize.Height)
                {
                    _particlePositions[i] = new PointF(0, 0);
                    _particleRotations[i] = 0;
                }
            }
        }

        private PointF Lerp(PointF start, PointF end, float t)
        {
            return new PointF(start.X + (end.X - start.X) * t, start.Y + (end.Y - start.Y) * t);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

            for (int i = 0; i < DrawCount; i++)
            {
                DrawTriangleWithGlow(e.Graphics, _particlePositions[i], _particleSizes[i], _particleRotations[i]);
            }
        }

        private void DrawTriangleWithGlow(Graphics graphics, PointF position, float size, float rotation)
        {
            float angle = (float)(Math.PI * 2 / 3); // 120 degrees for equilateral triangle
            PointF[] vertices = new PointF[3];

            for (int i = 0; i < 3; i++)
            {
                vertices[i] = new PointF(
                    position.X + size * (float)Math.Cos(rotation + i * angle),
                    position.Y + size * (float)Math.Sin(rotation + i * angle)
                );
            }

            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // DarkViolet color
            Color darkViolet = Color.Aqua;

            // Draw glow effect with DarkViolet color
            int maxGlowLayers = 10;
            for (int j = 0; j < maxGlowLayers; j++)
            {
                int alpha = 25 - 2 * j; // Gradually decrease alpha
                using (Brush glowBrush = new SolidBrush(Color.FromArgb(alpha, Color.Aqua)))
                {
                    float glowSize = size + j * 2;
                    graphics.FillEllipse(glowBrush, position.X - glowSize / 2, position.Y - glowSize / 2, glowSize, glowSize);
                }
            }

            // Draw triangle with solid DarkViolet color
            using (Brush brush = new SolidBrush(Color.Aqua))
            {
                graphics.FillPolygon(brush, vertices);
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            KeyAuthApp.login(User.Text, Pass.Text);

            if (KeyAuthApp.response.success)
            {
                LoginSucces();
                Status.Text = KeyAuthApp.response.message;
                Console.Beep(400, 300);
            }
            else
            {
                Not1.Visible = true;
                Status.Text = KeyAuthApp.response.message;
                Console.Beep(400, 300);
            }
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {
            KeyAuthApp.register(User.Text, Pass.Text, Key.Text);
            if (KeyAuthApp.response.success)
            {
                RegisterSucces();
                Status.Text = "Register Succes";
                Console.Beep(400, 300);
            }
            else
            {
                Not1.Visible = true;
                Status.Text = KeyAuthApp.response.message;
                Console.Beep(400, 300);
            }
        }

        private void RegisterSucces()
        {
            User.Text = User.Text;
            Pass.Text = Pass.Text;
        }
    }   
}



