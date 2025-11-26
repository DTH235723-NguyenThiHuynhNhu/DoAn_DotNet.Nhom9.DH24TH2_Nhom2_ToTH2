namespace thuoc_nong_duoc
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtnhap = new System.Windows.Forms.TextBox();
            this.txtmatkhau = new System.Windows.Forms.TextBox();
            this.chknho = new System.Windows.Forms.CheckBox();
            this.btnxoa = new System.Windows.Forms.Button();
            this.cbochon = new System.Windows.Forms.ComboBox();
            this.btndangnhap = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(293, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(538, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "CỬA HÀNG THUỐC NÔNG DƯỢC";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.Location = new System.Drawing.Point(263, 126);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tên đăng nhập";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.Location = new System.Drawing.Point(296, 192);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 23);
            this.label3.TabIndex = 2;
            this.label3.Text = "Mật khẩu";
            // 
            // txtnhap
            // 
            this.txtnhap.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtnhap.Location = new System.Drawing.Point(401, 118);
            this.txtnhap.Name = "txtnhap";
            this.txtnhap.Size = new System.Drawing.Size(388, 30);
            this.txtnhap.TabIndex = 3;
            // 
            // txtmatkhau
            // 
            this.txtmatkhau.Location = new System.Drawing.Point(401, 184);
            this.txtmatkhau.Name = "txtmatkhau";
            this.txtmatkhau.Size = new System.Drawing.Size(388, 30);
            this.txtmatkhau.TabIndex = 4;
            // 
            // chknho
            // 
            this.chknho.AutoSize = true;
            this.chknho.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.chknho.Location = new System.Drawing.Point(300, 230);
            this.chknho.Name = "chknho";
            this.chknho.Size = new System.Drawing.Size(99, 27);
            this.chknho.TabIndex = 5;
            this.chknho.Text = "Ghi nhớ";
            this.chknho.UseVisualStyleBackColor = true;
            // 
            // btnxoa
            // 
            this.btnxoa.BackColor = System.Drawing.Color.Red;
            this.btnxoa.Location = new System.Drawing.Point(680, 277);
            this.btnxoa.Name = "btnxoa";
            this.btnxoa.Size = new System.Drawing.Size(109, 34);
            this.btnxoa.TabIndex = 7;
            this.btnxoa.Text = "Xóa";
            this.btnxoa.UseVisualStyleBackColor = false;
            this.btnxoa.Click += new System.EventHandler(this.btnxoa_Click);
            // 
            // cbochon
            // 
            this.cbochon.BackColor = System.Drawing.SystemColors.ControlLight;
            this.cbochon.FormattingEnabled = true;
            this.cbochon.Location = new System.Drawing.Point(415, 277);
            this.cbochon.Name = "cbochon";
            this.cbochon.Size = new System.Drawing.Size(121, 30);
            this.cbochon.TabIndex = 9;
            this.cbochon.Text = "Chọn mục";
            // 
            // btndangnhap
            // 
            this.btndangnhap.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btndangnhap.Location = new System.Drawing.Point(300, 275);
            this.btndangnhap.Name = "btndangnhap";
            this.btndangnhap.Size = new System.Drawing.Size(109, 32);
            this.btndangnhap.TabIndex = 10;
            this.btndangnhap.Text = "Đăng nhập";
            this.btndangnhap.UseVisualStyleBackColor = false;
            this.btndangnhap.Click += new System.EventHandler(this.btndangnhap_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1087, 532);
            this.Controls.Add(this.btndangnhap);
            this.Controls.Add(this.cbochon);
            this.Controls.Add(this.btnxoa);
            this.Controls.Add(this.chknho);
            this.Controls.Add(this.txtmatkhau);
            this.Controls.Add(this.txtnhap);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Quản lý thuốc nông dược";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtnhap;
        private System.Windows.Forms.TextBox txtmatkhau;
        private System.Windows.Forms.CheckBox chknho;
        private System.Windows.Forms.Button btnxoa;
        private System.Windows.Forms.ComboBox cbochon;
        private System.Windows.Forms.Button btndangnhap;
    }
}

