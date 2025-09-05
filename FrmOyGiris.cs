using System.Data.SqlClient;
using System.Windows.Forms;

namespace Secim2019
{
    public partial class FrmOyGiris : Form
    {
        public FrmOyGiris()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-GTE1K8R\\SQLEXPRESS;Initial Catalog=SECİM2019UDEMY;Integrated Security=True;");
        private void btnOyGiris_Click(object sender, System.EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("insert into TBLILCE(ILCEAD,Hiper,Süper,UltraSüper,Extra,ExtraSüper) values (@p1,@p2,@p3,@p4,@p5,@p6)", baglanti);
            komut.Parameters.AddWithValue("@p1", txtilceAd.Text);
            komut.Parameters.AddWithValue("@p2", txtHiper.Text);
            komut.Parameters.AddWithValue("@p3", txtSuper.Text);
            komut.Parameters.AddWithValue("@p4", txtUltraSuper.Text);
            komut.Parameters.AddWithValue("@p5", txtExtra.Text);
            komut.Parameters.AddWithValue("@p6", txtExtraSuper.Text);
            komut.ExecuteNonQuery();
            MessageBox.Show("İşlem Başarılı ");
            baglanti.Close();
        }

        private void btnGrafik_Click(object sender, System.EventArgs e)
        {
            FrmGrafikler frm = new FrmGrafikler();
            frm.Show();
        }
    }
}
