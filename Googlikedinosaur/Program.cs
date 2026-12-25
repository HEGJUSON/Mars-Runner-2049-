using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new GameForm());
    }
}

// Игра «Марсоход»: прыгай через кристаллы
class GameForm : Form
{
    const int GroundY = 300;       // высота земли
    const float Gravity = 0.9f;    // сила тяжести
    const float JumpSpeed = -15f;  // сила прыжка

    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 16 };
    readonly Random random = new Random();
    readonly List<Rectangle> crystals = new List<Rectangle>();

    float y, velocity, speed;
    int score, record, untilNext;
    bool gameOver;

    public GameForm()
    {
        Text = "Марсоход";
        ClientSize = new Size(800, 360);
        BackColor = Color.FromArgb(40, 20, 45);
        DoubleBuffered = true;     // чтобы картинка не мигала
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        KeyDown += OnKey;
        timer.Tick += (s, e) => Step();
        Restart();
    }

    void Restart()
    {
        crystals.Clear();
        y = GroundY - 40;
        velocity = 0;
        speed = 7;
        score = 0;
        untilNext = 60;
        gameOver = false;
        timer.Start();
    }

    void OnKey(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Space && e.KeyCode != Keys.Up) return;

        if (gameOver) Restart();
        else if (y >= GroundY - 40) velocity = JumpSpeed; // прыжок только с земли
    }

    // Один кадр игры
    void Step()
    {
        velocity += Gravity;
        y += velocity;
        if (y > GroundY - 40) { y = GroundY - 40; velocity = 0; }

        // Новый кристалл
        if (--untilNext <= 0)
        {
            int height = random.Next(30, 60);
            crystals.Add(new Rectangle(ClientSize.Width, GroundY - height, 24, height));
            untilNext = random.Next(50, 100);
        }

        // Хитбокс чуть меньше героя, чтобы игра не придиралась
        var hero = new Rectangle(85, (int)y + 5, 40, 32);

        for (int i = crystals.Count - 1; i >= 0; i--)
        {
            var c = crystals[i];
            c.X -= (int)speed;
            crystals[i] = c;

            var hitbox = Rectangle.Inflate(c, -5, -3);
            if (hero.IntersectsWith(hitbox))
            {
                gameOver = true;
                record = Math.Max(record, score / 5);
                timer.Stop();
            }

            if (c.Right < 0) crystals.RemoveAt(i);
        }

        score++;
        speed = Math.Min(16f, speed + 0.004f); // постепенно ускоряемся
        Invalidate();                          // перерисовать окно
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;

        // Земля
        g.FillRectangle(Brushes.Sienna, 0, GroundY, ClientSize.Width, 60);

        // Марсоход: корпус, камера, колёса
        int top = (int)y;
        g.FillRectangle(Brushes.Silver, 80, top + 14, 50, 16);
        g.FillRectangle(Brushes.Silver, 112, top + 2, 4, 14);
        g.FillRectangle(Brushes.Orange, 108, top - 4, 16, 10);
        for (int i = 0; i < 3; i++)
            g.FillEllipse(Brushes.DimGray, 79 + i * 19, top + 27, 14, 14);

        // Кристаллы
        foreach (var c in crystals)
        {
            g.FillPolygon(Brushes.Turquoise, new[]
            {
                new Point(c.Left, c.Bottom),
                new Point(c.Left + 4, c.Top + 12),
                new Point(c.Left + 12, c.Top),
                new Point(c.Right, c.Top + 16),
                new Point(c.Right - 3, c.Bottom)
            });
        }

        using (var font = new Font("Consolas", 14))
        {
            g.DrawString($"Счёт: {score / 5}   Рекорд: {record}", font, Brushes.White, 10, 10);

            if (gameOver)
                g.DrawString("Авария! Пробел: заново", font, Brushes.White, 270, 130);
        }
    }
}