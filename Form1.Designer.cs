namespace ConsumoEnergia
{
    partial class FormConsumo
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
            this.numerodacasalabel = new System.Windows.Forms.Label();
            this.leiturasGridView = new System.Windows.Forms.DataGridView();
            this.consumolabel = new System.Windows.Forms.Label();
            this.texBox2 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.registrarbutton = new System.Windows.Forms.Button();
            this.processardadosbutton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.leiturasGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // numerodacasalabel
            // 
            this.numerodacasalabel.AutoSize = true;
            this.numerodacasalabel.Location = new System.Drawing.Point(44, 68);
            this.numerodacasalabel.Name = "numerodacasalabel";
            this.numerodacasalabel.Size = new System.Drawing.Size(42, 13);
            this.numerodacasalabel.TabIndex = 0;
            this.numerodacasalabel.Text = "N.Casa";
            // 
            // leiturasGridView
            // 
            this.leiturasGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.leiturasGridView.Location = new System.Drawing.Point(92, 146);
            this.leiturasGridView.Name = "leiturasGridView";
            this.leiturasGridView.Size = new System.Drawing.Size(314, 218);
            this.leiturasGridView.TabIndex = 1;
            // 
            // consumolabel
            // 
            this.consumolabel.AutoSize = true;
            this.consumolabel.Location = new System.Drawing.Point(182, 71);
            this.consumolabel.Name = "consumolabel";
            this.consumolabel.Size = new System.Drawing.Size(51, 13);
            this.consumolabel.TabIndex = 2;
            this.consumolabel.Text = "Consumo";
            // 
            // texBox2
            // 
            this.texBox2.Location = new System.Drawing.Point(92, 68);
            this.texBox2.Name = "texBox2";
            this.texBox2.Size = new System.Drawing.Size(73, 20);
            this.texBox2.TabIndex = 4;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(239, 68);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(78, 20);
            this.textBox2.TabIndex = 5;
            // 
            // registrarbutton
            // 
            this.registrarbutton.Location = new System.Drawing.Point(345, 66);
            this.registrarbutton.Name = "registrarbutton";
            this.registrarbutton.Size = new System.Drawing.Size(75, 23);
            this.registrarbutton.TabIndex = 6;
            this.registrarbutton.Text = "Registrar";
            this.registrarbutton.UseVisualStyleBackColor = true;
            // 
            // processardadosbutton
            // 
            this.processardadosbutton.Location = new System.Drawing.Point(37, 392);
            this.processardadosbutton.Name = "processardadosbutton";
            this.processardadosbutton.Size = new System.Drawing.Size(100, 23);
            this.processardadosbutton.TabIndex = 7;
            this.processardadosbutton.Text = "Processar dados";
            this.processardadosbutton.UseVisualStyleBackColor = true;
            // 
            // FormConsumo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.processardadosbutton);
            this.Controls.Add(this.registrarbutton);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.texBox2);
            this.Controls.Add(this.consumolabel);
            this.Controls.Add(this.leiturasGridView);
            this.Controls.Add(this.numerodacasalabel);
            this.Name = "FormConsumo";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.leiturasGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label numerodacasalabel;
        private System.Windows.Forms.DataGridView leiturasGridView;
        private System.Windows.Forms.Label consumolabel;
        private System.Windows.Forms.TextBox texBox2;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button registrarbutton;
        private System.Windows.Forms.Button processardadosbutton;
    }
}

