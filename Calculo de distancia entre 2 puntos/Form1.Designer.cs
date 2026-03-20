namespace Calculo_de_distancia_entre_2_puntos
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
            this.calcular = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.x_1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.x_2 = new System.Windows.Forms.TextBox();
            this.y_1 = new System.Windows.Forms.TextBox();
            this.y_2 = new System.Windows.Forms.TextBox();
            this.resultado = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.butAlta = new System.Windows.Forms.Button();
            this.butBaja = new System.Windows.Forms.Button();
            this.butConsulta = new System.Windows.Forms.Button();
            this.butModificacion = new System.Windows.Forms.Button();
            this.butAceptar = new System.Windows.Forms.Button();
            this.butCancelar = new System.Windows.Forms.Button();
            this.butSalir = new System.Windows.Forms.Button();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // calcular
            // 
            this.calcular.Location = new System.Drawing.Point(498, 145);
            this.calcular.Name = "calcular";
            this.calcular.Size = new System.Drawing.Size(100, 32);
            this.calcular.TabIndex = 0;
            this.calcular.Text = "Calcular";
            this.calcular.UseVisualStyleBackColor = true;
            this.calcular.Click += new System.EventHandler(this.calcular_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(278, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Calculo de distancia";
            // 
            // x_1
            // 
            this.x_1.Location = new System.Drawing.Point(249, 62);
            this.x_1.Name = "x_1";
            this.x_1.Size = new System.Drawing.Size(100, 20);
            this.x_1.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(195, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(18, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "x1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(195, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(18, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "x2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(408, 65);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(18, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "y1";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(408, 110);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(18, 13);
            this.label5.TabIndex = 6;
            this.label5.Text = "y2";
            // 
            // x_2
            // 
            this.x_2.Location = new System.Drawing.Point(249, 110);
            this.x_2.Name = "x_2";
            this.x_2.Size = new System.Drawing.Size(100, 20);
            this.x_2.TabIndex = 7;
            // 
            // y_1
            // 
            this.y_1.Location = new System.Drawing.Point(459, 62);
            this.y_1.Name = "y_1";
            this.y_1.Size = new System.Drawing.Size(100, 20);
            this.y_1.TabIndex = 8;
            // 
            // y_2
            // 
            this.y_2.Location = new System.Drawing.Point(459, 110);
            this.y_2.Name = "y_2";
            this.y_2.Size = new System.Drawing.Size(100, 20);
            this.y_2.TabIndex = 9;
            // 
            // resultado
            // 
            this.resultado.Location = new System.Drawing.Point(267, 157);
            this.resultado.Name = "resultado";
            this.resultado.Size = new System.Drawing.Size(208, 20);
            this.resultado.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(246, 160);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(15, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "D";
            // 
            // butAlta
            // 
            this.butAlta.Location = new System.Drawing.Point(94, 247);
            this.butAlta.Name = "butAlta";
            this.butAlta.Size = new System.Drawing.Size(100, 32);
            this.butAlta.TabIndex = 12;
            this.butAlta.Text = "Alta";
            this.butAlta.UseVisualStyleBackColor = true;
            this.butAlta.Click += new System.EventHandler(this.butAlta_Click);
            // 
            // butBaja
            // 
            this.butBaja.Location = new System.Drawing.Point(213, 247);
            this.butBaja.Name = "butBaja";
            this.butBaja.Size = new System.Drawing.Size(100, 32);
            this.butBaja.TabIndex = 13;
            this.butBaja.Text = "Baja";
            this.butBaja.UseVisualStyleBackColor = true;
            this.butBaja.Click += new System.EventHandler(this.butBaja_Click);
            // 
            // butConsulta
            // 
            this.butConsulta.Location = new System.Drawing.Point(329, 247);
            this.butConsulta.Name = "butConsulta";
            this.butConsulta.Size = new System.Drawing.Size(100, 32);
            this.butConsulta.TabIndex = 14;
            this.butConsulta.Text = "Consulta";
            this.butConsulta.UseVisualStyleBackColor = true;
            this.butConsulta.Click += new System.EventHandler(this.butConsulta_Click);
            // 
            // butModificacion
            // 
            this.butModificacion.Location = new System.Drawing.Point(452, 247);
            this.butModificacion.Name = "butModificacion";
            this.butModificacion.Size = new System.Drawing.Size(100, 32);
            this.butModificacion.TabIndex = 15;
            this.butModificacion.Text = "Modificar";
            this.butModificacion.UseVisualStyleBackColor = true;
            this.butModificacion.Click += new System.EventHandler(this.butModificacion_Click);
            // 
            // butAceptar
            // 
            this.butAceptar.Location = new System.Drawing.Point(157, 304);
            this.butAceptar.Name = "butAceptar";
            this.butAceptar.Size = new System.Drawing.Size(100, 32);
            this.butAceptar.TabIndex = 16;
            this.butAceptar.Text = "Aceptar";
            this.butAceptar.UseVisualStyleBackColor = true;
            this.butAceptar.Click += new System.EventHandler(this.butAceptar_Click);
            // 
            // butCancelar
            // 
            this.butCancelar.Location = new System.Drawing.Point(375, 304);
            this.butCancelar.Name = "butCancelar";
            this.butCancelar.Size = new System.Drawing.Size(100, 32);
            this.butCancelar.TabIndex = 17;
            this.butCancelar.Text = "Cancelar";
            this.butCancelar.UseVisualStyleBackColor = true;
            this.butCancelar.Click += new System.EventHandler(this.butCancelar_Click);
            // 
            // butSalir
            // 
            this.butSalir.Location = new System.Drawing.Point(281, 362);
            this.butSalir.Name = "butSalir";
            this.butSalir.Size = new System.Drawing.Size(100, 32);
            this.butSalir.TabIndex = 18;
            this.butSalir.Text = "Salir";
            this.butSalir.UseVisualStyleBackColor = true;
            this.butSalir.Click += new System.EventHandler(this.butSalir_Click);
            // 
            // txtCodigo
            // 
            this.txtCodigo.Location = new System.Drawing.Point(74, 85);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(100, 20);
            this.txtCodigo.TabIndex = 19;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(28, 88);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(30, 13);
            this.label7.TabIndex = 20;
            this.label7.Text = "COD";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(625, 450);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.butSalir);
            this.Controls.Add(this.butCancelar);
            this.Controls.Add(this.butAceptar);
            this.Controls.Add(this.butModificacion);
            this.Controls.Add(this.butConsulta);
            this.Controls.Add(this.butBaja);
            this.Controls.Add(this.butAlta);
            this.Controls.Add(this.resultado);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.y_2);
            this.Controls.Add(this.y_1);
            this.Controls.Add(this.x_2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.x_1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.calcular);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button calcular;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox x_1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox x_2;
        private System.Windows.Forms.TextBox y_1;
        private System.Windows.Forms.TextBox y_2;
        private System.Windows.Forms.TextBox resultado;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button butAlta;
        private System.Windows.Forms.Button butBaja;
        private System.Windows.Forms.Button butConsulta;
        private System.Windows.Forms.Button butModificacion;
        private System.Windows.Forms.Button butAceptar;
        private System.Windows.Forms.Button butCancelar;
        private System.Windows.Forms.Button butSalir;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label label7;
    }
}

