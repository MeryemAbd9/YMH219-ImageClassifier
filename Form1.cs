namespace YMH219_ImageClassifier
{
    public partial class Form1 : Form
    {
        private readonly MLService _service = new MLService();
        private readonly string _modelPath =
            Path.Combine(AppContext.BaseDirectory, "model.zip");
        private bool _modelLoaded = false;

        public Form1()
        {
            InitializeComponent();
            btnLoad.Click += btnLoad_Click;
            btnSelect.Click += btnSelect_Click;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private async void btnTrain_Click(object sender, EventArgs e)
        {
            try
            {
                btnTrain.Enabled = false;
                lblResult.Text = "Eğitiliyor... bekleyin";
                string dataset = @"C:\Users\merya\OneDrive\Desktop\Dataset";
                await Task.Run(() => _service.Train(dataset, _modelPath));
                lblResult.Text = "Eğitim tamamlandı";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
                lblResult.Text = "Hata";
            }
            finally
            {
                btnTrain.Enabled = true;
            }
        }

        private void btnLoad_Click(object? sender, EventArgs e)
        {
            try
            {
                _service.LoadModel(_modelPath);
                _modelLoaded = true;
                lblResult.Text = "Model yüklendi";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
                lblResult.Text = "Model yüklenemedi";
            }
        }

        private void btnSelect_Click(object? sender, EventArgs e)
        {
            if (!_modelLoaded)
            {
                MessageBox.Show("Önce modeli yükleyin.", "Uyarı");
                return;
            }

            using var dialog = new OpenFileDialog
            {
                Filter = "Görüntüler|*.jpg;*.jpeg;*.png"
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                pictureBox1.Image?.Dispose();
                using (var img = Image.FromFile(dialog.FileName))
                {
                    pictureBox1.Image = new Bitmap(img);
                }

                var (label, confidence) = _service.Predict(dialog.FileName);
                lblResult.Text = $"Sonuç: {label} (%{confidence * 100:F1})";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
                lblResult.Text = "Tahmin yapılamadı";
            }
        }
    }
}