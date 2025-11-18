using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OdevNotepad
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void açToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Metin Dosyaları|*.txt|Tüm Dosyalar|*.*"; // Sadece txt dosyaları

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // Seçilen dosyanın yolunu al ve RichTextBox'a oku
                richTextBox1.LoadFile(ofd.FileName, RichTextBoxStreamType.PlainText);
                this.Text = ofd.FileName; // Formun başlığına dosya adını yaz
            }
        }

        private void kaydetToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Metin Dosyaları|*.txt";
            sfd.DefaultExt = "txt";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                // RichTextBox içindeki yazıyı seçilen yere kaydet
                richTextBox1.SaveFile(sfd.FileName, RichTextBoxStreamType.PlainText);
                MessageBox.Show("Dosya başarıyla kaydedildi!", "Bilgi");
            }
        }

        private void yeniToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear(); // Ekranı temizle
        }

        private void çıkışToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Uygulamayı kapat
        }

        private void kesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Cut();
        }

        private void kopyalaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();
        }

        private void yapıştırToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }
    }
}
