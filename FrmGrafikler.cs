using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Secim2019
{
    public partial class FrmGrafikler : Form
    {
        public FrmGrafikler()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-GTE1K8R\\SQLEXPRESS;Initial Catalog=SECİM2019UDEMY;Integrated Security=True;");
        private void FrmGrafikler_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("Select ILCEAD from TBLILCE", baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                comboBox1.Items.Add(dr[0].ToString().ToUpper());
            }
            baglanti.Close();

            baglanti.Open();
            SqlCommand komut2 = new SqlCommand("select sum(Hiper),sum(Süper),sum(UltraSüper),sum(Extra),sum(ExtraSüper) from TBLILCE", baglanti);
            SqlDataReader dr2 = komut2.ExecuteReader();
            while (dr2.Read())
            {
                Grafikler.Series["Partiler"].Points.AddXY("Hiper Parti", dr2[0]);
                Grafikler.Series["Partiler"].Points.AddXY("Süper Parti", dr2[1]);
                Grafikler.Series["Partiler"].Points.AddXY("UltraSüper Parti", dr2[2]);
                Grafikler.Series["Partiler"].Points.AddXY("Extra Parti", dr2[3]);
                Grafikler.Series["Partiler"].Points.AddXY("ExtraSüper Parti", dr2[4]);
            }
            baglanti.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from TBLILCE where ILCEAD=@p1", baglanti);
            komut.Parameters.AddWithValue("@p1", comboBox1.Text);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                int toplam = int.Parse(dr[2].ToString()) + int.Parse(dr[3].ToString()) + int.Parse(dr[4].ToString()) + int.Parse(dr[5].ToString()) + int.Parse(dr[6].ToString());
                int aritmetikOrtalama = toplam / 5;
                progressBar1.Value = int.Parse(dr[2].ToString()) * 100 / toplam;
                progressBar2.Value = int.Parse(dr[3].ToString()) * 100 / toplam;
                progressBar3.Value = int.Parse(dr[4].ToString()) * 100 / toplam;
                progressBar4.Value = int.Parse(dr[5].ToString()) * 100 / toplam;
                progressBar5.Value = int.Parse(dr[6].ToString()) * 100 / toplam;

                lblHiper.Text = "alınan oy sayısı: " + dr[2].ToString();
                lblSuper.Text = "alınan oy sayısı: " + dr[3].ToString();
                lblUltraSuper.Text = "alınan oy sayısı: " + dr[4].ToString();
                lblExtra.Text = "alınan oy sayısı: " + dr[5].ToString();
                lblExtraSuper.Text = "alınan oy sayısı: " + dr[6].ToString();

                lblYuzdeHiper.Text = "%" + progressBar1.Value;
                lblYuzdeSuper.Text = "%" + progressBar2.Value;
                lblYuzdeUltraSuper.Text = "%" + progressBar3.Value;
                lblYuzdeExtra.Text = "%" + progressBar4.Value;
                lblYuzdeExtraSuper.Text = "%" + progressBar5.Value;

                lblToplamOy.Text = "Toplam Kullanılan Oy Sayısı: " + toplam.ToString();
            }
            baglanti.Close();
        }
    }
}
