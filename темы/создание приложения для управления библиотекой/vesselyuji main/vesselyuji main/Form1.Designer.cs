namespace vesselyuji_main
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.txtArturotch = new System.Windows.Forms.TextBox();
            this.lblArtur = new System.Windows.Forms.Label();
            this.txtArthurfam = new System.Windows.Forms.TextBox();
            this.txtArthurima = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(178, 330);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtArturotch
            // 
            this.txtArturotch.Location = new System.Drawing.Point(277, 330);
            this.txtArturotch.Name = "txtArturotch";
            this.txtArturotch.Size = new System.Drawing.Size(156, 20);
            this.txtArturotch.TabIndex = 1;
            this.txtArturotch.Text = "Введите отчество";
            // 
            // lblArtur
            // 
            this.lblArtur.AutoSize = true;
            this.lblArtur.Font = new System.Drawing.Font("MV Boli", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblArtur.Location = new System.Drawing.Point(499, 330);
            this.lblArtur.Name = "lblArtur";
            this.lblArtur.Size = new System.Drawing.Size(48, 20);
            this.lblArtur.TabIndex = 2;
            this.lblArtur.Text = "Name";
            // 
            // txtArthurfam
            // 
            this.txtArthurfam.Location = new System.Drawing.Point(277, 294);
            this.txtArthurfam.Name = "txtArthurfam";
            this.txtArthurfam.Size = new System.Drawing.Size(156, 20);
            this.txtArthurfam.TabIndex = 3;
            this.txtArthurfam.Text = "Введите фамилию";
            this.txtArthurfam.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtArthurima
            // 
            this.txtArthurima.Location = new System.Drawing.Point(277, 257);
            this.txtArthurima.Name = "txtArthurima";
            this.txtArthurima.Size = new System.Drawing.Size(156, 20);
            this.txtArthurima.TabIndex = 4;
            this.txtArthurima.Text = "Введите имя:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkOrchid;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtArthurima);
            this.Controls.Add(this.txtArthurfam);
            this.Controls.Add(this.lblArtur);
            this.Controls.Add(this.txtArturotch);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Kazaev Arthur";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtArturotch;
        private System.Windows.Forms.Label lblArtur;
        private System.Windows.Forms.TextBox txtArthurfam;
        private System.Windows.Forms.TextBox txtArthurima;
    }
}

