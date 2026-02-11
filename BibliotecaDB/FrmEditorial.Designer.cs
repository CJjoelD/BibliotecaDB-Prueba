namespace BibliotecaDB
{
    partial class FrmEditorial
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
            this.txtNombreEditorial = new System.Windows.Forms.TextBox();
            this.txtPaisEditorial = new System.Windows.Forms.TextBox();
            this.txtDireccionEditorial = new System.Windows.Forms.TextBox();
            this.txtTelefonoEditorial = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtNombreEditorial
            // 
            this.txtNombreEditorial.Location = new System.Drawing.Point(327, 50);
            this.txtNombreEditorial.Name = "txtNombreEditorial";
            this.txtNombreEditorial.Size = new System.Drawing.Size(100, 22);
            this.txtNombreEditorial.TabIndex = 0;
            // 
            // txtPaisEditorial
            // 
            this.txtPaisEditorial.Location = new System.Drawing.Point(327, 107);
            this.txtPaisEditorial.Name = "txtPaisEditorial";
            this.txtPaisEditorial.Size = new System.Drawing.Size(100, 22);
            this.txtPaisEditorial.TabIndex = 1;
            // 
            // txtDireccionEditorial
            // 
            this.txtDireccionEditorial.Location = new System.Drawing.Point(327, 156);
            this.txtDireccionEditorial.Name = "txtDireccionEditorial";
            this.txtDireccionEditorial.Size = new System.Drawing.Size(100, 22);
            this.txtDireccionEditorial.TabIndex = 2;
            // 
            // txtTelefonoEditorial
            // 
            this.txtTelefonoEditorial.Location = new System.Drawing.Point(327, 201);
            this.txtTelefonoEditorial.Name = "txtTelefonoEditorial";
            this.txtTelefonoEditorial.Size = new System.Drawing.Size(100, 22);
            this.txtTelefonoEditorial.TabIndex = 3;
            // 
            // btnGuardar_Click
            // 
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnGuardar.Location = new System.Drawing.Point(264, 267);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(223, 62);
            this.btnGuardar.TabIndex = 4;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click_1);


            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(191, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Nombre";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(204, 107);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(34, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Pais";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(191, 156);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Direccion";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(191, 204);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Telefono";
            // 
            // FrmEditorial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(579, 347);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtTelefonoEditorial);
            this.Controls.Add(this.txtDireccionEditorial);
            this.Controls.Add(this.txtPaisEditorial);
            this.Controls.Add(this.txtNombreEditorial);
            this.Name = "FrmEditorial";
            this.Text = "FrmEditorial";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNombreEditorial;
        private System.Windows.Forms.TextBox txtPaisEditorial;
        private System.Windows.Forms.TextBox txtDireccionEditorial;
        private System.Windows.Forms.TextBox txtTelefonoEditorial;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}