namespace thuoc_nong_duoc
{
    partial class Form3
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
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnthoat = new System.Windows.Forms.Button();
            this.btnin = new System.Windows.Forms.Button();
            this.txtma = new System.Windows.Forms.TextBox();
            this.dtpngaylap = new System.Windows.Forms.DateTimePicker();
            this.txttenthuoc = new System.Windows.Forms.TextBox();
            this.txtsoluong = new System.Windows.Forms.TextBox();
            this.txtgiatien = new System.Windows.Forms.TextBox();
            this.txttongtien = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(133, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(226, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "HÓA ĐƠN BÁN THUỐC";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.Location = new System.Drawing.Point(44, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "Mã hóa đơn:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.Location = new System.Drawing.Point(66, 117);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 23);
            this.label3.TabIndex = 2;
            this.label3.Text = "Ngày lặp:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(32, 177);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(93, 22);
            this.label4.TabIndex = 3;
            this.label4.Text = "Tên thuốc:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(189, 177);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(88, 22);
            this.label5.TabIndex = 4;
            this.label5.Text = "Số lượng:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(299, 177);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 22);
            this.label6.TabIndex = 5;
            this.label6.Text = "Giá tiền:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label7.Location = new System.Drawing.Point(200, 479);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 23);
            this.label7.TabIndex = 6;
            this.label7.Text = "Tổng tiền:";
            // 
            // btnthoat
            // 
            this.btnthoat.BackColor = System.Drawing.Color.Red;
            this.btnthoat.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnthoat.Location = new System.Drawing.Point(228, 542);
            this.btnthoat.Name = "btnthoat";
            this.btnthoat.Size = new System.Drawing.Size(97, 54);
            this.btnthoat.TabIndex = 7;
            this.btnthoat.Text = "Thoát";
            this.btnthoat.UseVisualStyleBackColor = false;
            this.btnthoat.Click += new System.EventHandler(this.btnthoat_Click);
            // 
            // btnin
            // 
            this.btnin.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnin.Location = new System.Drawing.Point(331, 542);
            this.btnin.Name = "btnin";
            this.btnin.Size = new System.Drawing.Size(102, 54);
            this.btnin.TabIndex = 8;
            this.btnin.Text = "In ";
            this.btnin.UseVisualStyleBackColor = false;
            this.btnin.Click += new System.EventHandler(this.btnin_Click);
            // 
            // txtma
            // 
            this.txtma.Location = new System.Drawing.Point(160, 65);
            this.txtma.Name = "txtma";
            this.txtma.Size = new System.Drawing.Size(199, 30);
            this.txtma.TabIndex = 9;
            // 
            // dtpngaylap
            // 
            this.dtpngaylap.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpngaylap.Location = new System.Drawing.Point(159, 111);
            this.dtpngaylap.Name = "dtpngaylap";
            this.dtpngaylap.Size = new System.Drawing.Size(200, 30);
            this.dtpngaylap.TabIndex = 10;
            // 
            // txttenthuoc
            // 
            this.txttenthuoc.BackColor = System.Drawing.SystemColors.MenuBar;
            this.txttenthuoc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txttenthuoc.Location = new System.Drawing.Point(36, 202);
            this.txttenthuoc.Multiline = true;
            this.txttenthuoc.Name = "txttenthuoc";
            this.txttenthuoc.Size = new System.Drawing.Size(152, 232);
            this.txttenthuoc.TabIndex = 11;
            // 
            // txtsoluong
            // 
            this.txtsoluong.BackColor = System.Drawing.SystemColors.MenuBar;
            this.txtsoluong.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtsoluong.Location = new System.Drawing.Point(217, 202);
            this.txtsoluong.Multiline = true;
            this.txtsoluong.Name = "txtsoluong";
            this.txtsoluong.Size = new System.Drawing.Size(48, 232);
            this.txtsoluong.TabIndex = 12;
            // 
            // txtgiatien
            // 
            this.txtgiatien.BackColor = System.Drawing.SystemColors.MenuBar;
            this.txtgiatien.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtgiatien.Location = new System.Drawing.Point(303, 202);
            this.txtgiatien.Multiline = true;
            this.txtgiatien.Name = "txtgiatien";
            this.txtgiatien.Size = new System.Drawing.Size(130, 232);
            this.txtgiatien.TabIndex = 13;
            // 
            // txttongtien
            // 
            this.txttongtien.Location = new System.Drawing.Point(303, 472);
            this.txttongtien.Name = "txttongtien";
            this.txttongtien.Size = new System.Drawing.Size(130, 30);
            this.txttongtien.TabIndex = 14;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(471, 608);
            this.Controls.Add(this.txttongtien);
            this.Controls.Add(this.txtgiatien);
            this.Controls.Add(this.txtsoluong);
            this.Controls.Add(this.txttenthuoc);
            this.Controls.Add(this.dtpngaylap);
            this.Controls.Add(this.txtma);
            this.Controls.Add(this.btnin);
            this.Controls.Add(this.btnthoat);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form3";
            this.Text = "Quản lý thuốc nông dược";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnthoat;
        private System.Windows.Forms.Button btnin;
        private System.Windows.Forms.TextBox txtma;
        private System.Windows.Forms.DateTimePicker dtpngaylap;
        private System.Windows.Forms.TextBox txttenthuoc;
        private System.Windows.Forms.TextBox txtsoluong;
        private System.Windows.Forms.TextBox txtgiatien;
        private System.Windows.Forms.TextBox txttongtien;
    }
}