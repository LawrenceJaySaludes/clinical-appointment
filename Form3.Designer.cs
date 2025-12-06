namespace group3
{
    partial class doctors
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
            this.label5 = new System.Windows.Forms.Label();
            this.back2 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.clearD = new System.Windows.Forms.Button();
            this.deleteD = new System.Windows.Forms.Button();
            this.updateD = new System.Windows.Forms.Button();
            this.addD = new System.Windows.Forms.Button();
            this.specialization = new System.Windows.Forms.TextBox();
            this.doctorcontact = new System.Windows.Forms.TextBox();
            this.doctorname = new System.Windows.Forms.TextBox();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Verdana", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(200, 54);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(331, 49);
            this.label5.TabIndex = 15;
            this.label5.Text = "Doctors Form";
            // 
            // back2
            // 
            this.back2.BackColor = System.Drawing.Color.Salmon;
            this.back2.Location = new System.Drawing.Point(1012, 68);
            this.back2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.back2.Name = "back2";
            this.back2.Size = new System.Drawing.Size(112, 35);
            this.back2.TabIndex = 29;
            this.back2.Text = "Back";
            this.back2.UseVisualStyleBackColor = false;
            this.back2.Click += new System.EventHandler(this.back2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(76, 295);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(154, 24);
            this.label3.TabIndex = 27;
            this.label3.Text = "Contact Number";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(374, 189);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(129, 24);
            this.label2.TabIndex = 26;
            this.label2.Text = "Specialization";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(76, 189);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(126, 24);
            this.label6.TabIndex = 25;
            this.label6.Text = "Doctor Name";
            // 
            // clearD
            // 
            this.clearD.BackColor = System.Drawing.Color.LightSkyBlue;
            this.clearD.Location = new System.Drawing.Point(681, 286);
            this.clearD.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.clearD.Name = "clearD";
            this.clearD.Size = new System.Drawing.Size(112, 35);
            this.clearD.TabIndex = 24;
            this.clearD.Text = "Clear";
            this.clearD.UseVisualStyleBackColor = false;
            this.clearD.Click += new System.EventHandler(this.clearD_Click);
            // 
            // deleteD
            // 
            this.deleteD.BackColor = System.Drawing.Color.LightSkyBlue;
            this.deleteD.Location = new System.Drawing.Point(681, 606);
            this.deleteD.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.deleteD.Name = "deleteD";
            this.deleteD.Size = new System.Drawing.Size(112, 35);
            this.deleteD.TabIndex = 23;
            this.deleteD.Text = "Delete";
            this.deleteD.UseVisualStyleBackColor = false;
            this.deleteD.Click += new System.EventHandler(this.deleteD_Click);
            // 
            // updateD
            // 
            this.updateD.BackColor = System.Drawing.Color.LightSkyBlue;
            this.updateD.Location = new System.Drawing.Point(81, 606);
            this.updateD.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.updateD.Name = "updateD";
            this.updateD.Size = new System.Drawing.Size(112, 35);
            this.updateD.TabIndex = 22;
            this.updateD.Text = "Update";
            this.updateD.UseVisualStyleBackColor = false;
            this.updateD.Click += new System.EventHandler(this.updateD_Click);
            // 
            // addD
            // 
            this.addD.BackColor = System.Drawing.Color.LightSkyBlue;
            this.addD.Location = new System.Drawing.Point(512, 282);
            this.addD.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.addD.Name = "addD";
            this.addD.Size = new System.Drawing.Size(114, 43);
            this.addD.TabIndex = 21;
            this.addD.Text = "Add";
            this.addD.UseVisualStyleBackColor = false;
            this.addD.Click += new System.EventHandler(this.addD_Click);
            // 
            // specialization
            // 
            this.specialization.Location = new System.Drawing.Point(378, 154);
            this.specialization.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.specialization.Name = "specialization";
            this.specialization.Size = new System.Drawing.Size(235, 26);
            this.specialization.TabIndex = 20;
            this.specialization.TextChanged += new System.EventHandler(this.specialization_TextChanged);
            // 
            // doctorcontact
            // 
            this.doctorcontact.Location = new System.Drawing.Point(81, 260);
            this.doctorcontact.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.doctorcontact.Name = "doctorcontact";
            this.doctorcontact.Size = new System.Drawing.Size(235, 26);
            this.doctorcontact.TabIndex = 19;
            this.doctorcontact.TextChanged += new System.EventHandler(this.doctorcontact_TextChanged);
            // 
            // doctorname
            // 
            this.doctorname.Location = new System.Drawing.Point(81, 154);
            this.doctorname.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.doctorname.Name = "doctorname";
            this.doctorname.Size = new System.Drawing.Size(235, 26);
            this.doctorname.TabIndex = 17;
            this.doctorname.TextChanged += new System.EventHandler(this.doctorname_TextChanged);
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(81, 378);
            this.dataGridView2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 62;
            this.dataGridView2.Size = new System.Drawing.Size(712, 202);
            this.dataGridView2.TabIndex = 16;
            this.dataGridView2.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // doctors
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.back2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.clearD);
            this.Controls.Add(this.deleteD);
            this.Controls.Add(this.updateD);
            this.Controls.Add(this.addD);
            this.Controls.Add(this.specialization);
            this.Controls.Add(this.doctorcontact);
            this.Controls.Add(this.doctorname);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.label5);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "doctors";
            this.Text = "doctors";
            this.Load += new System.EventHandler(this.doctors_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button back2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button clearD;
        private System.Windows.Forms.Button deleteD;
        private System.Windows.Forms.Button updateD;
        private System.Windows.Forms.Button addD;
        private System.Windows.Forms.TextBox specialization;
        private System.Windows.Forms.TextBox doctorcontact;
        private System.Windows.Forms.TextBox doctorname;
        private System.Windows.Forms.DataGridView dataGridView2;
    }
}