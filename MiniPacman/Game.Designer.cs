using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniPacman
{
    public partial class Game : Form
    {
        PictureBox player = new PictureBox();

        int playerSpeed = 5;

        bool goLeft;
        bool goRight;
        bool goUp;
        bool goDown;

        public Game()
        {
            InitializeComponent();

            DoubleBuffered = true;

            CreatePlayer();

            gameTimer.Tick += GameLoop;
            gameTimer.Start();

            KeyDown += KeyIsDown;
            KeyUp += KeyIsUp;
        }

        private void CreatePlayer()
        {
            player.Size = new Size(30, 30);
            player.BackColor = Color.Yellow;
            player.Left = 100;
            player.Top = 100;

            Controls.Add(player);
        }

        private void GameLoop(object sender, EventArgs e)
        {
            if (goLeft)
                player.Left -= playerSpeed;

            if (goRight)
                player.Left += playerSpeed;

            if (goUp)
                player.Top -= playerSpeed;

            if (goDown)
                player.Top += playerSpeed;
        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
                goLeft = true;

            if (e.KeyCode == Keys.Right)
                goRight = true;

            if (e.KeyCode == Keys.Up)
                goUp = true;

            if (e.KeyCode == Keys.Down)
                goDown = true;
        }

        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
                goLeft = false;

            if (e.KeyCode == Keys.Right)
                goRight = false;

            if (e.KeyCode == Keys.Up)
                goUp = false;

            if (e.KeyCode == Keys.Down)
                goDown = false;
        }
    }
}
