using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.IO;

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
            else if (rdb_moda.Checked)
            {
                ModaIMC();
            }
            else if (rdb_mediana.Checked)
            {
                MedianaIMC();
            }
        }
        private void CalcoloIMC()
        {
            if (lst_persone.SelectedIndex == -1)
            {
                MessageBox.Show("Errore, seleziona una persona");
                return;
            }
            string imcpeso = "";
            Persona p = persone[lst_persone.SelectedIndex];
            double imc = p.CalcolaIMC();
            if (imc < 18.5)
            {
                imcpeso = "sottopeso";
            }
            else if (imc < 24.9)
            {
                imcpeso = "normopeso";
            }
            else
            {
                imcpeso = "sovrapeso";
            }
            MessageBox.Show("L'IMC è " + imc + " , pertanto la persona è " + imcpeso);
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
        private void ModaIMC()
        {
            string max = "";
            double metri, imc;
            int sottopeso = 0, normopeso = 0, sovrapeso = 0;
            for (int i = 0; i < persone.Count; i++)
            {

                metri = persone[i].Altezza / 100;
                imc = persone[i].Peso / (metri * metri);
                if (imc < 18.5)
                {
                    sottopeso++;
                }
                else if (imc < 24.9)
                {
                    normopeso++;
                }
                else
                {
                    sovrapeso++;
                }
            }
            if (sottopeso > normopeso)
            {
                if (sottopeso > sovrapeso)
                {
                    max = "sottopeso";
                }
                else
                {
                    max = "sovrapeso";
                }
            }
            else if (sottopeso == normopeso && sottopeso > sovrapeso)
            {
                max = "sottopeso e normopeso";
            }
            else if (sottopeso == sovrapeso && sottopeso > normopeso)
            {
                max = "sottopeso e sovrapeso";
            }
            else if (normopeso == sovrapeso && normopeso > sottopeso)
            {
                max = "normopeso e sovrapeso";
            }
            else if (sovrapeso > normopeso && sovrapeso > sottopeso)
            {
                max = "sovrapeso";
            }
            MessageBox.Show("La maggior parte delle persone che ha fatto questo sondaggio è " + max);
        }
        private void MedianaIMC()
        {
            if (persone.Count == 0)
            {
                MessageBox.Show("Non ci sono persone nella lista");
                return;
            }

            List<double> lista = new List<double>();
            Persona p;
            for (int i = 0;i < persone.Count; i++)
            {
                p = persone[i];
                lista.Add(p.CalcolaIMC());
            }
            lista.Sort(); // ordina gli elementi della lista 
            double mediana;
            int n = lista.Count;
            if (n%2== 1)
            {
                mediana = lista[n/2];
            }
            else
            {
                mediana = (lista[n/2-1] + lista[n/2]) / 2;
            }

            MessageBox.Show("La mediana degli IMC è " + mediana);
        }

        private void btn_salva_Click(object sender, EventArgs e)
        {
            if (persone.Count == 0)
            {
                MessageBox.Show("Errore, devi inserire prima una persona");
                return;
            }
            StreamWriter writer = new StreamWriter("IMC.txt");
            for (int i = 0; i < persone.Count; i++) {
                Persona p = persone[i];
                writer.WriteLine(p.Nome + " , "+ p.Peso + " kg , " + p.Altezza +" cm ");
            }
            writer.Close();
            MessageBox.Show("File salvato");
        }
    }
}