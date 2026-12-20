using EZInput;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Space_shooter_game
{
    public partial class Form1 : Form
    {
        List<PictureBox> FireList = new List<PictureBox>();
         List<PictureBox> enemyFires = new List<PictureBox>();
        Random rand = new Random();
        PictureBox enem1;
        PictureBox enem2;
        string enemyBlackDirection = "MovingRight";
        string enemyBlueDirection = "MovingLeft";
        int enemyBlackLastTimeToFire = 0;
        int enemyBlueLastTimeToFire = 0;
        int enemyBlackTimeToFire = 30;
        int enemyBlueTimeToFire = 40;
        bool isBlackLive = true;
        bool isBlueLive = true;
        public Form1()
        {
            InitializeComponent();
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Keyboard.IsKeyPressed(Key.LeftArrow))
            {
                myplayer.Left -= 5;
            }
            if (Keyboard.IsKeyPressed(Key.RightArrow))
            {
                myplayer.Left += 5;
            }
            if (Keyboard.IsKeyPressed(Key.UpArrow))
            {
                myplayer.Top -= 5;
            }
            if (Keyboard.IsKeyPressed(Key.DownArrow))
            {
                myplayer.Top += 5;
            }
            if (Keyboard.IsKeyPressed(Key.Space))
            {
                Image img = Properties.Resources.fireimg;
                PictureBox Fire = new PictureBox();
                Fire.Image = img;
                Fire.Width = 7;
                Fire.Height = 15;
                Fire.BackColor = Color.Transparent;
                Fire.Left = myplayer.Left + (myplayer.Width / 2) - 5;
                Fire.Top = myplayer.Top;
                FireList.Add(Fire);
                this.Controls.Add(Fire);
            }
            foreach (PictureBox fire in FireList.ToList())
            {
                fire.Top -= 20;
                if (fire.Bottom < 0)
                {
                    FireList.Remove(fire);
                    this.Controls.Remove(fire);
                    fire.Dispose();
                }
            }
            moveEnemy(enem1, ref enemyBlackDirection);
            moveEnemy(enem2, ref enemyBlueDirection);
            //create enemy fire
            enemyBlackLastTimeToFire++;
            enemyBlueLastTimeToFire++;
            if (enemyBlueLastTimeToFire >= enemyBlueTimeToFire)
            {

                Image fireImage = Properties.Resources.enemyfire;
                PictureBox pbFire = createFire(fireImage, enem1);
                enemyFires.Add(pbFire);
                enemyFires.Add(pbFire);
                this.Controls.Add(pbFire);
                enemyBlueLastTimeToFire = 0;

            }

            if (enemyBlackLastTimeToFire >= enemyBlackTimeToFire)
            {

                Image fireImage = Properties.Resources.enemyfire;
                PictureBox pbFire = createFire(fireImage, enem2);
                enemyFires.Add(pbFire);
                this.Controls.Add(pbFire);
                enemyBlackLastTimeToFire = 0;


            }
            foreach (PictureBox fire in enemyFires.ToList())
            {
                fire.Top += 20;

                if (fire.Top < 0)
                {
                    enemyFires.Remove(fire);
                    this.Controls.Remove(fire);
                    fire.Dispose();
                }
            }
            
        }
        // enemy code
        private PictureBox createEnemy(Image img)
        {

            PictureBox pbEnemy = new PictureBox();

            int left = rand.Next(30, this.Width);
            int top = rand.Next(5, img.Height + 20);

            pbEnemy.Left = left;
            pbEnemy.Top = top;
            pbEnemy.Height = 60;
            pbEnemy.Width = 60;
            pbEnemy.BackColor = Color.Transparent;
            pbEnemy.SizeMode = PictureBoxSizeMode.StretchImage;
            pbEnemy.Image = img;
           
            return pbEnemy;


        }
        private void moveEnemy(PictureBox enemy, ref string enemyDirection)
        {

            if (enemyDirection == "MovingRight")
            {
                enemy.Left = enemy.Left + 10;
            }
            if (enemyDirection == "MovingLeft")
            {

                enemy.Left = enemy.Left - 10;
            }

            if ((enemy.Left + enemy.Width) > this.Width)
            {
                enemyDirection = "MovingLeft";
            }
            if (enemy.Left <= 2)
            {
                enemyDirection = "MovingRight";
            }

            

        }


        private void Form1_Load_1(object sender, EventArgs e)
        {
            enem1 = createEnemy(Properties.Resources.enemy1);
            enem2 = createEnemy(Properties.Resources.enemy2);
            this.Controls.Add(enem1);
            this.Controls.Add(enem2);

        }
        // fire creation combined function
        private PictureBox createFire(Image fireImage, PictureBox source) {

            PictureBox pbFire = new PictureBox();
           
            pbFire.Image = fireImage;
            pbFire.Width = 30;
            pbFire.Height = 30;
            pbFire.BackColor = Color.Transparent;
            pbFire.SizeMode = PictureBoxSizeMode.StretchImage;
            System.Drawing.Point fireLocation;
            fireLocation = new System.Drawing.Point();
            fireLocation.X = source.Left + (source.Width / 2) - 5;
            fireLocation.Y = source.Top;
            pbFire.Location = fireLocation;
            return pbFire;

        }
        


        private void myplayer_Click(object sender, EventArgs e)
        {

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }
    }
}