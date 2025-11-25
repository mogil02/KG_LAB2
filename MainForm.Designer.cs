namespace KG_lr2
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.buttonLoad = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button();
            this.buttonIntervalAlgorithm = new System.Windows.Forms.Button();
            this.pictureBox = new KG_lr2.ScenePictureBox();
            this.buttonShowOriginal = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonLoad
            // 
            this.buttonLoad.Location = new System.Drawing.Point(409, 22);
            this.buttonLoad.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonLoad.Name = "buttonLoad";
            this.buttonLoad.Size = new System.Drawing.Size(178, 59);
            this.buttonLoad.TabIndex = 0;
            this.buttonLoad.Text = "Загрузка объекта";
            this.buttonLoad.UseVisualStyleBackColor = true;
            this.buttonLoad.Click += new System.EventHandler(this.buttonLoad_Click);
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(409, 211);
            this.buttonClear.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(178, 59);
            this.buttonClear.TabIndex = 2;
            this.buttonClear.Text = "Очистка экрана";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // buttonIntervalAlgorithm
            // 
            this.buttonIntervalAlgorithm.Location = new System.Drawing.Point(409, 85);
            this.buttonIntervalAlgorithm.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonIntervalAlgorithm.Name = "buttonIntervalAlgorithm";
            this.buttonIntervalAlgorithm.Size = new System.Drawing.Size(178, 59);
            this.buttonIntervalAlgorithm.TabIndex = 3;
            this.buttonIntervalAlgorithm.Text = "Интервальный алгоритм";
            this.buttonIntervalAlgorithm.UseVisualStyleBackColor = true;
            this.buttonIntervalAlgorithm.Click += new System.EventHandler(this.buttonIntervalAlgorithm_Click);
            // 
            // pictureBox
            // 
            this.pictureBox.Location = new System.Drawing.Point(9, 10);
            this.pictureBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.SceneImage = null;
            this.pictureBox.Size = new System.Drawing.Size(384, 349);
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox.TabIndex = 4;
            this.pictureBox.TabStop = false;
            // 
            // buttonShowOriginal
            // 
            this.buttonShowOriginal.Location = new System.Drawing.Point(409, 148);
            this.buttonShowOriginal.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonShowOriginal.Name = "buttonShowOriginal";
            this.buttonShowOriginal.Size = new System.Drawing.Size(178, 59);
            this.buttonShowOriginal.TabIndex = 5;
            this.buttonShowOriginal.Text = "Показать исходные фигуры";
            this.buttonShowOriginal.UseVisualStyleBackColor = true;
            this.buttonShowOriginal.Click += new System.EventHandler(this.buttonShowOriginal_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 373);
            this.Controls.Add(this.buttonShowOriginal);
            this.Controls.Add(this.pictureBox);
            this.Controls.Add(this.buttonIntervalAlgorithm);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.buttonLoad);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "MainForm";
            this.Text = "Удаление невидимых линий - Интервальный алгоритм";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Button buttonLoad;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.Button buttonIntervalAlgorithm;
        private ScenePictureBox pictureBox;
        private System.Windows.Forms.Button buttonShowOriginal;
    }
}