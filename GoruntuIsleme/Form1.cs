#nullable disable

using System;
using System.Drawing;
using System.Windows.Forms;

// DÝKKAT: Namespace ismi proje adýnla ayný olmalý.
// Eðer hata alýrsan 'GoruntuIslemeOdevi' yazan yeri kendi proje isminle deðiþtir.
namespace GoruntuIsleme
{
    public partial class Form1 : Form
    {
        // --- GLOBAL DEÐÝÞKENLER ---
        private PictureBox pbxOriginal;
        private PictureBox pbxProcessed;
        private Button btnLoad;
        private Button btnGray;
        private Button btnEdge;
        private Bitmap originalImage;

        public Form1()
        {
            // InitializeComponent();  <--- BU SATIRI SÝLDÝK, ARTIK HATA VERMEYECEK.

            // Formun ayarlarý
            this.Text = "C# ML Görüntü Ýþleme (Full Proje)";
            this.Size = new Size(950, 550);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Kendi yazdýðýmýz arayüz yükleyiciyi çalýþtýrýyoruz
            ArayuzuOlustur();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Boþ kalmasý sorun deðil, hata önleyici.
        }

        // --- TASARIM KISMI ---
        private void ArayuzuOlustur()
        {
            // Orijinal Resim Kutusu
            pbxOriginal = new PictureBox();
            pbxOriginal.Location = new Point(20, 20);
            pbxOriginal.Size = new Size(350, 350);
            pbxOriginal.BorderStyle = BorderStyle.Fixed3D;
            pbxOriginal.SizeMode = PictureBoxSizeMode.StretchImage;
            this.Controls.Add(pbxOriginal);

            // Ýþlenmiþ Resim Kutusu
            pbxProcessed = new PictureBox();
            pbxProcessed.Location = new Point(550, 20);
            pbxProcessed.Size = new Size(350, 350);
            pbxProcessed.BorderStyle = BorderStyle.Fixed3D;
            pbxProcessed.SizeMode = PictureBoxSizeMode.StretchImage;
            this.Controls.Add(pbxProcessed);

            // 1. Resim Yükle Butonu
            btnLoad = new Button();
            btnLoad.Text = "Resim Yükle";
            btnLoad.Location = new Point(50, 390);
            btnLoad.Size = new Size(120, 40);
            btnLoad.BackColor = Color.LightBlue;
            btnLoad.Click += ResimYukle_Click;
            this.Controls.Add(btnLoad);

            // 2. Gri Yap Butonu
            btnGray = new Button();
            btnGray.Text = "Griye Çevir";
            btnGray.Location = new Point(190, 390);
            btnGray.Size = new Size(120, 40);
            btnGray.BackColor = Color.LightGreen;
            btnGray.Click += GriYap_Click;
            this.Controls.Add(btnGray);

            // 3. Kenar Bul Butonu
            btnEdge = new Button();
            btnEdge.Text = "Kenar Bul (Türev)";
            btnEdge.Location = new Point(400, 390);
            btnEdge.Size = new Size(150, 40);
            btnEdge.BackColor = Color.Orange;
            btnEdge.Font = new Font(this.Font, FontStyle.Bold);
            btnEdge.Click += KenarBul_Click;
            this.Controls.Add(btnEdge);
        }

        // --- BUTON OLAYLARI ---

        private void ResimYukle_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Resim Dosyalarý|*.jpg;*.jpeg;*.png;*.bmp";

            if (open.ShowDialog() == DialogResult.OK)
            {
                originalImage = new Bitmap(open.FileName);
                pbxOriginal.Image = originalImage;
            }
        }

        private void GriYap_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;

            Bitmap grayImage = new Bitmap(originalImage.Width, originalImage.Height);

            for (int x = 0; x < originalImage.Width; x++)
            {
                for (int y = 0; y < originalImage.Height; y++)
                {
                    Color pixelColor = originalImage.GetPixel(x, y);
                    int avg = (pixelColor.R + pixelColor.G + pixelColor.B) / 3;
                    grayImage.SetPixel(x, y, Color.FromArgb(avg, avg, avg));
                }
            }
            pbxProcessed.Image = grayImage;
        }

        private void KenarBul_Click(object sender, EventArgs e)
        {
            if (originalImage == null)
            {
                MessageBox.Show("Önce resim yükle!");
                return;
            }

            Bitmap edgeImage = new Bitmap(originalImage.Width, originalImage.Height);

            for (int x = 0; x < originalImage.Width - 1; x++)
            {
                for (int y = 0; y < originalImage.Height; y++)
                {
                    Color c1 = originalImage.GetPixel(x, y);
                    Color c2 = originalImage.GetPixel(x + 1, y);

                    int gray1 = (c1.R + c1.G + c1.B) / 3;
                    int gray2 = (c2.R + c2.G + c2.B) / 3;

                    int fark = Math.Abs(gray1 - gray2);

                    if (fark > 30)
                    {
                        edgeImage.SetPixel(x, y, Color.White);
                    }
                    else
                    {
                        edgeImage.SetPixel(x, y, Color.Black);
                    }
                }
            }
            pbxProcessed.Image = edgeImage;
        }
    }
}