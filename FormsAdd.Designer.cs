namespace BIG3_2026
{
    partial class FormsAdd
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
            this.BoxPrenom = new System.Windows.Forms.CheckBox();
            this.BoxNom = new System.Windows.Forms.CheckBox();
            this.BoxDateBorn = new System.Windows.Forms.CheckBox();
            this.BoxTel = new System.Windows.Forms.CheckBox();
            this.BoxZoneBorn = new System.Windows.Forms.CheckBox();
            this.ListeNom = new System.Windows.Forms.ListBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // BoxPrenom
            // 
            this.BoxPrenom.AutoSize = true;
            this.BoxPrenom.Location = new System.Drawing.Point(60, 40);
            this.BoxPrenom.Name = "BoxPrenom";
            this.BoxPrenom.Size = new System.Drawing.Size(76, 20);
            this.BoxPrenom.TabIndex = 0;
            this.BoxPrenom.Text = "Prenom";
            this.BoxPrenom.UseVisualStyleBackColor = true;
            this.BoxPrenom.CheckedChanged += new System.EventHandler(this.BoxPrenom_CheckedChanged);
            // 
            // BoxNom
            // 
            this.BoxNom.AutoSize = true;
            this.BoxNom.Location = new System.Drawing.Point(60, 85);
            this.BoxNom.Name = "BoxNom";
            this.BoxNom.Size = new System.Drawing.Size(58, 20);
            this.BoxNom.TabIndex = 1;
            this.BoxNom.Text = "Nom";
            this.BoxNom.UseVisualStyleBackColor = true;
            this.BoxNom.CheckedChanged += new System.EventHandler(this.BoxNom_CheckedChanged);
            // 
            // BoxDateBorn
            // 
            this.BoxDateBorn.AutoSize = true;
            this.BoxDateBorn.Location = new System.Drawing.Point(60, 129);
            this.BoxDateBorn.Name = "BoxDateBorn";
            this.BoxDateBorn.Size = new System.Drawing.Size(145, 20);
            this.BoxDateBorn.TabIndex = 2;
            this.BoxDateBorn.Text = "Date de Naissance";
            this.BoxDateBorn.UseVisualStyleBackColor = true;
            this.BoxDateBorn.CheckedChanged += new System.EventHandler(this.BoxDateBorn_CheckedChanged);
            // 
            // BoxTel
            // 
            this.BoxTel.AutoSize = true;
            this.BoxTel.Location = new System.Drawing.Point(60, 214);
            this.BoxTel.Name = "BoxTel";
            this.BoxTel.Size = new System.Drawing.Size(49, 20);
            this.BoxTel.TabIndex = 3;
            this.BoxTel.Text = "Tel";
            this.BoxTel.UseVisualStyleBackColor = true;
            this.BoxTel.CheckedChanged += new System.EventHandler(this.BoxTel_CheckedChanged);
            // 
            // BoxZoneBorn
            // 
            this.BoxZoneBorn.AutoSize = true;
            this.BoxZoneBorn.Location = new System.Drawing.Point(60, 171);
            this.BoxZoneBorn.Name = "BoxZoneBorn";
            this.BoxZoneBorn.Size = new System.Drawing.Size(138, 20);
            this.BoxZoneBorn.TabIndex = 4;
            this.BoxZoneBorn.Text = "Lieu de naissance";
            this.BoxZoneBorn.UseVisualStyleBackColor = true;
            this.BoxZoneBorn.CheckedChanged += new System.EventHandler(this.BoxZoneBorn_CheckedChanged);
            // 
            // ListeNom
            // 
            this.ListeNom.FormattingEnabled = true;
            this.ListeNom.ItemHeight = 16;
            this.ListeNom.Location = new System.Drawing.Point(63, 261);
            this.ListeNom.Name = "ListeNom";
            this.ListeNom.Size = new System.Drawing.Size(329, 148);
            this.ListeNom.TabIndex = 5;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(247, 40);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(204, 22);
            this.textBox1.TabIndex = 6;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(247, 85);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(204, 22);
            this.textBox2.TabIndex = 7;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(247, 129);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(204, 22);
            this.textBox3.TabIndex = 8;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(247, 171);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(204, 22);
            this.textBox4.TabIndex = 9;
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(247, 212);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(204, 22);
            this.textBox5.TabIndex = 10;
            // 
            // FormsAdd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.ListeNom);
            this.Controls.Add(this.BoxZoneBorn);
            this.Controls.Add(this.BoxTel);
            this.Controls.Add(this.BoxDateBorn);
            this.Controls.Add(this.BoxNom);
            this.Controls.Add(this.BoxPrenom);
            this.Name = "FormsAdd";
            this.Text = "FormsAdd";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox BoxPrenom;
        private System.Windows.Forms.CheckBox BoxNom;
        private System.Windows.Forms.CheckBox BoxDateBorn;
        private System.Windows.Forms.CheckBox BoxTel;
        private System.Windows.Forms.CheckBox BoxZoneBorn;
        private System.Windows.Forms.ListBox ListeNom;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox5;
    }
}