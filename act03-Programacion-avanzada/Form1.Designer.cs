namespace act03_Programacion_avanzada
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblcel = new System.Windows.Forms.Label();
            this.lblfaharenheit = new System.Windows.Forms.Label();
            this.lblkelvin = new System.Windows.Forms.Label();
            this.txtcel = new System.Windows.Forms.TextBox();
            this.txtfaren = new System.Windows.Forms.TextBox();
            this.txtkelvin = new System.Windows.Forms.TextBox();
            this.lbltemp = new System.Windows.Forms.Label();
            this.btncalcular = new System.Windows.Forms.Button();
            this.btnlimpiar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblcel
            // 
            this.lblcel.AutoSize = true;
            this.lblcel.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcel.Location = new System.Drawing.Point(109, 91);
            this.lblcel.Name = "lblcel";
            this.lblcel.Size = new System.Drawing.Size(55, 17);
            this.lblcel.TabIndex = 0;
            this.lblcel.Text = "Celsius:";
            // 
            // lblfaharenheit
            // 
            this.lblfaharenheit.AutoSize = true;
            this.lblfaharenheit.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfaharenheit.Location = new System.Drawing.Point(109, 137);
            this.lblfaharenheit.Name = "lblfaharenheit";
            this.lblfaharenheit.Size = new System.Drawing.Size(78, 17);
            this.lblfaharenheit.TabIndex = 1;
            this.lblfaharenheit.Text = "Fahrenheit:";
            // 
            // lblkelvin
            // 
            this.lblkelvin.AutoSize = true;
            this.lblkelvin.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblkelvin.Location = new System.Drawing.Point(109, 180);
            this.lblkelvin.Name = "lblkelvin";
            this.lblkelvin.Size = new System.Drawing.Size(50, 17);
            this.lblkelvin.TabIndex = 2;
            this.lblkelvin.Text = "Kelvin:";
            // 
            // txtcel
            // 
            this.txtcel.Location = new System.Drawing.Point(195, 85);
            this.txtcel.Name = "txtcel";
            this.txtcel.Size = new System.Drawing.Size(116, 22);
            this.txtcel.TabIndex = 3;
            // 
            // txtfaren
            // 
            this.txtfaren.Location = new System.Drawing.Point(195, 131);
            this.txtfaren.Name = "txtfaren";
            this.txtfaren.Size = new System.Drawing.Size(116, 22);
            this.txtfaren.TabIndex = 4;
            // 
            // txtkelvin
            // 
            this.txtkelvin.Location = new System.Drawing.Point(195, 177);
            this.txtkelvin.Name = "txtkelvin";
            this.txtkelvin.Size = new System.Drawing.Size(116, 22);
            this.txtkelvin.TabIndex = 5;
            // 
            // lbltemp
            // 
            this.lbltemp.AutoSize = true;
            this.lbltemp.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltemp.Location = new System.Drawing.Point(163, 9);
            this.lbltemp.Name = "lbltemp";
            this.lbltemp.Size = new System.Drawing.Size(165, 31);
            this.lbltemp.TabIndex = 6;
            this.lbltemp.Text = "Temperaturas ";
            // 
            // btncalcular
            // 
            this.btncalcular.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncalcular.Location = new System.Drawing.Point(112, 229);
            this.btncalcular.Name = "btncalcular";
            this.btncalcular.Size = new System.Drawing.Size(97, 34);
            this.btncalcular.TabIndex = 7;
            this.btncalcular.Text = "Calcular";
            this.btncalcular.UseVisualStyleBackColor = true;
            // 
            // btnlimpiar
            // 
            this.btnlimpiar.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlimpiar.Location = new System.Drawing.Point(219, 229);
            this.btnlimpiar.Name = "btnlimpiar";
            this.btnlimpiar.Size = new System.Drawing.Size(92, 34);
            this.btnlimpiar.TabIndex = 8;
            this.btnlimpiar.Text = "Limpiar";
            this.btnlimpiar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(512, 450);
            this.Controls.Add(this.btnlimpiar);
            this.Controls.Add(this.btncalcular);
            this.Controls.Add(this.lbltemp);
            this.Controls.Add(this.txtkelvin);
            this.Controls.Add(this.txtfaren);
            this.Controls.Add(this.txtcel);
            this.Controls.Add(this.lblkelvin);
            this.Controls.Add(this.lblfaharenheit);
            this.Controls.Add(this.lblcel);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblcel;
        private System.Windows.Forms.Label lblfaharenheit;
        private System.Windows.Forms.Label lblkelvin;
        private System.Windows.Forms.TextBox txtcel;
        private System.Windows.Forms.TextBox txtfaren;
        private System.Windows.Forms.TextBox txtkelvin;
        private System.Windows.Forms.Label lbltemp;
        private System.Windows.Forms.Button btncalcular;
        private System.Windows.Forms.Button btnlimpiar;
    }
}

