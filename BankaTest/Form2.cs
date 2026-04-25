using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace BankaTest
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=.;Initial Catalog=DbBankamatik;Integrated Security=True");

        public string hesap;
        private void Form2_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Form2 açıldı");
            LblHesapNo.Text = hesap;
            baglanti.Open();
            SqlCommand komut2 = new SqlCommand("Select * From TBLKISILER where hesapno = @p1",baglanti);
            komut2.Parameters.AddWithValue("@p1", hesap);
            SqlDataReader dr = komut2.ExecuteReader();
            while (dr.Read())
            {
                LblAdSoyad.Text = dr[1] + " " + dr[2];
                LblTc.Text = dr[3].ToString();
                LblTelefon.Text = dr[4].ToString();

            }
            baglanti.Close();

            //void çağır
            IslemleriGetir();

        }

        void IslemleriGetir()
        {
            //Gelen Paralar 
            baglanti.Open();

            SqlDataAdapter da = new SqlDataAdapter("SELECT GONDERENHESAP AS [GONDEREN], TUTAR AS [TUTAR],TARIH AS [TARIH]" + " FROM TBLISLEMLER WHERE ALICIHESAP = @H1 ORDER BY TARIH DESC", baglanti);
            da.SelectCommand.Parameters.AddWithValue("@H1", hesap);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            baglanti.Close();

            //Giden Paralar
            baglanti.Open();

            SqlDataAdapter da1 = new SqlDataAdapter("SELECT ALICIHESAP AS [ALICI], TUTAR AS [TUTAR],TARIH AS [TARIH]" + " FROM TBLISLEMLER WHERE GONDERENHESAP = @H1 ORDER BY TARIH DESC", baglanti);
            da1.SelectCommand.Parameters.AddWithValue("@H1", hesap);
            DataTable dt1 = new DataTable();
            da1.Fill(dt1);
            dataGridView2.DataSource = dt1;
            baglanti.Close();

        }

        private void BtnGonder_Click(object sender, EventArgs e)
        {
            //Gönderilen Hesabın Para Artışı
            baglanti.Open();
            SqlCommand komut3 = new SqlCommand(" update TBLHESAP set bakıye = bakıye + @p1 where hesapno=@p2 ", baglanti);
            komut3.Parameters.AddWithValue("@p1", decimal.Parse(TxtTutar.Text));
            komut3.Parameters.AddWithValue("@p2",maskedTextBox1.Text);
            komut3.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("İşlem Başarıyla Gerçekleşti.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        

            //Gönderen Hesabın Para Azalışı
            baglanti.Open();
            SqlCommand komut4 = new SqlCommand("update TBLHESAP set bakıye = bakıye - @k1 where hesapno=@k2 ", baglanti);
            komut4.Parameters.AddWithValue("@k1", decimal.Parse(TxtTutar.Text));
            komut4.Parameters.AddWithValue("@k2", hesap);
            komut4.ExecuteNonQuery(); 
            baglanti.Close();
            MessageBox.Show("İşlem Başarıyla Gerçekleşti.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
           

            //Islem Kaydı
            baglanti.Open();
            SqlCommand komut5 = new SqlCommand("insert into TBLISLEMLER (GONDERENHESAP,ALICIHESAP,TUTAR) VALUES (@g1,@g2,@g3)", baglanti);
            komut5.Parameters.AddWithValue("@g1", hesap);
            komut5.Parameters.AddWithValue("@g2", maskedTextBox1.Text);
            komut5.Parameters.AddWithValue("@g3", decimal.Parse(TxtTutar.Text));
            komut5.ExecuteNonQuery();
            baglanti.Close();
            IslemleriGetir();
        }

        



    }
}
