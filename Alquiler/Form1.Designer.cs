namespace Alquiler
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.buttonIngresar_1 = new System.Windows.Forms.Button();
            this.textBoxApellido = new System.Windows.Forms.TextBox();
            this.textBoxNombre = new System.Windows.Forms.TextBox();
            this.numericUpDownDPI_1 = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.numericUpDownNo_casa = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownDPI_2 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownCuota = new System.Windows.Forms.NumericUpDown();
            this.buttonGuardar = new System.Windows.Forms.Button();
            this.dataGridViewRecibo = new System.Windows.Forms.DataGridView();
            this.buttonRecibo_1 = new System.Windows.Forms.Button();
            this.button_orden1 = new System.Windows.Forms.Button();
            this.button_CuotasAltas = new System.Windows.Forms.Button();
            this.button_cuotasBajas = new System.Windows.Forms.Button();
            this.button_recibo2 = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDPI_1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownNo_casa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDPI_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCuota)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRecibo)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(13, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(818, 649);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.buttonIngresar_1);
            this.tabPage1.Controls.Add(this.textBoxApellido);
            this.tabPage1.Controls.Add(this.textBoxNombre);
            this.tabPage1.Controls.Add(this.numericUpDownDPI_1);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(810, 620);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Datos de propietarios";
            this.tabPage1.UseVisualStyleBackColor = true;
            this.tabPage1.UseWaitCursor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.buttonGuardar);
            this.tabPage2.Controls.Add(this.numericUpDownCuota);
            this.tabPage2.Controls.Add(this.numericUpDownDPI_2);
            this.tabPage2.Controls.Add(this.numericUpDownNo_casa);
            this.tabPage2.Controls.Add(this.label8);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(810, 620);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Datos de la propiedad";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.button_recibo2);
            this.tabPage3.Controls.Add(this.button_cuotasBajas);
            this.tabPage3.Controls.Add(this.button_CuotasAltas);
            this.tabPage3.Controls.Add(this.button_orden1);
            this.tabPage3.Controls.Add(this.buttonRecibo_1);
            this.tabPage3.Controls.Add(this.dataGridViewRecibo);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(810, 620);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Recibo";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // buttonIngresar_1
            // 
            this.buttonIngresar_1.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonIngresar_1.Location = new System.Drawing.Point(288, 466);
            this.buttonIngresar_1.Name = "buttonIngresar_1";
            this.buttonIngresar_1.Size = new System.Drawing.Size(314, 86);
            this.buttonIngresar_1.TabIndex = 15;
            this.buttonIngresar_1.Text = "Guardar";
            this.buttonIngresar_1.UseVisualStyleBackColor = true;
            this.buttonIngresar_1.Click += new System.EventHandler(this.buttonIngresar_1_Click);
            // 
            // textBoxApellido
            // 
            this.textBoxApellido.Location = new System.Drawing.Point(121, 350);
            this.textBoxApellido.Name = "textBoxApellido";
            this.textBoxApellido.Size = new System.Drawing.Size(262, 22);
            this.textBoxApellido.TabIndex = 14;
            // 
            // textBoxNombre
            // 
            this.textBoxNombre.Location = new System.Drawing.Point(120, 254);
            this.textBoxNombre.Name = "textBoxNombre";
            this.textBoxNombre.Size = new System.Drawing.Size(263, 22);
            this.textBoxNombre.TabIndex = 13;
            // 
            // numericUpDownDPI_1
            // 
            this.numericUpDownDPI_1.Location = new System.Drawing.Point(119, 149);
            this.numericUpDownDPI_1.Name = "numericUpDownDPI_1";
            this.numericUpDownDPI_1.Size = new System.Drawing.Size(265, 22);
            this.numericUpDownDPI_1.TabIndex = 12;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("MS Reference Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(115, 316);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 22);
            this.label4.TabIndex = 11;
            this.label4.Text = "Apellido:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("MS Reference Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(115, 222);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 22);
            this.label3.TabIndex = 10;
            this.label3.Text = "Nombre:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MS Reference Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(115, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(162, 22);
            this.label2.TabIndex = 9;
            this.label2.Text = "Numero de DPI:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(228, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(392, 26);
            this.label1.TabIndex = 8;
            this.label1.Text = "Datos del propietario de vivienda.";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(264, 24);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(258, 26);
            this.label5.TabIndex = 0;
            this.label5.Text = "Datos de la propiedad";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("MS Reference Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(55, 115);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(207, 22);
            this.label6.TabIndex = 1;
            this.label6.Text = "Numero de vivienda:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("MS Reference Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(55, 239);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(152, 22);
            this.label7.TabIndex = 2;
            this.label7.Text = "DPI del dueño:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("MS Reference Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(56, 355);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(149, 22);
            this.label8.TabIndex = 3;
            this.label8.Text = "Cuota a pagar:";
            // 
            // numericUpDownNo_casa
            // 
            this.numericUpDownNo_casa.Location = new System.Drawing.Point(59, 151);
            this.numericUpDownNo_casa.Name = "numericUpDownNo_casa";
            this.numericUpDownNo_casa.Size = new System.Drawing.Size(237, 22);
            this.numericUpDownNo_casa.TabIndex = 4;
            // 
            // numericUpDownDPI_2
            // 
            this.numericUpDownDPI_2.Location = new System.Drawing.Point(59, 288);
            this.numericUpDownDPI_2.Name = "numericUpDownDPI_2";
            this.numericUpDownDPI_2.Size = new System.Drawing.Size(243, 22);
            this.numericUpDownDPI_2.TabIndex = 5;
            // 
            // numericUpDownCuota
            // 
            this.numericUpDownCuota.Location = new System.Drawing.Point(59, 407);
            this.numericUpDownCuota.Name = "numericUpDownCuota";
            this.numericUpDownCuota.Size = new System.Drawing.Size(243, 22);
            this.numericUpDownCuota.TabIndex = 6;
            // 
            // buttonGuardar
            // 
            this.buttonGuardar.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonGuardar.Location = new System.Drawing.Point(254, 490);
            this.buttonGuardar.Name = "buttonGuardar";
            this.buttonGuardar.Size = new System.Drawing.Size(346, 89);
            this.buttonGuardar.TabIndex = 7;
            this.buttonGuardar.Text = "Guardar";
            this.buttonGuardar.UseVisualStyleBackColor = true;
            // 
            // dataGridViewRecibo
            // 
            this.dataGridViewRecibo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewRecibo.Location = new System.Drawing.Point(54, 47);
            this.dataGridViewRecibo.Name = "dataGridViewRecibo";
            this.dataGridViewRecibo.RowHeadersWidth = 51;
            this.dataGridViewRecibo.RowTemplate.Height = 24;
            this.dataGridViewRecibo.Size = new System.Drawing.Size(729, 364);
            this.dataGridViewRecibo.TabIndex = 0;
            // 
            // buttonRecibo_1
            // 
            this.buttonRecibo_1.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRecibo_1.Location = new System.Drawing.Point(54, 459);
            this.buttonRecibo_1.Name = "buttonRecibo_1";
            this.buttonRecibo_1.Size = new System.Drawing.Size(175, 55);
            this.buttonRecibo_1.TabIndex = 1;
            this.buttonRecibo_1.Text = "Generar Datos de pago";
            this.buttonRecibo_1.UseVisualStyleBackColor = true;
            // 
            // button_orden1
            // 
            this.button_orden1.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_orden1.Location = new System.Drawing.Point(281, 459);
            this.button_orden1.Name = "button_orden1";
            this.button_orden1.Size = new System.Drawing.Size(193, 55);
            this.button_orden1.TabIndex = 2;
            this.button_orden1.Text = "Ordenar de mayo a menor";
            this.button_orden1.UseVisualStyleBackColor = true;
            // 
            // button_CuotasAltas
            // 
            this.button_CuotasAltas.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_CuotasAltas.Location = new System.Drawing.Point(544, 459);
            this.button_CuotasAltas.Name = "button_CuotasAltas";
            this.button_CuotasAltas.Size = new System.Drawing.Size(188, 55);
            this.button_CuotasAltas.TabIndex = 3;
            this.button_CuotasAltas.Text = "Mostrar 3 cuotas mas altas";
            this.button_CuotasAltas.UseVisualStyleBackColor = true;
            // 
            // button_cuotasBajas
            // 
            this.button_cuotasBajas.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_cuotasBajas.Location = new System.Drawing.Point(154, 537);
            this.button_cuotasBajas.Name = "button_cuotasBajas";
            this.button_cuotasBajas.Size = new System.Drawing.Size(199, 66);
            this.button_cuotasBajas.TabIndex = 4;
            this.button_cuotasBajas.Text = "Mostras 3 cuotas mas bajas";
            this.button_cuotasBajas.UseVisualStyleBackColor = true;
            // 
            // button_recibo2
            // 
            this.button_recibo2.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_recibo2.Location = new System.Drawing.Point(449, 537);
            this.button_recibo2.Name = "button_recibo2";
            this.button_recibo2.Size = new System.Drawing.Size(201, 66);
            this.button_recibo2.TabIndex = 5;
            this.button_recibo2.Text = "Generar Recibo";
            this.button_recibo2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(843, 673);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDPI_1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownNo_casa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDPI_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCuota)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRecibo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button buttonIngresar_1;
        private System.Windows.Forms.TextBox textBoxApellido;
        private System.Windows.Forms.TextBox textBoxNombre;
        private System.Windows.Forms.NumericUpDown numericUpDownDPI_1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button buttonGuardar;
        private System.Windows.Forms.NumericUpDown numericUpDownCuota;
        private System.Windows.Forms.NumericUpDown numericUpDownDPI_2;
        private System.Windows.Forms.NumericUpDown numericUpDownNo_casa;
        private System.Windows.Forms.Button button_orden1;
        private System.Windows.Forms.Button buttonRecibo_1;
        private System.Windows.Forms.DataGridView dataGridViewRecibo;
        private System.Windows.Forms.Button button_recibo2;
        private System.Windows.Forms.Button button_cuotasBajas;
        private System.Windows.Forms.Button button_CuotasAltas;
    }
}

