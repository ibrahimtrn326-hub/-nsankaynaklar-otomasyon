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
using İnsankaynaklarıotomasyon.Classes;
namespace İnsankaynaklarıotomasyon
{
    public partial class FrmPerformans : Form
    {
        public FrmPerformans()
        {
            InitializeComponent();
            PersonelleriGetir();
            DonemleriGetir();
            PerformanslariListele();
            label1.BackColor = Color.Transparent;
            label2.BackColor = Color.Transparent;
            label3.BackColor = Color.Transparent;
            label4.BackColor = Color.Transparent;
            label5.BackColor = Color.Transparent;
            label6.BackColor = Color.Transparent;
            label7.BackColor = Color.Transparent;
        }
        private void PersonelleriGetir()
        {
            try
            {
                string sorgu = @"
            SELECT PersonelId,
                   Ad + ' ' + Soyad AS AdSoyad
            FROM Personeller";

                SqlDataAdapter da = new SqlDataAdapter(
                    sorgu, Veritabani.Baglanti);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbPersonel.DataSource = dt;
                cmbPersonel.DisplayMember = "AdSoyad";
                cmbPersonel.ValueMember = "PersonelId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Personeller yüklenemedi: " + ex.Message);
            }
        }
        private void DonemleriGetir()
        {
            cmbDonem.Items.Clear();

            cmbDonem.Items.Add("2026 - 1. Dönem");
            cmbDonem.Items.Add("2026 - 2. Dönem");

            cmbDonem.SelectedIndex = 0;
        }
        private void PerformanslariListele()
        {
            string sorgu = @"
        SELECT P.PerformansId,
               Per.Ad + ' ' + Per.Soyad AS Personel,
               P.Donem,
               P.Hedef,
               P.HedefDegeri,
               P.GerceklesenDeger,
               P.BasariOrani,
               P.Degerlendirme
        FROM Performanslar P
        INNER JOIN Personeller Per
        ON P.PersonelId = Per.PersonelId";

            SqlDataAdapter da = new SqlDataAdapter(
                sorgu, Veritabani.Baglanti);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            try
            {
                decimal hedefDegeri = Convert.ToDecimal(txtHedefDegeri.Text);
                decimal gerceklesenDeger = Convert.ToDecimal(txtGerceklesen.Text);

                IPerformansHesaplayici hesaplayici = new PerformansHesaplayici();

                decimal basariOrani = hesaplayici.BasariOraniHesapla(
                    hedefDegeri, gerceklesenDeger);

                txtBasariOrani.Text = basariOrani.ToString("N2");

                if (basariOrani >= 100)
                    txtDegerlendirme.Text = "Başarılı";
                else if (basariOrani >= 70)
                    txtDegerlendirme.Text = "Gelişime Açık";
                else
                    txtDegerlendirme.Text = "Yetersiz";
            }
            catch (FormatException)
            {
                MessageBox.Show("Lütfen hedef ve gerçekleşen değerlerine geçerli sayılar girin.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hesaplama hatası: " + ex.Message);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbPersonel.SelectedValue == null ||
    cmbDonem.SelectedItem == null)
            {
                MessageBox.Show("Personel ve dönem seçmelisiniz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHedef.Text) ||
                string.IsNullOrWhiteSpace(txtBasariOrani.Text))
            {
                MessageBox.Show("Önce hedef bilgilerini girip hesaplama yapmalısınız.");
                return;
            }
            try
            {
                string sorgu = @"
        INSERT INTO Performanslar
        (PersonelId, Donem, Hedef, HedefDegeri,
         GerceklesenDeger, BasariOrani, Degerlendirme)
        VALUES
        (@PersonelId, @Donem, @Hedef, @HedefDegeri,
         @GerceklesenDeger, @BasariOrani, @Degerlendirme)";

                SqlCommand komut = new SqlCommand(
                    sorgu, Veritabani.Baglanti);

                komut.Parameters.AddWithValue(
                    "@PersonelId", Convert.ToInt32(cmbPersonel.SelectedValue));

                komut.Parameters.AddWithValue(
                    "@Donem", cmbDonem.SelectedItem.ToString());

                komut.Parameters.AddWithValue(
                    "@Hedef", txtHedef.Text.Trim());

                komut.Parameters.AddWithValue(
                    "@HedefDegeri", Convert.ToDecimal(txtHedefDegeri.Text));

                komut.Parameters.AddWithValue(
                    "@GerceklesenDeger", Convert.ToDecimal(txtGerceklesen.Text));

                komut.Parameters.AddWithValue(
                    "@BasariOrani", Convert.ToDecimal(txtBasariOrani.Text));

                komut.Parameters.AddWithValue(
                    "@Degerlendirme", txtDegerlendirme.Text);

                Veritabani.Baglanti.Open();
                komut.ExecuteNonQuery();
                Veritabani.Baglanti.Close();

                MessageBox.Show("Performans değerlendirmesi kaydedildi.");
                PerformanslariListele();
            }
            catch (Exception ex)
            {
                if (Veritabani.Baglanti.State == ConnectionState.Open)
                    Veritabani.Baglanti.Close();

                MessageBox.Show("Kayıt sırasında hata oluştu: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
