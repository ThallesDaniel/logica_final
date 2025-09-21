using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.IO;

namespace BuracosLetras
{
    public partial class Form1 : Form
    {
        private Dictionary<char, int> mapaBuracos;

        public Form1()
        {
            InitializeComponent();
            mapaBuracos = new Dictionary<char, int>
            {
                {'A',1}, {'D',1}, {'O',1}, {'P',1}, {'Q',1}, {'R',1},
                {'a',1}, {'d',1}, {'o',1}, {'p',1}, {'q',1}, {'e',1}, {'g',1},
                {'B',2}, {'b',2}
            };

            textBox1.TextChanged += AtualizarResultado;

            Button btnSalvarTxt = new Button { Text = "Salvar TXT", Top = 60, Left = 10, Width = 100 };
            btnSalvarTxt.Click += (s, e) => SalvarArquivo("txt");
            this.Controls.Add(btnSalvarTxt);

            Button btnSalvarCsv = new Button { Text = "Salvar CSV", Top = 60, Left = 120, Width = 100 };
            btnSalvarCsv.Click += (s, e) => SalvarArquivo("csv");
            this.Controls.Add(btnSalvarCsv);
        }

        private void AtualizarResultado(object sender, EventArgs e)
        {
            string texto = textBox1.Text;
            int total = ContarBuracos(texto);
            label1.Text = $"Buracos: {total}";
        }

        private int ContarBuracos(string texto)
        {
            string textoNormalizado = RemoverAcentos(texto);
            int totalBuracos = textoNormalizado
                .Where(c => mapaBuracos.ContainsKey(c))
                .Sum(c => mapaBuracos[c]);
            return totalBuracos;
        }

        private string RemoverAcentos(string texto)
        {
            string textoNormalizado = texto.Normalize(NormalizationForm.FormD);
            return new string(textoNormalizado
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                .ToArray());
        }

        private void SalvarArquivo(string tipo)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = tipo == "txt" ? "Arquivo de texto (*.txt)|*.txt" : "Arquivo CSV (*.csv)|*.csv";
                saveFileDialog.FileName = "Saida";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string texto = textBox1.Text;
                    int total = ContarBuracos(texto);
                    try
                    {
                        if (tipo == "txt")
                        {
                            File.WriteAllText(saveFileDialog.FileName, $"Texto: {texto}\nBuracos: {total}");
                        }
                        else
                        {
                            File.WriteAllText(saveFileDialog.FileName, $"Texto,Buracos\n\"{texto}\",{total}");
                        }

                        MessageBox.Show($"{tipo.ToUpper()} salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro ao salvar o arquivo: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
