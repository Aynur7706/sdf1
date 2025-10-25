using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace SDF1
{
    public partial class Form1 : Form
    {
        private IBook bookManager = new Book();
        private string filePath = "kitablar.txt";
        private bool faylSecilib = false;

        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;
            button1.Click += button1_Click; // Əlavə Et
            button2.Click += button2_Click; // Sil
            button3.Click += button3_Click; // Yadda saxla
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (File.Exists(filePath))
            {
                bookManager.LoadFromFile(filePath);
                dataGridView1.DataSource = bookManager.GetAllBooks();
            }
        }

       
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Bütün xanaları doldurun!");
                return;
            }

            if (!int.TryParse(textBox2.Text, out int year))
            {
                MessageBox.Show("Çap ili düzgün rəqəm olmalıdır!");
                return;
            }

            bookManager.AddBook(textBox1.Text, textBox3.Text, year);
            YenileGrid();

            // Əgər hələ fayl seçilməyibsə — SaveFileDialog aç
            if (!faylSecilib)
            {
                saveFileDialog1.Title = "Kitab siyahısını yadda saxla";
                saveFileDialog1.Filter = "Text Files (*.txt)|*.txt|JSON Files (*.json)|*.json|All Files (*.*)|*.*";
                saveFileDialog1.FileName = "kitablar.txt";

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    filePath = saveFileDialog1.FileName;
                    faylSecilib = true;
                }
                else
                    return; // fayl seçilməzsə saxlamır
            }

            // Avtomatik yadda saxla
            bookManager.SaveToFile(filePath);
            MessageBox.Show("Kitab əlavə olundu və fayla yadda saxlanıldı!");
            TemizleTextBoxlar();
        }

        // ❌ Sil
        private void button2_Click(object sender, EventArgs e)
        {
            string title = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Silinəcək kitabın adını daxil edin!");
                return;
            }

            bookManager.RemoveBook(title);
            YenileGrid();

            if (faylSecilib)
                bookManager.SaveToFile(filePath);

            TemizleTextBoxlar();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Title = "Kitab siyahısını yadda saxla";
            saveFileDialog1.Filter = "Text Files (*.txt)|*.txt|JSON Files (*.json)|*.json|All Files (*.*)|*.*";
            saveFileDialog1.FileName = "kitablar.txt";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                filePath = saveFileDialog1.FileName;
                faylSecilib = true;
                bookManager.SaveToFile(filePath);
                MessageBox.Show("Kitab siyahısı uğurla yadda saxlanıldı!");
            }
        }

        private void YenileGrid()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = bookManager.GetAllBooks();
        }

        private void TemizleTextBoxlar()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }
    }
}
