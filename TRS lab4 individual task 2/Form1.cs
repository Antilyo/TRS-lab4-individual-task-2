using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TRS_lab4_individual_task_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (MemoryMappedFile mmf = MemoryMappedFile.OpenExisting("stringAnalysis"))
                {
                    string readText;
                    using (MemoryMappedViewStream stream = mmf.CreateViewStream())
                    {
                        BinaryReader reader = new BinaryReader(stream);
                        readText = reader.ReadString();
                    }

                    int lettersCount = readText.Count(char.IsLetter);
                    int digitsCount = readText.Count(char.IsDigit);
                    int spacesCount = readText.Count(char.IsWhiteSpace);

                    label1.Text = $"Аналіз рядка '{readText}'\n Букв: {lettersCount}\n Чисел: {digitsCount}\n Пробілів: {spacesCount}";
                }
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("Дані не знайдені! Спочатку введіть рядок в першій програмі.", "Помилка");
            }
        }
    }
}
