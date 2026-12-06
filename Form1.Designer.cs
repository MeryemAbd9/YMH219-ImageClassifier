namespace YMH219_ImageClassifier
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            btnTrain = new Button();
            btnLoad = new Button();
            btnSelect = new Button();
            lblResult = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(81, 64);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(259, 150);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnTrain
            // 
            btnTrain.Location = new Point(48, 275);
            btnTrain.Name = "btnTrain";
            btnTrain.Size = new Size(126, 29);
            btnTrain.TabIndex = 1;
            btnTrain.Text = "Modeli Eğit";
            btnTrain.UseVisualStyleBackColor = true;
            btnTrain.Click += btnTrain_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(242, 275);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(130, 29);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "Modeli Yükle";
            btnLoad.UseVisualStyleBackColor = true;
            // 
            // btnSelect
            // 
            btnSelect.Location = new Point(460, 275);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(144, 29);
            btnSelect.TabIndex = 3;
            btnSelect.Text = "Görüntü Seç";
            btnSelect.UseVisualStyleBackColor = true;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(636, 64);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(66, 20);
            lblResult.TabIndex = 4;
            lblResult.Text = "Sonuç : -";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnSelect);
            Controls.Add(btnLoad);
            Controls.Add(btnTrain);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btnTrain;
        private Button btnLoad;
        private Button btnSelect;
        private Label lblResult;
    }
}
