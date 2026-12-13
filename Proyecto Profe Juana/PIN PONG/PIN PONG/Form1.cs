using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;

namespace PIN_PONG
{
    public partial class Form1 : Form
    {
        // Velocidad de la pelota
        int ballSpeedX = 10;
        int ballSpeedY = 10;

        // Puntuaciones
        int player1Score = 0;
        int player2Score = 0;

        // Contador para niveles/dificultad
        int gameTimeCounter = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ResetBall();
        }

        // Centrar la pelota
        private void ResetBall()
        {
            picPelota.Left = txtLimiteAncho.Left + (txtLimiteAncho.Width - picPelota.Width) / 2;
            picPelota.Top = txtLimiteAlto.Top + (txtLimiteAlto.Height - picPelota.Height) / 2;
            timer1.Interval = 100;
            gameTimeCounter = 0;
        }

        // Mover la pelota
        private void MoveBall()
        {
            picPelota.Left += ballSpeedX;
            picPelota.Top += ballSpeedY;

            CheckWallCollision();
            CheckPaddleCollision();
        }

        // Colisiones con los límites y puntuación
        private void CheckWallCollision()
        {
            // Rebote superior e inferior
            if (picPelota.Top <= txtLimiteAlto.Top || picPelota.Bottom >= txtLimiteAlto.Bottom)
                ballSpeedY = -ballSpeedY;

            // Puntos y reinicio si toca izquierda
            if (picPelota.Left <= txtLimiteAncho.Left)
            {
                player2Score++;
                lblPuntuacionJugador2.Text = $"Jugador 2 puntos: {player2Score}";
                timer1.Enabled = false;
                ResetBall();
            }

            // Puntos y reinicio si toca derecha
            if (picPelota.Right >= txtLimiteAncho.Right)
            {
                player1Score++;
                lblPuntuacionJugador1.Text = $"Jugador 1 puntos: {player1Score}";
                timer1.Enabled = false;
                ResetBall();
            }
        }

        // Colisiones con las raquetas
        private void CheckPaddleCollision()
        {
            // Rebote raqueta jugador 1
            if (picPelota.Bounds.IntersectsWith(txtRaquetaJugador1.Bounds))
                ballSpeedX = Math.Abs(ballSpeedX); // hacia la derecha

            // Rebote raqueta jugador 2
            if (picPelota.Bounds.IntersectsWith(txtRaquetaJugador2.Bounds))
                ballSpeedX = -Math.Abs(ballSpeedX); // hacia la izquierda
        }

        // Actualizar posición de raquetas según TrackBars
        private void UpdatePaddles()
        {
            txtRaquetaJugador1.Top = vsBarraJugador1.Value;
            txtRaquetaJugador2.Top = vsBarraJugador2.Value;
        }

        // Evento de iniciar juego
        private void btnInicia_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
        }

        // Eventos TrackBar
        private void vsBarraJugador1_Scroll(object sender, EventArgs e)
        {
            txtRaquetaJugador1.Top = vsBarraJugador1.Value;
        }

        private void vsBarraJugador2_Scroll(object sender, EventArgs e)
        {
            txtRaquetaJugador2.Top = vsBarraJugador2.Value;
        }

        // Timer: mover pelota y actualizar dificultad
        private void timer1_Tick(object sender, EventArgs e)
        {
            MoveBall();
            UpdateLevel();
            IncreaseDifficulty();
        }

        // Mostrar nivel de dificultad
        private void UpdateLevel()
        {
            if (gameTimeCounter < 50)
                lblNivel.Text = "Nivel inicial";
            else if (gameTimeCounter < 150)
                lblNivel.Text = "Nivel fácil";
            else if (gameTimeCounter < 300)
                lblNivel.Text = "Nivel normal";
            else if (gameTimeCounter < 500)
                lblNivel.Text = "Nivel difícil";
            else
                lblNivel.Text = "Nivel muy difícil";
        }

        // Aumentar dificultad reduciendo intervalos del Timer
        private void IncreaseDifficulty()
        {
            gameTimeCounter++;

            if (gameTimeCounter < 50)
                timer1.Interval = 100;
            else if (gameTimeCounter < 150)
                timer1.Interval = 75;
            else if (gameTimeCounter < 300)
                timer1.Interval = 50;
            else if (gameTimeCounter < 500)
                timer1.Interval = 25;
            else
                timer1.Interval = 10;
        }
    


    }
}