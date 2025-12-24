namespace İş_ve_İşçi_Bulma
{
    partial class Form9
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form9));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_Saatlikucret = new System.Windows.Forms.TextBox();
            this.txt_Is = new System.Windows.Forms.TextBox();
            this.txt_Konum = new System.Windows.Forms.TextBox();
            this.txt_Acıklama = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(189, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Saatlik Ücret";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 374);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(139, 32);
            this.label2.TabIndex = 1;
            this.label2.Text = "Açıklama";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 245);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 32);
            this.label3.TabIndex = 2;
            this.label3.Text = "Konum";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 125);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 32);
            this.label4.TabIndex = 3;
            this.label4.Text = "İş";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // txt_Saatlikucret
            // 
            this.txt_Saatlikucret.Location = new System.Drawing.Point(18, 44);
            this.txt_Saatlikucret.Name = "txt_Saatlikucret";
            this.txt_Saatlikucret.Size = new System.Drawing.Size(259, 38);
            this.txt_Saatlikucret.TabIndex = 4;
            // 
            // txt_Is
            // 
            this.txt_Is.Location = new System.Drawing.Point(12, 160);
            this.txt_Is.Name = "txt_Is";
            this.txt_Is.Size = new System.Drawing.Size(259, 38);
            this.txt_Is.TabIndex = 5;
            this.txt_Is.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // txt_Konum
            // 
            this.txt_Konum.Location = new System.Drawing.Point(18, 280);
            this.txt_Konum.Name = "txt_Konum";
            this.txt_Konum.Size = new System.Drawing.Size(259, 38);
            this.txt_Konum.TabIndex = 6;
            // 
            // txt_Acıklama
            // 
            this.txt_Acıklama.Location = new System.Drawing.Point(18, 409);
            this.txt_Acıklama.Name = "txt_Acıklama";
            this.txt_Acıklama.Size = new System.Drawing.Size(259, 38);
            this.txt_Acıklama.TabIndex = 7;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(344, 34);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(235, 99);
            this.button1.TabIndex = 8;
            this.button1.Text = "Kaydetmek için tıklayınız";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(344, 169);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(222, 237);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // Form9
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(17F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(621, 466);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txt_Acıklama);
            this.Controls.Add(this.txt_Konum);
            this.Controls.Add(this.txt_Is);
            this.Controls.Add(this.txt_Saatlikucret);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "Form9";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "iş Ekleme";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_Saatlikucret;
        private System.Windows.Forms.TextBox txt_Is;
        private System.Windows.Forms.TextBox txt_Konum;
        private System.Windows.Forms.TextBox txt_Acıklama;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}