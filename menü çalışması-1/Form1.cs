using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace menü_çalışması_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void menuKes_Click(object sender, EventArgs e)
        {
            txtEditor.Cut();
            menuYapistir.Enabled = true;
        }

        private void menuKopyala_Click(object sender, EventArgs e)
        {
            txtEditor.Copy();
            menuYapistir.Enabled = true;
        }

        private void menuYapistir_Click(object sender, EventArgs e)
        {
            txtEditor.Paste();
        }

        private void menuCikis_Click(object sender, EventArgs e)
        {
            
         }

        private void menuKaydet_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text Dosyası|*.txt|Tüm Dosyalar|*.*";
            DialogResult cevap = sfd.ShowDialog();
            if(cevap==DialogResult.OK)
            {
                txtEditor.SaveFile(sfd.FileName, RichTextBoxStreamType.PlainText);
            }
        }

        private void menuAc_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text Dosyası|*.txt";
            DialogResult cevap = ofd.ShowDialog();
            if(cevap==DialogResult.OK)
            {
                txtEditor.LoadFile(ofd.FileName, RichTextBoxStreamType.PlainText);
            }
        }

        private void menuYazdir_Click(object sender, EventArgs e)
        {
            PrintDialog pd = new PrintDialog();
            DialogResult cevap = pd.ShowDialog();
            if (cevap == DialogResult.OK)
            {
                belge.Print();
            }
        }

        private void belge_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString(txtEditor.Text, txtEditor.Font,
 Brushes.Black, new Point(100, 100));
        }

        private void menuYaziTipi_Click(object sender, EventArgs e)
        {
            FontDialog fd = new FontDialog();
            if (fd.ShowDialog() == DialogResult.OK)
            {
                txtEditor.SelectionFont = fd.Font;
            }
        }

        private void menuRenk_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
            {
                txtEditor.SelectionColor = cd.Color;
            }
        }

        private void menuCikis_Click_1(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Kapatmak istediğinize emin misiniz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes) Close();
        }

        private void menuHakkinda_Click(object sender, EventArgs e)
        {
            hakkinda hakkinda = new hakkinda();
            hakkinda.ShowDialog();
        }
    }
}
