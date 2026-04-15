using System;

namespace UserSistemPenjualanDiecase
{
    partial class FormUser
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.txtNamaUser = new System.Windows.Forms.TextBox();
            this.txtEmailUser = new System.Windows.Forms.TextBox();
            this.txtHpUser = new System.Windows.Forms.TextBox();
            this.txtAlamatUser = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLanjutKeProduk = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnUbah = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nama Lengkap";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Alamat email";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(28, 151);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Nomor HP / WA";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(28, 203);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Alamat";
            // 
            // btnSimpan
            // 
            this.btnSimpan.Location = new System.Drawing.Point(617, 56);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(125, 23);
            this.btnSimpan.TabIndex = 4;
            this.btnSimpan.Text = "Simpan Data";
            this.btnSimpan.UseVisualStyleBackColor = true;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // txtNamaUser
            // 
            this.txtNamaUser.Location = new System.Drawing.Point(160, 60);
            this.txtNamaUser.Name = "txtNamaUser";
            this.txtNamaUser.Size = new System.Drawing.Size(194, 22);
            this.txtNamaUser.TabIndex = 6;
            // 
            // txtEmailUser
            // 
            this.txtEmailUser.Location = new System.Drawing.Point(160, 104);
            this.txtEmailUser.Name = "txtEmailUser";
            this.txtEmailUser.Size = new System.Drawing.Size(194, 22);
            this.txtEmailUser.TabIndex = 7;
            // 
            // txtHpUser
            // 
            this.txtHpUser.Location = new System.Drawing.Point(160, 145);
            this.txtHpUser.Name = "txtHpUser";
            this.txtHpUser.Size = new System.Drawing.Size(194, 22);
            this.txtHpUser.TabIndex = 8;
            // 
            // txtAlamatUser
            // 
            this.txtAlamatUser.Location = new System.Drawing.Point(160, 200);
            this.txtAlamatUser.Name = "txtAlamatUser";
            this.txtAlamatUser.Size = new System.Drawing.Size(194, 22);
            this.txtAlamatUser.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(28, 260);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 16);
            this.label5.TabIndex = 10;
            this.label5.Text = "Password";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(160, 257);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(194, 22);
            this.txtPassword.TabIndex = 11;
            // 
            // btnLanjutKeProduk
            // 
            this.btnLanjutKeProduk.Enabled = false;
            this.btnLanjutKeProduk.Location = new System.Drawing.Point(617, 151);
            this.btnLanjutKeProduk.Name = "btnLanjutKeProduk";
            this.btnLanjutKeProduk.Size = new System.Drawing.Size(125, 23);
            this.btnLanjutKeProduk.TabIndex = 12;
            this.btnLanjutKeProduk.Text = "Product";
            this.btnLanjutKeProduk.UseVisualStyleBackColor = true;
            this.btnLanjutKeProduk.Click += new System.EventHandler(this.btnLanjutKeProduk_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(617, 196);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(125, 23);
            this.btnLogin.TabIndex = 13;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // btnUbah
            // 
            this.btnUbah.Location = new System.Drawing.Point(617, 109);
            this.btnUbah.Name = "btnUbah";
            this.btnUbah.Size = new System.Drawing.Size(125, 23);
            this.btnUbah.TabIndex = 14;
            this.btnUbah.Text = "Ubah Data";
            this.btnUbah.UseVisualStyleBackColor = true;
            this.btnUbah.Click += new System.EventHandler(this.btnUbah_Click);
            // 
            // FormUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnUbah);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnLanjutKeProduk);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtAlamatUser);
            this.Controls.Add(this.txtHpUser);
            this.Controls.Add(this.txtEmailUser);
            this.Controls.Add(this.txtNamaUser);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FormUser";
            this.Text = "Form User";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.TextBox txtNamaUser;
        private System.Windows.Forms.TextBox txtEmailUser;
        private System.Windows.Forms.TextBox txtHpUser;
        private System.Windows.Forms.TextBox txtAlamatUser;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLanjutKeProduk;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnUbah;
    }
}
