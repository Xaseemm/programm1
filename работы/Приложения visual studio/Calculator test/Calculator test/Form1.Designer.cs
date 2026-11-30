namespace Calculator_test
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
            this.umnoj = new System.Windows.Forms.Button();
            this.clear = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.plus = new System.Windows.Forms.Button();
            this.delit = new System.Windows.Forms.Button();
            this.chislo1 = new System.Windows.Forms.TextBox();
            this.chislo2 = new System.Windows.Forms.TextBox();
            this.resultlbl = new System.Windows.Forms.Label();
            this.znak = new System.Windows.Forms.Label();
            this.ravno = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // umnoj
            // 
            this.umnoj.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.umnoj.Location = new System.Drawing.Point(78, 223);
            this.umnoj.Name = "umnoj";
            this.umnoj.Size = new System.Drawing.Size(44, 36);
            this.umnoj.TabIndex = 2;
            this.umnoj.Text = "*";
            this.umnoj.UseVisualStyleBackColor = true;
            this.umnoj.Click += new System.EventHandler(this.umnoj_Click);
            // 
            // clear
            // 
            this.clear.Location = new System.Drawing.Point(78, 278);
            this.clear.Name = "clear";
            this.clear.Size = new System.Drawing.Size(75, 23);
            this.clear.TabIndex = 4;
            this.clear.Text = "clear";
            this.clear.UseVisualStyleBackColor = true;
            this.clear.Click += new System.EventHandler(this.clear_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button2.Location = new System.Drawing.Point(160, 181);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(44, 36);
            this.button2.TabIndex = 6;
            this.button2.Text = "-";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // plus
            // 
            this.plus.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.plus.Location = new System.Drawing.Point(78, 181);
            this.plus.Name = "plus";
            this.plus.Size = new System.Drawing.Size(44, 36);
            this.plus.TabIndex = 7;
            this.plus.Text = "+";
            this.plus.UseVisualStyleBackColor = true;
            this.plus.Click += new System.EventHandler(this.plus_Click);
            // 
            // delit
            // 
            this.delit.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.delit.Location = new System.Drawing.Point(160, 223);
            this.delit.Name = "delit";
            this.delit.Size = new System.Drawing.Size(44, 36);
            this.delit.TabIndex = 8;
            this.delit.Text = "/";
            this.delit.UseVisualStyleBackColor = true;
            this.delit.Click += new System.EventHandler(this.delit_Click);
            // 
            // chislo1
            // 
            this.chislo1.Location = new System.Drawing.Point(78, 143);
            this.chislo1.Name = "chislo1";
            this.chislo1.Size = new System.Drawing.Size(44, 20);
            this.chislo1.TabIndex = 9;
            this.chislo1.TextChanged += new System.EventHandler(this.chislo1_TextChanged);
            // 
            // chislo2
            // 
            this.chislo2.Location = new System.Drawing.Point(160, 144);
            this.chislo2.Name = "chislo2";
            this.chislo2.Size = new System.Drawing.Size(44, 20);
            this.chislo2.TabIndex = 10;
            this.chislo2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // resultlbl
            // 
            this.resultlbl.AutoSize = true;
            this.resultlbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.resultlbl.Location = new System.Drawing.Point(287, 146);
            this.resultlbl.Name = "resultlbl";
            this.resultlbl.Size = new System.Drawing.Size(0, 24);
            this.resultlbl.TabIndex = 11;
            // 
            // znak
            // 
            this.znak.AutoSize = true;
            this.znak.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.znak.Location = new System.Drawing.Point(139, 147);
            this.znak.Name = "znak";
            this.znak.Size = new System.Drawing.Size(0, 16);
            this.znak.TabIndex = 12;
            // 
            // ravno
            // 
            this.ravno.AutoSize = true;
            this.ravno.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ravno.Location = new System.Drawing.Point(231, 146);
            this.ravno.Name = "ravno";
            this.ravno.Size = new System.Drawing.Size(17, 18);
            this.ravno.TabIndex = 13;
            this.ravno.Text = "=";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ravno);
            this.Controls.Add(this.znak);
            this.Controls.Add(this.resultlbl);
            this.Controls.Add(this.chislo2);
            this.Controls.Add(this.chislo1);
            this.Controls.Add(this.delit);
            this.Controls.Add(this.plus);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.clear);
            this.Controls.Add(this.umnoj);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button umnoj;
        private System.Windows.Forms.Button clear;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button plus;
        private System.Windows.Forms.Button delit;
        private System.Windows.Forms.TextBox chislo1;
        private System.Windows.Forms.TextBox chislo2;
        private System.Windows.Forms.Label resultlbl;
        private System.Windows.Forms.Label znak;
        private System.Windows.Forms.Label ravno;
    }
}

