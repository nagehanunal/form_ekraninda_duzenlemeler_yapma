namespace form_ekraninda_duzenlemeler_yapma
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Kontrolleri burada tanımlıyoruz
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnBaslikDegistir;
        private System.Windows.Forms.Button btnFormRenkDegistir;
        private System.Windows.Forms.Button btnButonRenkDegistir;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnBaslikDegistir = new System.Windows.Forms.Button();
            this.btnFormRenkDegistir = new System.Windows.Forms.Button();
            this.btnButonRenkDegistir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(40, 49);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Yeni Form Başlığı:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(180, 46);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(199, 22);
            this.textBox1.TabIndex = 1;
            // 
            // btnBaslikDegistir
            // 
            this.btnBaslikDegistir.Location = new System.Drawing.Point(44, 98);
            this.btnBaslikDegistir.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnBaslikDegistir.Name = "btnBaslikDegistir";
            this.btnBaslikDegistir.Size = new System.Drawing.Size(336, 43);
            this.btnBaslikDegistir.TabIndex = 2;
            this.btnBaslikDegistir.Text = "Form Başlığını Değiştir";
            this.btnBaslikDegistir.UseVisualStyleBackColor = true;
            this.btnBaslikDegistir.Click += new System.EventHandler(this.btnBaslikDegistir_Click);
            // 
            // btnFormRenkDegistir
            // 
            this.btnFormRenkDegistir.Location = new System.Drawing.Point(44, 160);
            this.btnFormRenkDegistir.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnFormRenkDegistir.Name = "btnFormRenkDegistir";
            this.btnFormRenkDegistir.Size = new System.Drawing.Size(336, 43);
            this.btnFormRenkDegistir.TabIndex = 1;
            this.btnFormRenkDegistir.Text = "Form Rengini Değiştir";
            this.btnFormRenkDegistir.UseVisualStyleBackColor = true;
            this.btnFormRenkDegistir.Click += new System.EventHandler(this.btnFormRenkDegistir_Click);
            // 
            // btnButonRenkDegistir
            // 
            this.btnButonRenkDegistir.Location = new System.Drawing.Point(44, 222);
            this.btnButonRenkDegistir.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnButonRenkDegistir.Name = "btnButonRenkDegistir";
            this.btnButonRenkDegistir.Size = new System.Drawing.Size(336, 43);
            this.btnButonRenkDegistir.TabIndex = 0;
            this.btnButonRenkDegistir.Text = "Butonların Rengini Değiştir";
            this.btnButonRenkDegistir.UseVisualStyleBackColor = true;
            this.btnButonRenkDegistir.Click += new System.EventHandler(this.btnButonRenkDegistir_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(427, 308);
            this.Controls.Add(this.btnButonRenkDegistir);
            this.Controls.Add(this.btnFormRenkDegistir);
            this.Controls.Add(this.btnBaslikDegistir);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Form3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}