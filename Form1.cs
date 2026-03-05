using WinFormsApp1.Properties;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {


        enum Enplayer
        {
            Player1,
            Player2
        }

        enum EnWinner
        {
            Player1,
            Player2,
            Draw,
            InProgress
        }

        struct stGameStatus
        {
            public EnWinner Winner;
            public bool GameOver;
            public short PlayCount;
        }

        Enplayer TurnPlayer = Enplayer.Player1;
        stGameStatus StatusGame;

        public void ChangeImage(Button Btn)
        {
            if (Btn.Tag.ToString() == "?")
            {
                switch (TurnPlayer)
                {
                    case Enplayer.Player1:
                        Btn.Image = Resources.X;
                        TurnPlayer = Enplayer.Player2;
                        lblTurn.Text = "Player2";
                        Btn.Tag = "X";
                        StatusGame.PlayCount++;
                        CheckWinner();
                        break;
                    case Enplayer.Player2:
                        Btn.Image = Resources.O;
                        TurnPlayer = Enplayer.Player1;
                        lblTurn.Text = "Player1";
                        Btn.Tag = "O";
                        StatusGame.PlayCount++;
                        CheckWinner();
                        break;

                }
            }
            else
            {
                MessageBox.Show("Wrong Choice", "Wrong Choice", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (StatusGame.PlayCount == 9 && StatusGame.GameOver == false)
            {
                StatusGame.GameOver = true;
                StatusGame.Winner = EnWinner.Draw;
                EndGame();
            }
        }


        public bool CheckValue(Button Btn1, Button Btn2, Button Btn3)
        {
            if (Btn1.Tag.ToString() != "?" && Btn1.Tag.ToString() == Btn2.Tag.ToString() && Btn1.Tag.ToString() == Btn3.Tag.ToString())
            {


                Btn1.BackColor = Color.GreenYellow;
                Btn2.BackColor = Color.GreenYellow;
                Btn3.BackColor = Color.GreenYellow;
                if (Btn1.Tag.ToString() == "X")
                {
                    StatusGame.Winner = EnWinner.Player1;
                    StatusGame.GameOver = true;
                    EndGame();
                    return true;
                }
                else
                {
                    StatusGame.Winner = EnWinner.Player2;
                    StatusGame.GameOver = true;
                    EndGame();
                    return true;
                }
            }
            StatusGame.GameOver = false;
            return false;

        }

        void EndGame()
        {
            lblTurn.Text = "Game Over";
            switch (StatusGame.Winner)
            {
                case EnWinner.Player1:
                    lblWinner.Text = "Player1";
                    break;
                case EnWinner.Player2:
                    lblWinner.Text = "Player2";
                    break;
                default:
                    lblWinner.Text = "Draw";
                    break;
            }
            MessageBox.Show("GameOver", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }


        public void RestartButton(Button Btn)
        {
            Btn.BackColor = Color.AntiqueWhite;
            Btn.Image = Resources.question_mark_96;
            Btn.Tag = "?";
            Btn.FlatStyle = FlatStyle.Flat;
        }


        public void RestartGame()
        {

            RestartButton(button1);
            RestartButton(button2);
            RestartButton(button3);
            RestartButton(button4);
            RestartButton(button5);
            RestartButton(button6);
            RestartButton(button7);
            RestartButton(button8);
            RestartButton(button9);

            lblTurn.Text = "Player1";
            lblWinner.Text = "InProgress";
            TurnPlayer = Enplayer.Player1;
            StatusGame.Winner = EnWinner.InProgress;
            StatusGame.GameOver = false;
            StatusGame.PlayCount = 0;

        }

        public void CheckWinner()
        {
            if (CheckValue(button1, button2, button3))
                return;
            if (CheckValue(button4, button5, button6))
                return;
            if (CheckValue(button7, button8, button9))
                return;
            if (CheckValue(button1, button4, button7))
                return;
            if (CheckValue(button2, button5, button8))
                return;
            if (CheckValue(button3, button6, button9))
                return;
            if (CheckValue(button1, button5, button9))
                return;
            if (CheckValue(button3, button5, button7))
                return;
        }



        public Form1()
        {
            InitializeComponent();
        }

     


        private void button10_Click(object sender, EventArgs e)
        {
            RestartGame();
        }

        private void button_Click(object sender, EventArgs e)
        {
            ChangeImage((Button)sender);
        }
    }
}
