using System;
using System.Drawing;
using System.Windows.Forms;

namespace UlduzToplama
{
    public partial class Form1 : Form
    {
        int xal = 0;
        int qalanVaxt = 30;
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
            btnUlduz.Visible = false;
            timerVaxt.Interval = 1000;
            timerUlduz.Interval = 800;
        }

        private void btnBasla_Click(object sender, EventArgs e)
        {
            xal = 0;
            qalanVaxt = 30;

            lblXal.Text = "Xal: " + xal;
            lblVaxt.Text = "Vaxt: " + qalanVaxt;

            btnBasla.Enabled = false;
            btnUlduz.Visible = true;

            UlduzuYerlesdir();

            timerVaxt.Start();
            timerUlduz.Start();
        }

        private void UlduzuYerlesdir()
        {
            int minX = 10;
            int maxX = this.ClientSize.Width - btnUlduz.Width - 10;
            int minY = panelTop.Height + 10;
            int maxY = this.ClientSize.Height - btnUlduz.Height - 10;

            if (maxX > minX && maxY > minY)
            {
                int yeniX = rnd.Next(minX, maxX);
                int yeniY = rnd.Next(minY, maxY);
                btnUlduz.Location = new Point(yeniX, yeniY);
            }
        }

        private void timerUlduz_Tick(object sender, EventArgs e)
        {
            UlduzuYerlesdir();
        }

        private void btnUlduz_Click(object sender, EventArgs e)
        {
            xal++;
            lblXal.Text = "Xal: " + xal;

            timerUlduz.Stop();
            UlduzuYerlesdir();
            timerUlduz.Start();
        }

        private void timerVaxt_Tick(object sender, EventArgs e)
        {
            qalanVaxt--;
            lblVaxt.Text = "Vaxt: " + qalanVaxt;

            if (qalanVaxt <= 0)
            {
                timerVaxt.Stop();
                timerUlduz.Stop();

                btnUlduz.Visible = false;
                btnBasla.Enabled = true;

                MessageBox.Show("Oyun bitdi! Sizin yekun xalınız: " + xal, "Nəticə", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}