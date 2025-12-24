namespace İş_ve_İşçi_Bulma
{
    partial class Form11
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form11));
            this.Saatlikucret = new System.Windows.Forms.Label();
            this.Konum = new System.Windows.Forms.Label();
            this.Acıklama = new System.Windows.Forms.Label();
            this.Is = new System.Windows.Forms.Label();
            this.txt_Is = new System.Windows.Forms.TextBox();
            this.txt_Saatlikucret = new System.Windows.Forms.TextBox();
            this.txt_Konum = new System.Windows.Forms.TextBox();
            this.txt_Acıklama = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // Saatlikucret
            // 
            this.Saatlikucret.AutoSize = true;
            this.Saatlikucret.Location = new System.Drawing.Point(12, 9);
            this.Saatlikucret.Name = "Saatlikucret";
            this.Saatlikucret.Size = new System.Drawing.Size(185, 32);
            this.Saatlikucret.TabIndex = 0;
            this.Saatlikucret.Text = "Saatlik ücret";
            this.Saatlikucret.Click += new System.EventHandler(this.label1_Click);
            // 
            // Konum
            // 
            this.Konum.AutoSize = true;
            this.Konum.Location = new System.Drawing.Point(12, 220);
            this.Konum.Name = "Konum";
            this.Konum.Size = new System.Drawing.Size(110, 32);
            this.Konum.TabIndex = 1;
            this.Konum.Text = "Konum";
            // 
            // Acıklama
            // 
            this.Acıklama.AutoSize = true;
            this.Acıklama.Location = new System.Drawing.Point(12, 340);
            this.Acıklama.Name = "Acıklama";
            this.Acıklama.Size = new System.Drawing.Size(139, 32);
            this.Acıklama.TabIndex = 2;
            this.Acıklama.Text = "Açıklama";
            // 
            // Is
            // 
            this.Is.AutoSize = true;
            this.Is.Location = new System.Drawing.Point(12, 107);
            this.Is.Name = "Is";
            this.Is.Size = new System.Drawing.Size(38, 32);
            this.Is.TabIndex = 3;
            this.Is.Text = "İş";
            // 
            // txt_Is
            // 
            this.txt_Is.Location = new System.Drawing.Point(12, 142);
            this.txt_Is.Name = "txt_Is";
            this.txt_Is.Size = new System.Drawing.Size(253, 38);
            this.txt_Is.TabIndex = 4;
            // 
            // txt_Saatlikucret
            // 
            this.txt_Saatlikucret.Location = new System.Drawing.Point(18, 44);
            this.txt_Saatlikucret.Name = "txt_Saatlikucret";
            this.txt_Saatlikucret.Size = new System.Drawing.Size(253, 38);
            this.txt_Saatlikucret.TabIndex = 5;
            // 
            // txt_Konum
            // 
            this.txt_Konum.Location = new System.Drawing.Point(12, 255);
            this.txt_Konum.Name = "txt_Konum";
            this.txt_Konum.Size = new System.Drawing.Size(253, 38);
            this.txt_Konum.TabIndex = 6;
            // 
            // txt_Acıklama
            // 
            this.txt_Acıklama.Location = new System.Drawing.Point(18, 375);
            this.txt_Acıklama.Name = "txt_Acıklama";
            this.txt_Acıklama.Size = new System.Drawing.Size(253, 38);
            this.txt_Acıklama.TabIndex = 7;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(308, 24);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(207, 76);
            this.button1.TabIndex = 8;
            this.button1.Text = "Eklemek İçin Tıklayınız";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(308, 130);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(222, 242);
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // Form11
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(17F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(553, 435);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txt_Acıklama);
            this.Controls.Add(this.txt_Konum);
            this.Controls.Add(this.txt_Saatlikucret);
            this.Controls.Add(this.txt_Is);
            this.Controls.Add(this.Is);
            this.Controls.Add(this.Acıklama);
            this.Controls.Add(this.Konum);
            this.Controls.Add(this.Saatlikucret);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "Form11";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "iş Ekleme";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Saatlikucret;
        private System.Windows.Forms.Label Konum;
        private System.Windows.Forms.Label Acıklama;
        private System.Windows.Forms.Label Is;
        private System.Windows.Forms.TextBox txt_Is;
        private System.Windows.Forms.TextBox txt_Saatlikucret;
        private System.Windows.Forms.TextBox txt_Konum;
        private System.Windows.Forms.TextBox txt_Acıklama;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}