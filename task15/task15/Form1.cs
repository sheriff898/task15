namespace task15
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        int addimSayi = 0;
        int adamSureti = 20;
        int bombaSureti = 12;

        int adamX;
        int adamY;
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;
            timer1.Tick += timer1_Tick;

            timer1.Interval = 50;
            timer1.Enabled = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Size = new Size(450, 720);
            this.KeyPreview = true;
            OyunuSifirla();
        }
        private void OyunuSifirla()
        {
            addimSayi = 0;

            adamX = (this.ClientSize.Width - pictureBox4.Width) / 2;
            adamY = this.ClientSize.Height - pictureBox4.Height - 20;

            pictureBox3.Location = new Point(adamX, adamY);
            pictureBox4.Location = new Point(adamX, adamY);

            pictureBox3.Visible = false;
            pictureBox4.Visible = false;

            BombalariYuxariQaytar(pictureBox1);
            BombalariYuxariQaytar(pictureBox2);
            pictureBox2.Top = -250;

            timer1.Start();
        }
        private void BombalariYuxariQaytar(PictureBox bomba)
        {
            bomba.Top = rnd.Next(10, 50);
            bomba.Left = rnd.Next(0, this.ClientSize.Width - bomba.Width);
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                pictureBox3.Visible = true;
                pictureBox4.Visible = false;

                if (adamX - adamSureti >= 0)
                {
                    adamX -= adamSureti;
                }
                else
                {
                    adamX = 0;
                }

                pictureBox3.Left = adamX;
                pictureBox4.Left = adamX;
            }
            else if (e.KeyCode == Keys.Right)
            {
                pictureBox4.Visible = true;
                pictureBox3.Visible = false;

                if (adamX + adamSureti <= this.ClientSize.Width - pictureBox4.Width)
                {
                    adamX += adamSureti;
                }
                else
                {
                    adamX = this.ClientSize.Width - pictureBox4.Width;
                }

                pictureBox4.Left = adamX;
                pictureBox3.Left = adamX;
            }
        }
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Right)
            {
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            pictureBox1.Top += bombaSureti;
            pictureBox2.Top += bombaSureti;

            Rectangle adamSahesi = new Rectangle(adamX, adamY, pictureBox4.Width, pictureBox4.Height);

            if (pictureBox1.Bounds.IntersectsWith(adamSahesi) || pictureBox2.Bounds.IntersectsWith(adamSahesi))
            {
                OyunuBitir();
                return;
            }

            if (pictureBox1.Top > this.ClientSize.Height)
            {
                addimSayi++;
                BombalariYuxariQaytar(pictureBox1);
            }

            if (pictureBox2.Top > this.ClientSize.Height)
            {
                addimSayi++;
                BombalariYuxariQaytar(pictureBox2);
            }
        }
        private void OyunuBitir()
        {
            timer1.Stop();

            MessageBox.Show("Oyun bitdi! Sizin nəticə: " + addimSayi, "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult cavab = MessageBox.Show("Yeni oyun başlasınmı?", "Məlumat", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cavab == DialogResult.Yes)
            {
                OyunuSifirla();
            }
            else
            {
                Application.Exit();
            }
        }
    }
}
