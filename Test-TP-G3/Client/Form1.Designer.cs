namespace Client
{
    partial class Form1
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
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.dgvAdherents = new System.Windows.Forms.DataGridView();
            this.btnRechercher = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.txtDesignation = new System.Windows.Forms.TextBox();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.txtAdresse = new System.Windows.Forms.TextBox();
            this.txtDate = new System.Windows.Forms.TextBox();
            this.textBox10 = new System.Windows.Forms.TextBox();
            this.txtNb = new System.Windows.Forms.TextBox();
            this.btnXML = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdherents)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbType
            // 
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Location = new System.Drawing.Point(174, 37);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(121, 28);
            this.cmbType.TabIndex = 0;
            // 
            // dgvAdherents
            // 
            this.dgvAdherents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdherents.Location = new System.Drawing.Point(26, 301);
            this.dgvAdherents.Name = "dgvAdherents";
            this.dgvAdherents.RowHeadersWidth = 62;
            this.dgvAdherents.RowTemplate.Height = 28;
            this.dgvAdherents.Size = new System.Drawing.Size(891, 515);
            this.dgvAdherents.TabIndex = 1;
            // 
            // btnRechercher
            // 
            this.btnRechercher.Location = new System.Drawing.Point(544, 27);
            this.btnRechercher.Name = "btnRechercher";
            this.btnRechercher.Size = new System.Drawing.Size(119, 47);
            this.btnRechercher.TabIndex = 2;
            this.btnRechercher.Text = "Rechercher";
            this.btnRechercher.UseVisualStyleBackColor = true;
            this.btnRechercher.Click += new System.EventHandler(this.btnRechercher_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(13, 37);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(137, 26);
            this.textBox1.TabIndex = 3;
            this.textBox1.Text = "Type agence";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(13, 133);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(116, 26);
            this.textBox2.TabIndex = 4;
            this.textBox2.Text = "Code agence";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(13, 195);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(116, 26);
            this.textBox3.TabIndex = 5;
            this.textBox3.Text = "Adresse";
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(310, 133);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(116, 26);
            this.textBox4.TabIndex = 6;
            this.textBox4.Text = "Designation";
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(310, 195);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(133, 26);
            this.textBox5.TabIndex = 7;
            this.textBox5.Text = "Date de creation";
            // 
            // txtDesignation
            // 
            this.txtDesignation.Location = new System.Drawing.Point(470, 133);
            this.txtDesignation.Name = "txtDesignation";
            this.txtDesignation.Size = new System.Drawing.Size(116, 26);
            this.txtDesignation.TabIndex = 8;
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(135, 133);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(116, 26);
            this.txtCode.TabIndex = 9;
            // 
            // txtAdresse
            // 
            this.txtAdresse.Location = new System.Drawing.Point(135, 195);
            this.txtAdresse.Name = "txtAdresse";
            this.txtAdresse.Size = new System.Drawing.Size(116, 26);
            this.txtAdresse.TabIndex = 10;
            // 
            // txtDate
            // 
            this.txtDate.Location = new System.Drawing.Point(470, 195);
            this.txtDate.Name = "txtDate";
            this.txtDate.Size = new System.Drawing.Size(116, 26);
            this.txtDate.TabIndex = 11;
            // 
            // textBox10
            // 
            this.textBox10.Location = new System.Drawing.Point(621, 133);
            this.textBox10.Name = "textBox10";
            this.textBox10.Size = new System.Drawing.Size(141, 26);
            this.textBox10.TabIndex = 12;
            this.textBox10.Text = "Nombre cotisants";
            // 
            // txtNb
            // 
            this.txtNb.Location = new System.Drawing.Point(783, 133);
            this.txtNb.Name = "txtNb";
            this.txtNb.Size = new System.Drawing.Size(116, 26);
            this.txtNb.TabIndex = 13;
            // 
            // btnXML
            // 
            this.btnXML.Location = new System.Drawing.Point(954, 68);
            this.btnXML.Name = "btnXML";
            this.btnXML.Size = new System.Drawing.Size(119, 47);
            this.btnXML.TabIndex = 14;
            this.btnXML.Text = "XML";
            this.btnXML.UseVisualStyleBackColor = true;
            this.btnXML.Click += new System.EventHandler(this.btnXML_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1080, 828);
            this.Controls.Add(this.btnXML);
            this.Controls.Add(this.txtNb);
            this.Controls.Add(this.textBox10);
            this.Controls.Add(this.txtDate);
            this.Controls.Add(this.txtAdresse);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.txtDesignation);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.btnRechercher);
            this.Controls.Add(this.dgvAdherents);
            this.Controls.Add(this.cmbType);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdherents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.DataGridView dgvAdherents;
        private System.Windows.Forms.Button btnRechercher;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.TextBox txtDesignation;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.TextBox txtAdresse;
        private System.Windows.Forms.TextBox txtDate;
        private System.Windows.Forms.TextBox textBox10;
        private System.Windows.Forms.TextBox txtNb;
        private System.Windows.Forms.Button btnXML;
    }
}

