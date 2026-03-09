namespace es_calcoloIMC
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        { 
            this.pnl_controllo = new System.Windows.Forms.Panel();
            this.btn_avvia2 = new System.Windows.Forms.Button();
            this.btn_avvia = new System.Windows.Forms.Button();
            this.rdb_varianza = new System.Windows.Forms.RadioButton();
            this.rdb_mediana = new System.Windows.Forms.RadioButton();
            this.rdb_moda = new System.Windows.Forms.RadioButton();
            this.rdb_media = new System.Windows.Forms.RadioButton();
            this.rdb_calcolo = new System.Windows.Forms.RadioButton();
            this.txt_altezza = new System.Windows.Forms.TextBox();
            this.lbl_altezza = new System.Windows.Forms.Label();
            this.txt_peso = new System.Windows.Forms.TextBox();
            this.lbl_peso = new System.Windows.Forms.Label();
            this.lst_persone = new System.Windows.Forms.ListBox();
            this.txt_nome = new System.Windows.Forms.TextBox();
            this.lbl_nome = new System.Windows.Forms.Label();
            this.btn_salva = new System.Windows.Forms.Button();
            this.pnl_controllo.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_controllo
            // 
            this.pnl_controllo.BackColor = System.Drawing.SystemColors.Info;
            this.pnl_controllo.Controls.Add(this.btn_salva);
            this.pnl_controllo.Controls.Add(this.btn_avvia2);
            this.pnl_controllo.Controls.Add(this.btn_avvia);
            this.pnl_controllo.Controls.Add(this.rdb_varianza);
            this.pnl_controllo.Controls.Add(this.rdb_mediana);
            this.pnl_controllo.Controls.Add(this.rdb_moda);
            this.pnl_controllo.Controls.Add(this.rdb_media);
            this.pnl_controllo.Controls.Add(this.rdb_calcolo);
            this.pnl_controllo.Controls.Add(this.txt_altezza);
            this.pnl_controllo.Controls.Add(this.lbl_altezza);
            this.pnl_controllo.Controls.Add(this.txt_peso);
            this.pnl_controllo.Controls.Add(this.lbl_peso);
            this.pnl_controllo.Controls.Add(this.lst_persone);
            this.pnl_controllo.Controls.Add(this.txt_nome);
            this.pnl_controllo.Controls.Add(this.lbl_nome);
            this.pnl_controllo.Location = new System.Drawing.Point(36, -1);
            this.pnl_controllo.Name = "pnl_controllo";
            this.pnl_controllo.Size = new System.Drawing.Size(727, 439);
            this.pnl_controllo.TabIndex = 1;
            // 
            // btn_avvia2
            // 
            this.btn_avvia2.Location = new System.Drawing.Point(619, 307);
            this.btn_avvia2.Name = "btn_avvia2";
            this.btn_avvia2.Size = new System.Drawing.Size(75, 50);
            this.btn_avvia2.TabIndex = 13;
            this.btn_avvia2.Text = "Esegui";
            this.btn_avvia2.UseVisualStyleBackColor = true;
            this.btn_avvia2.Click += new System.EventHandler(this.btn_avvia2_Click);
            // 
            // btn_avvia
            // 
            this.btn_avvia.Location = new System.Drawing.Point(159, 354);
            this.btn_avvia.Name = "btn_avvia";
            this.btn_avvia.Size = new System.Drawing.Size(75, 50);
            this.btn_avvia.TabIndex = 12;
            this.btn_avvia.Text = "Aggiungi persona";
            this.btn_avvia.UseVisualStyleBackColor = true;
            this.btn_avvia.Click += new System.EventHandler(this.btn_avvia_Click);
            // 
            // rdb_varianza
            // 
            this.rdb_varianza.AutoSize = true;
            this.rdb_varianza.Location = new System.Drawing.Point(489, 318);
            this.rdb_varianza.Name = "rdb_varianza";
            this.rdb_varianza.Size = new System.Drawing.Size(107, 20);
            this.rdb_varianza.TabIndex = 11;
            this.rdb_varianza.TabStop = true;
            this.rdb_varianza.Text = "Varianza IMC";
            this.rdb_varianza.UseVisualStyleBackColor = true;
            // 
            // rdb_mediana
            // 
            this.rdb_mediana.AutoSize = true;
            this.rdb_mediana.Location = new System.Drawing.Point(377, 318);
            this.rdb_mediana.Name = "rdb_mediana";
            this.rdb_mediana.Size = new System.Drawing.Size(106, 20);
            this.rdb_mediana.TabIndex = 10;
            this.rdb_mediana.TabStop = true;
            this.rdb_mediana.Text = "Mediana INC";
            this.rdb_mediana.UseVisualStyleBackColor = true;
            // 
            // rdb_moda
            // 
            this.rdb_moda.AutoSize = true;
            this.rdb_moda.Location = new System.Drawing.Point(283, 318);
            this.rdb_moda.Name = "rdb_moda";
            this.rdb_moda.Size = new System.Drawing.Size(88, 20);
            this.rdb_moda.TabIndex = 9;
            this.rdb_moda.TabStop = true;
            this.rdb_moda.Text = "Moda INC";
            this.rdb_moda.UseVisualStyleBackColor = true;
            // 
            // rdb_media
            // 
            this.rdb_media.AutoSize = true;
            this.rdb_media.Location = new System.Drawing.Point(180, 318);
            this.rdb_media.Name = "rdb_media";
            this.rdb_media.Size = new System.Drawing.Size(91, 20);
            this.rdb_media.TabIndex = 8;
            this.rdb_media.TabStop = true;
            this.rdb_media.Text = "Media INC";
            this.rdb_media.UseVisualStyleBackColor = true;
            // 
            // rdb_calcolo
            // 
            this.rdb_calcolo.AutoSize = true;
            this.rdb_calcolo.Location = new System.Drawing.Point(25, 318);
            this.rdb_calcolo.Name = "rdb_calcolo";
            this.rdb_calcolo.Size = new System.Drawing.Size(149, 20);
            this.rdb_calcolo.TabIndex = 7;
            this.rdb_calcolo.TabStop = true;
            this.rdb_calcolo.Text = "Calcolo IMC Singolo";
            this.rdb_calcolo.UseVisualStyleBackColor = true;
            // 
            // txt_altezza
            // 
            this.txt_altezza.Location = new System.Drawing.Point(594, 13);
            this.txt_altezza.Name = "txt_altezza";
            this.txt_altezza.Size = new System.Drawing.Size(100, 22);
            this.txt_altezza.TabIndex = 6;
            // 
            // lbl_altezza
            // 
            this.lbl_altezza.AutoSize = true;
            this.lbl_altezza.Location = new System.Drawing.Point(502, 16);
            this.lbl_altezza.Name = "lbl_altezza";
            this.lbl_altezza.Size = new System.Drawing.Size(86, 16);
            this.lbl_altezza.TabIndex = 5;
            this.lbl_altezza.Text = "Altezza in Cm";
            // 
            // txt_peso
            // 
            this.txt_peso.Location = new System.Drawing.Point(359, 10);
            this.txt_peso.Name = "txt_peso";
            this.txt_peso.Size = new System.Drawing.Size(100, 22);
            this.txt_peso.TabIndex = 4;
            // 
            // lbl_peso
            // 
            this.lbl_peso.AutoSize = true;
            this.lbl_peso.Location = new System.Drawing.Point(280, 13);
            this.lbl_peso.Name = "lbl_peso";
            this.lbl_peso.Size = new System.Drawing.Size(71, 16);
            this.lbl_peso.TabIndex = 3;
            this.lbl_peso.Text = "Peso in Kg";
            // 
            // lst_persone
            // 
            this.lst_persone.FormattingEnabled = true;
            this.lst_persone.ItemHeight = 16;
            this.lst_persone.Location = new System.Drawing.Point(25, 41);
            this.lst_persone.Name = "lst_persone";
            this.lst_persone.Size = new System.Drawing.Size(698, 260);
            this.lst_persone.TabIndex = 2;
            // 
            // txt_nome
            // 
            this.txt_nome.Location = new System.Drawing.Point(134, 7);
            this.txt_nome.Name = "txt_nome";
            this.txt_nome.Size = new System.Drawing.Size(100, 22);
            this.txt_nome.TabIndex = 1;
            // 
            // lbl_nome
            // 
            this.lbl_nome.AutoSize = true;
            this.lbl_nome.Location = new System.Drawing.Point(22, 10);
            this.lbl_nome.Name = "lbl_nome";
            this.lbl_nome.Size = new System.Drawing.Size(106, 16);
            this.lbl_nome.TabIndex = 0;
            this.lbl_nome.Text = "Nome Cognome";
            // 
            // btn_salva
            // 
            this.btn_salva.Location = new System.Drawing.Point(340, 366);
            this.btn_salva.Name = "btn_salva";
            this.btn_salva.Size = new System.Drawing.Size(75, 38);
            this.btn_salva.TabIndex = 14;
            this.btn_salva.Text = "Salva\r\n\r\n";
            this.btn_salva.UseVisualStyleBackColor = true;
            this.btn_salva.Click += new System.EventHandler(this.btn_salva_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnl_controllo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.pnl_controllo.ResumeLayout(false);
            this.pnl_controllo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion


        private System.Windows.Forms.Panel pnl_controllo;
        private System.Windows.Forms.TextBox txt_nome;
        private System.Windows.Forms.Label lbl_nome;
        private System.Windows.Forms.ListBox lst_persone;
        private System.Windows.Forms.TextBox txt_altezza;
        private System.Windows.Forms.Label lbl_altezza;
        private System.Windows.Forms.TextBox txt_peso;
        private System.Windows.Forms.Label lbl_peso;
        private System.Windows.Forms.RadioButton rdb_varianza;
        private System.Windows.Forms.RadioButton rdb_mediana;
        private System.Windows.Forms.RadioButton rdb_moda;
        private System.Windows.Forms.RadioButton rdb_media;
        private System.Windows.Forms.RadioButton rdb_calcolo;
        private System.Windows.Forms.Button btn_avvia;
        private System.Windows.Forms.Button btn_avvia2;
        private System.Windows.Forms.Button btn_salva;
    }
}

