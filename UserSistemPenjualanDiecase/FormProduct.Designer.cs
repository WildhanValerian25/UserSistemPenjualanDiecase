using System;

namespace UserSistemPenjualanDiecase
{
    partial class FormProduct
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
            this.txtCari = new System.Windows.Forms.TextBox();
            this.dgvKatalog = new System.Windows.Forms.DataGridView();
            this.lblJudul = new System.Windows.Forms.Label();
            this.btnCariProduct = new System.Windows.Forms.Button();
            this.btnPesanSelected = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKatalog)).BeginInit();
            this.SuspendLayout();
            // 
            // txtCari
            // 
            this.txtCari.Location = new System.Drawing.Point(79, 75);
            this.txtCari.Name = "txtCari";
            this.txtCari.Size = new System.Drawing.Size(330, 22);
            this.txtCari.TabIndex = 0;
            // 
            // dgvKatalog
            // 
            this.dgvKatalog.AllowUserToResizeRows = false;
            this.dgvKatalog.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKatalog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKatalog.Location = new System.Drawing.Point(79, 203);
            this.dgvKatalog.Name = "dgvKatalog";
            this.dgvKatalog.ReadOnly = true;
            this.dgvKatalog.RowHeadersWidth = 51;
            this.dgvKatalog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKatalog.Size = new System.Drawing.Size(625, 150);
            this.dgvKatalog.TabIndex = 1;
            this.dgvKatalog.Visible = false;
            // 
            // lblJudul
            // 
            this.lblJudul.AutoSize = true;
            this.lblJudul.Location = new System.Drawing.Point(307, 9);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(130, 16);
            this.lblJudul.TabIndex = 2;
            this.lblJudul.Text = "KATALOG DIECAST";
            // 
            // btnCariProduct
            // 
            this.btnCariProduct.Location = new System.Drawing.Point(415, 75);
            this.btnCariProduct.Name = "btnCariProduct";
            this.btnCariProduct.Size = new System.Drawing.Size(173, 23);
            this.btnCariProduct.TabIndex = 1;
            this.btnCariProduct.Text = "Cari Product";
            this.btnCariProduct.Click += new System.EventHandler(this.btnCariProduct_Click);
            // 
            // btnPesanSelected
            // 
            this.btnPesanSelected.Location = new System.Drawing.Point(415, 127);
            this.btnPesanSelected.Name = "btnPesanSelected";
            this.btnPesanSelected.Size = new System.Drawing.Size(173, 23);
            this.btnPesanSelected.TabIndex = 0;
            this.btnPesanSelected.Text = "Pesan";
            this.btnPesanSelected.Click += new System.EventHandler(this.btnPesan_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(667, 399);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(92, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "Log Out";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // FormProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnPesanSelected);
            this.Controls.Add(this.btnCariProduct);
            this.Controls.Add(this.lblJudul);
            this.Controls.Add(this.dgvKatalog);
            this.Controls.Add(this.txtCari);
            this.Name = "FormProduct";
            this.Text = "FormProduct";
            this.Load += new System.EventHandler(this.FormProduct_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKatalog)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtCari;
        private System.Windows.Forms.DataGridView dgvKatalog;
        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Button btnCariProduct;
        private System.Windows.Forms.Button btnPesanSelected;
        private System.Windows.Forms.Button button1;
    }
}