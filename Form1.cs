using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tic_Tac_Game.Properties;

namespace Tic_Tac_Game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        stGameResult GameResult;
        enPlayer CurrentPlayer;

        enum enPlayer
        {
            ePlayer1 ,ePlayer2 
        }
        enum enWinner
        {
            ePlayer1 , ePlayer2  , eDraw  , eGameInProgress
        }
        struct stGameResult
        {
            public enWinner Winner;
            public bool GameOver;
            public byte PlayCount; 
        }

        void GameEnd()
        {
            lblTurn.Text = "Game Over";

            switch (GameResult.Winner)
            {
                case enWinner.ePlayer1:
                    {

                        lblWinner.Text = "Player 1 ";
                        break;
                    }
                case enWinner.ePlayer2:
                    {
                        lblWinner.Text = "Player 2 ";
                        break;
                    }
                default:
                    lblWinner.Text = "Draw";
                    break;
            }

            MessageBox.Show("Game Over ,Game Was Finished", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);


        }
        bool CheckValues(Button btn1 ,Button btn2 , Button btn3)
        {
            if(btn1.Tag.ToString() !="?" && btn1.Tag.ToString()== btn2.Tag.ToString() && btn1.Tag.ToString() == btn3.Tag.ToString())
            {
                btn1.BackColor = Color.AntiqueWhite;
                btn2.BackColor = Color.AntiqueWhite;
                btn3.BackColor = Color.AntiqueWhite;
                if(btn1.Tag.ToString() == "X")
                {
                    GameResult.Winner = enWinner.ePlayer1;
                    GameResult.GameOver = true;
                    GameEnd();
                    Console.Write("\a");
                    return true;
                }
                else
                {
                    GameResult.Winner = enWinner.ePlayer2;
                    GameResult.GameOver = true;
                    GameEnd();
                    Console.Write("\a");        

                    return true;
                }
                    
            
            }
            GameResult.GameOver = false;
            return false;
        }
        void CheckWinner()
        {
            if (CheckValues(button1, button2, button3))
                return;
            if (CheckValues(button4, button5, button6))
                return;
            if (CheckValues(button7, button8, button9))
                return;



            if (CheckValues(button1, button4, button7))
                return;
            if (CheckValues(button2, button5, button8))
                return;
            if (CheckValues(button3, button6, button9))
                return;


            if (CheckValues(button7, button5, button3))
                return;
            if (CheckValues(button1, button5, button9))
                return;

        }
        void ChangeImage(Button btn)
        {
            if (btn.Tag.ToString() == "?")
            {
                switch (CurrentPlayer)
                {
                        case enPlayer.ePlayer1:
                        {
                            btn.Image = Resources.X;
                            btn.Tag = "X";
                            CurrentPlayer = enPlayer.ePlayer2;
                            lblTurn.Text = "Player2 ( O )";
                            GameResult.PlayCount++;
                            CheckWinner();

                            break;
                        }
                        case enPlayer.ePlayer2:
                        {

                            btn.Image = Resources.O;
                            btn.Tag = "O";
                            CurrentPlayer = enPlayer.ePlayer1;
                            lblTurn.Text = "Player1 ( X )";
                            GameResult.PlayCount++;
                            CheckWinner();
                            break;
                        }
                }

            }
            else
            {
                MessageBox.Show("Error You Cannot Chose This Your Enemy Chose It Before You :)","You Are In Dangers",MessageBoxButtons.OK , MessageBoxIcon.Error);
            }

            if (GameResult.PlayCount == 9)
            {
                GameResult.Winner = enWinner.eDraw;
                GameResult.GameOver = true;
                GameEnd();
            }
        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color color = Color.FromArgb(255, 255, 255, 255);
            Pen pen = new Pen(color );
            pen.Width = 10;
            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            // draw Horizontal lines
            e.Graphics.DrawLine(pen, 350, 300, 1060, 300);
            e.Graphics.DrawLine(pen, 350, 450, 1060, 450);

            // draw Vertical lines
            e.Graphics.DrawLine(pen, 560, 105, 560, 595);
            e.Graphics.DrawLine(pen, 770, 10, 770, 595);


        }
        private void button_Click(object sender, EventArgs e)
        {
            ChangeImage((Button)sender);
        }
       
        void ResetButton(Button btn)
        {
            btn.Image = Resources.question_mark_96;
            btn.Tag = "?";
            btn.BackColor = Color.Transparent;
        }
        void RestartGame()
        {
           for (int i = 1; i <= 9; i++)
            {
                ResetButton((Button)this.Controls["button"+i]);
            }
            CurrentPlayer = enPlayer.ePlayer1;
            lblTurn.Text = "Player 1 ( X ) ";
            lblWinner.Text = "In Progress";
            GameResult.PlayCount = 0;
            GameResult.GameOver = false;
            GameResult.Winner = enWinner.eGameInProgress;
        }
        private void btnRestart_Click(object sender, EventArgs e)
        {
            RestartGame();
        }
    }
}
