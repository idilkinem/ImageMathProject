using System;
using System.Drawing;
using System.Windows.Forms;

namespace ImageMathProject
{
    public partial class Form1 : Form
    {
        private Bitmap _originalImage;

        private PictureBox pictureBoxOriginal;
        private PictureBox pictureBoxProcessed;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Image Math Project";
            this.ClientSize = new Size(900, 550);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Orijinal resim için PictureBox
            pictureBoxOriginal = new PictureBox();
            pictureBoxOriginal.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxOriginal.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxOriginal.Location = new Point(10, 10);
            pictureBoxOriginal.Size = new Size(400, 400);
            this.Controls.Add(pictureBoxOriginal);

            // İşlenmiş resim için PictureBox
            pictureBoxProcessed = new PictureBox();
            pictureBoxProcessed.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxProcessed.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxProcessed.Location = new Point(470, 10);
            pictureBoxProcessed.Size = new Size(400, 400);
            this.Controls.Add(pictureBoxProcessed);

            // Resim Yükle butonu
            Button buttonLoad = new Button();
            buttonLoad.Text = "Resim Yükle";
            buttonLoad.Size = new Size(120, 40);
            buttonLoad.Location = new Point(180, 440);
            buttonLoad.Click += (sender, e) =>
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        _originalImage = new Bitmap(ofd.FileName);
                        pictureBoxOriginal.Image = _originalImage;
                        pictureBoxProcessed.Image = null;
                    }
                }
            };
            this.Controls.Add(buttonLoad);

            // Gri Yap butonu
            Button buttonGray = new Button();
            buttonGray.Text = "Gri Yap";
            buttonGray.Size = new Size(120, 40);
            buttonGray.Location = new Point(360, 440);
            buttonGray.Click += (sender, e) =>
            {
                if (_originalImage == null)
                {
                    MessageBox.Show("Önce bir resim yükle.");
                    return;
                }

                Bitmap gray = ToGrayscale(_originalImage);
                pictureBoxProcessed.Image = gray;
            };
            this.Controls.Add(buttonGray);

            // Kenar Bul butonu
            Button buttonEdge = new Button();
            buttonEdge.Text = "Kenar Bul";
            buttonEdge.Size = new Size(120, 40);
            buttonEdge.Location = new Point(540, 440);
            buttonEdge.Click += (sender, e) =>
            {
                if (_originalImage == null)
                {
                    MessageBox.Show("Önce bir resim yükle.");
                    return;
                }

                Bitmap edges = DetectEdges(_originalImage);
                pictureBoxProcessed.Image = edges;
            };
            this.Controls.Add(buttonEdge);
        }

        private Bitmap ToGrayscale(Bitmap source)
        {
            Bitmap result = new Bitmap(source.Width, source.Height);

            for (int y = 0; y < source.Height; y++)
            {
                for (int x = 0; x < source.Width; x++)
                {
                    Color pixel = source.GetPixel(x, y);
                    int gray = (int)(0.3 * pixel.R + 0.59 * pixel.G + 0.11 * pixel.B);
                    Color grayColor = Color.FromArgb(gray, gray, gray);
                    result.SetPixel(x, y, grayColor);
                }
            }

            return result;
        }

        private Bitmap DetectEdges(Bitmap source)
        {
            Bitmap gray = ToGrayscale(source);
            Bitmap result = new Bitmap(gray.Width, gray.Height);

            int[,] Gx = new int[,]
            {
                { -1, 0, 1 },
                { -2, 0, 2 },
                { -1, 0, 1 }
            };

            int[,] Gy = new int[,]
            {
                { -1, -2, -1 },
                {  0,  0,  0 },
                {  1,  2,  1 }
            };

            for (int y = 1; y < gray.Height - 1; y++)
            {
                for (int x = 1; x < gray.Width - 1; x++)
                {
                    int sumX = 0;
                    int sumY = 0;

                    for (int ky = -1; ky <= 1; ky++)
                    {
                        for (int kx = -1; kx <= 1; kx++)
                        {
                            Color p = gray.GetPixel(x + kx, y + ky);
                            int intensity = p.R;

                            sumX += intensity * Gx[ky + 1, kx + 1];
                            sumY += intensity * Gy[ky + 1, kx + 1];
                        }
                    }

                    int magnitude = Math.Abs(sumX) + Math.Abs(sumY);

                    int threshold = 100;
                    int value = (magnitude > threshold) ? 255 : 0;

                    Color edgeColor = Color.FromArgb(value, value, value);
                    result.SetPixel(x, y, edgeColor);
                }
            }

            return result;
        }
    }
}
