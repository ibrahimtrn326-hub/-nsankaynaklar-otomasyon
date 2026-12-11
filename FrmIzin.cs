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
    public partial class FrmIzin : Form
    {
        public FrmIzin()
        {
            InitializeComponent();
            PersonelleriGetir();
            IzinleriListele();
            groupBox1.BackColor=Color.Transparent;
            groupBox2.BackColor=Color.Transparent;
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
                MessageBox.Show(
                    "Personeller yüklenirken hata oluştu: " + ex.Message);
            }
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void cmbPersonel_SelectedIndexChanged(object sender, EventArgs e)
        {
            PersonelBilgileriniGetir();
        }
        private void PersonelBilgileriniGetir()
        {
            int personelId;

            if (!int.TryParse(
                Convert.ToString(cmbPersonel.SelectedValue),
                out personelId))
                return;

            try
            {
                string sorgu = @"
            SELECT IseGirisTarihi
            FROM Personeller
            WHERE PersonelId = @PersonelId";

                SqlCommand komut = new SqlCommand(
                    sorgu, Veritabani.Baglanti);

                komut.Parameters.AddWithValue("@PersonelId", personelId);

                Veritabani.Baglanti.Open();

                object sonuc = komut.ExecuteScalar();

                Veritabani.Baglanti.Close();

                if (sonuc == null || sonuc == DBNull.Value)
                {
                    MessageBox.Show("Personelin işe giriş tarihi bulunamadı.");
                    return;
                }

                DateTime iseGiris = Convert.ToDateTime(sonuc);

                int izinHakki = IzinHesaplayici.YillikIzinHesapla(iseGiris);

               txrKidem.Text = KidemHesaplayici.KidemHesapla(
                    iseGiris, DateTime.Today);

                txtİzinHakki.Text = izinHakki.ToString();
                KullanilanIzinHesapla(personelId);

                int kalan = izinHakki -
                    Convert.ToInt32(txtKullanilan.Text);

                txtKalan.Text = kalan.ToString();
            }
            catch (Exception ex)
            {
                if (Veritabani.Baglanti.State == ConnectionState.Open)
                    Veritabani.Baglanti.Close();

                MessageBox.Show("Personel bilgileri alınamadı: " + ex.Message);
            }
        }

        private void btnOnayla_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen onaylanacak bir izin seçin.");
                return;
            }

            int izinId = Convert.ToInt32(
                dataGridView1.SelectedRows[0].Cells["IzinId"].Value
            );
            try
            {
                string sorgu = @"
        UPDATE Izinler
        SET Durum = N'Onaylandı'
        WHERE IzinId = @IzinId
        AND Durum = N'Bekliyor'";

                SqlCommand komut = new SqlCommand(
                    sorgu, Veritabani.Baglanti);

                komut.Parameters.AddWithValue("@IzinId", izinId);

                Veritabani.Baglanti.Open();

                int etkilenenSatir = komut.ExecuteNonQuery();

                Veritabani.Baglanti.Close();

                if (etkilenenSatir > 0)
                {
                    MessageBox.Show("İzin talebi onaylandı.");
                    IzinleriListele();
                }
                else
                    MessageBox.Show("Bu izin zaten onaylanmış veya beklemede değil.");
            }
            catch (Exception ex)
            {
                if (Veritabani.Baglanti.State == ConnectionState.Open)
                    Veritabani.Baglanti.Close();

                MessageBox.Show("Onaylama sırasında hata oluştu: " + ex.Message);
            }
        }
        private void IzinleriListele()
        {
            string sorgu = @"
        SELECT I.IzinId,
               P.Ad + ' ' + P.Soyad AS Personel,
               I.BaslangicTarihi,
               I.BitisTarihi,
               I.IzinGunu,
               I.Aciklama,
               I.Durum
        FROM Izinler I
        INNER JOIN Personeller P
        ON I.PersonelId = P.PersonelId";

            SqlDataAdapter da = new SqlDataAdapter(
                sorgu, Veritabani.Baglanti);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void btnİzinTalep_Click(object sender, EventArgs e)
        {
            if (cmbPersonel.SelectedValue == null)
            {
                MessageBox.Show("Lütfen personel seçin.");
                return;
            }

            if (dtpBitis.Value.Date < dtpBaslangic.Value.Date)
            {
                MessageBox.Show("Bitiş tarihi başlangıç tarihinden önce olamaz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAciklama.Text))
            {
                MessageBox.Show("Lütfen izin açıklaması girin.");
                return;
            }
            int izinGunu = 0;

            DateTime tarih = dtpBaslangic.Value.Date;

            while (tarih <= dtpBitis.Value.Date)
            {
                if (tarih.DayOfWeek != DayOfWeek.Saturday &&
                    tarih.DayOfWeek != DayOfWeek.Sunday)
                {
                    izinGunu++;
                }

                tarih = tarih.AddDays(1);
            }

            if (izinGunu == 0)
            {
                MessageBox.Show("Seçilen tarih aralığında iş günü bulunamadı.");
                return;
            }
            try
            {
                string sorgu = @"
        INSERT INTO Izinler
        (PersonelId, BaslangicTarihi, BitisTarihi, IzinGunu, Aciklama)
        VALUES
        (@PersonelId, @Baslangic, @Bitis, @IzinGunu, @Aciklama)";

                SqlCommand komut = new SqlCommand(
                    sorgu, Veritabani.Baglanti);

                komut.Parameters.AddWithValue(
                    "@PersonelId", Convert.ToInt32(cmbPersonel.SelectedValue));

                komut.Parameters.AddWithValue(
                    "@Baslangic", dtpBaslangic.Value.Date);

                komut.Parameters.AddWithValue(
                    "@Bitis", dtpBitis.Value.Date);

                komut.Parameters.AddWithValue(
                    "@IzinGunu", izinGunu);

                komut.Parameters.AddWithValue(
                    "@Aciklama", txtAciklama.Text.Trim());

                Veritabani.Baglanti.Open();
                komut.ExecuteNonQuery();
                Veritabani.Baglanti.Close();

                MessageBox.Show("İzin talebi başarıyla oluşturuldu.");
                IzinleriListele();
            }
            catch (Exception ex)
            {
                if (Veritabani.Baglanti.State == ConnectionState.Open)
                    Veritabani.Baglanti.Close();

                MessageBox.Show("İzin talebi oluşturulamadı: " + ex.Message);
            }
        }
        private void KullanilanIzinHesapla(int personelId)
        {
            string sorgu = @"
        SELECT ISNULL(SUM(IzinGunu), 0)
        FROM Izinler
        WHERE PersonelId = @PersonelId
        AND Durum = N'Onaylandı'";

            SqlCommand komut = new SqlCommand(
                sorgu, Veritabani.Baglanti);

            komut.Parameters.AddWithValue("@PersonelId", personelId);

            Veritabani.Baglanti.Open();

            int kullanilan = Convert.ToInt32(komut.ExecuteScalar());

            Veritabani.Baglanti.Close();

            txtKullanilan.Text = kullanilan.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
