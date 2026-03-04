using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace es_calcoloIMC
{
    public partial class Form1 : Form
    {
        struct Persona
        {
            public string Nome;
            public double Peso;
            public double Altezza;

            public Persona(string nome, double peso, double altezza)
            {
                Nome = nome;
                Peso = peso;
                Altezza = altezza;
            }

            public double CalcolaIMC()
            {
                double hMetri = Altezza / 100;
                return Peso / (hMetri * hMetri);
            }
        }

        List<Persona> persone = new List<Persona>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btn_avvia_Click(object sender, EventArgs e)
        {
            string nome = txt_nome.Text;
            if (!double.TryParse(txt_peso.Text, out double peso) ||
                !double.TryParse(txt_altezza.Text, out double altezza) ||
                string.IsNullOrWhiteSpace(nome) ||
                altezza <= 0 || altezza > 250 ||
                peso <= 0 || peso > 300)
            {
                MessageBox.Show("Errore");
                return;
            }

            Persona p = new Persona(nome, peso, altezza);
            persone.Add(p);
            lst_persone.Items.Add($"nome: {nome}, peso: {peso}, altezza: {altezza}");
        }

        private void txt_nome_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.KeyChar = (char)0;
            }
        }

        private void btn_avvia2_Click(object sender, EventArgs e)
        {
            if (rdb_calcolo.Checked)
            {
                CalcoloIMC();
            }
            else if (rdb_media.Checked)
            {
                MediaIMC();
            }
        }
        private void CalcoloIMC()
        {
            if (lst_persone.SelectedIndex == -1)
            {
                MessageBox.Show("Errore, seleziona una persona");
                return;
            }

            Persona p = persone[lst_persone.SelectedIndex];
            double imc = p.CalcolaIMC();
            MessageBox.Show("L'IMC è " + imc);
        }

        private void MediaIMC()
        {
            if (persone.Count == 0)
            {
                MessageBox.Show("Non ci sono persone nella lista");
                return;
            }
            double sommaIMC = 0;
            foreach (var p in persone)
            {
                sommaIMC += p.CalcolaIMC();
            }
            double mediaIMC = sommaIMC / persone.Count;
            MessageBox.Show("La media degli IMC è " + mediaIMC);
        }
    }
}