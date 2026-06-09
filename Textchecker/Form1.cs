using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.IO;

namespace Textchecker
{
    public partial class Form1 : Form
    {
        private string selectedFile = "";

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                selectedFile = openFileDialog.FileName;
                lblFileName.Text = selectedFile;
            }
        }

        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFile))
            {
                MessageBox.Show("Спочатку виберіть файл!");
                return;
            }

            string text = File.ReadAllText(selectedFile);

            string[] words = Regex.Split(
                text.ToLower(),
                @"[^а-яіїєґa-z0-9]+"
            );

            Dictionary<string, int> wordStats = new Dictionary<string, int>();

            int totalWords = 0;

            foreach (string word in words)
            {
                if (string.IsNullOrWhiteSpace(word))
                    continue;

                totalWords++;

                if (wordStats.ContainsKey(word))
                    wordStats[word]++;
                else
                    wordStats.Add(word, 1);
            }

            lblTotalWords.Text = $"Всього слів: {totalWords}";
            lblUniqueWords.Text = $"Унікальних слів: {wordStats.Count}";

            dgvStatistics.Rows.Clear();
            dgvStatistics.Columns.Clear();

            dgvStatistics.Columns.Add("Word", "Слово");
            dgvStatistics.Columns.Add("Count", "Кількість");

            foreach (var item in wordStats.OrderByDescending(x => x.Value))
            {
                dgvStatistics.Rows.Add(item.Key, item.Value);
            }
        }

        public Form1()
        {
            InitializeComponent();

            dgvStatistics.AllowUserToAddRows = false;
        }


    }
}
