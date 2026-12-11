using İnsankaynaklarıotomasyon.Classes;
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


namespace İnsankaynaklarıotomasyon
{
    public partial class FrmPersonel : Form
    {
        public FrmPersonel()
        {
            InitializeComponent();
            cmbPersonelTuru.SelectedIndex = 0;
            PersonelleriListele();
            label1.BackColor = Color.Transparent;
            label2.BackColor = Color.Transparent;
            lblAd.BackColor = Color.Transparent;
            lblAd.ForeColor = Color.Transparent;
            lblSoyad.BackColor = Color.Transparent;
            lblSoyad.ForeColor = Color.Transparent;
            lblDepartman.BackColor = Color.Transparent;
            lblMaas.BackColor = Color.Transparent;
            lblMaas.ForeColor = Color.Transparent;
            lblPozisyon.BackColor = Color.Transparent;
            lblEposta.BackColor = Color.Transparent;
            lblPrim.BackColor = Color.Transparent;
            lblTelefon.BackColor = Color.Transparent;
        }
        List<Personel> personeller = new List<Personel>();
        int yeniId = 1;
       
private void btnEkle_Click(object sender, EventArgs e)
{
    // 1. Boş alan kontrolü
    if (string.IsNullOrWhiteSpace(txtAd.Text) ||
        string.IsNullOrWhiteSpace(txtSoyad.Text) ||
        string.IsNullOrWhiteSpace(txtMaas.Text))
    {
        MessageBox.Show("Ad, soyad ve maaş alanları boş bırakılamaz.");
        return;
    }

    // 2. Maaş kontrolü
    decimal maas;

    if (!decimal.TryParse(txtMaas.Text, out maas) || maas < 0)
    {
        MessageBox.Show("Geçerli bir maaş girin.");
        return;
    }

    // 3. Personel türüne göre nesne oluşturma
    Personel yeniPersonel;

    if (cmbPersonelTuru.SelectedIndex == 0)
    {
        yeniPersonel = new Yonetici();
        yeniPersonel.PersonelTuru = "Yönetici";
    }
    else
    {
        yeniPersonel = new Personel();
        yeniPersonel.PersonelTuru = "Normal Personel";
    }

    // 4. Personel bilgilerini aktarma
    yeniPersonel.Ad = txtAd.Text;
    yeniPersonel.Soyad = txtSoyad.Text;
    yeniPersonel.Departman = txtDepartman.Text;
    yeniPersonel.Pozisyon = txtPozisyon.Text;
    yeniPersonel.Maas = maas;
    yeniPersonel.IseGirisTarihi = dtpIseGirisTarihi.Value;
    yeniPersonel.Telefon = txtTelefon.Text;
    yeniPersonel.Email = txtEposta.Text;

    // 5. Prim kontrolü
    decimal prim = 0;

    if (yeniPersonel is Yonetici)
    {
        if (!decimal.TryParse(txtPrim.Text, out prim) || prim < 0)
        {
            MessageBox.Show("Geçerli bir prim girin.");
            return;
        }

        Yonetici yonetici = (Yonetici)yeniPersonel;
        yonetici.Prim = prim;
    }

    // 6. SQL kayıt işlemi
    try
    {
        string sorgu = @"INSERT INTO Personeller
        (Ad, Soyad, Departman, Pozisyon, Maas, IseGirisTarihi,
         Telefon, Email, PersonelTuru, Prim)
        VALUES
        (@Ad, @Soyad, @Departman, @Pozisyon, @Maas, @IseGirisTarihi,
         @Telefon, @Email, @PersonelTuru, @Prim)";

        SqlCommand komut = new SqlCommand(sorgu, Veritabani.Baglanti);

        komut.Parameters.AddWithValue("@Ad", yeniPersonel.Ad);
        komut.Parameters.AddWithValue("@Soyad", yeniPersonel.Soyad);
        komut.Parameters.AddWithValue("@Departman", yeniPersonel.Departman);
        komut.Parameters.AddWithValue("@Pozisyon", yeniPersonel.Pozisyon);
        komut.Parameters.AddWithValue("@Maas", yeniPersonel.Maas);
        komut.Parameters.AddWithValue("@IseGirisTarihi", yeniPersonel.IseGirisTarihi);
        komut.Parameters.AddWithValue("@Telefon", yeniPersonel.Telefon);
        komut.Parameters.AddWithValue("@Email", yeniPersonel.Email);
        komut.Parameters.AddWithValue("@PersonelTuru", yeniPersonel.PersonelTuru);
        komut.Parameters.AddWithValue("@Prim", prim);

        Veritabani.Baglanti.Open();
        komut.ExecuteNonQuery();
        Veritabani.Baglanti.Close();

        // 7. Tabloyu yenileme
        PersonelleriListele();

        // 8. Alanları temizleme
        txtAd.Clear();
        txtSoyad.Clear();
        txtDepartman.Clear();
        txtPozisyon.Clear();
        txtMaas.Clear();
        txtTelefon.Clear();
        txtEposta.Clear();
        txtPrim.Clear();

        MessageBox.Show("Personel başarıyla kaydedildi!");
    }
    catch (Exception ex)
    {
        MessageBox.Show("Kayıt hatası: " + ex.Message);

        if (Veritabani.Baglanti.State ==
            System.Data.ConnectionState.Open)
        {
            Veritabani.Baglanti.Close();
        }
    }
}



        private void btnSil_Click(object sender, EventArgs e)
        {
            // Seçili personel var mı kontrol et
            if (dgvPersoneller.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz personeli seçin.");
                return;
            }

            // Seçilen personelin ID değerini al
            int personelId = Convert.ToInt32(
                dgvPersoneller.SelectedRows[0].Cells["PersonelId"].Value
            );

            // Silme onayı iste
            DialogResult cevap = MessageBox.Show(
                "Seçilen personeli silmek istediğinize emin misiniz?",
                "Personel Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (cevap == DialogResult.No)
            {
                return;
            }

            try
            {
                string sorgu = "DELETE FROM Personeller WHERE PersonelId = @PersonelId";

                SqlCommand komut = new SqlCommand(sorgu, Veritabani.Baglanti);

                komut.Parameters.AddWithValue("@PersonelId", personelId);

                Veritabani.Baglanti.Open();
                komut.ExecuteNonQuery();
                Veritabani.Baglanti.Close();

                PersonelleriListele();

                MessageBox.Show("Personel başarıyla silindi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme işlemi sırasında hata oluştu: " + ex.Message);

                if (Veritabani.Baglanti.State == System.Data.ConnectionState.Open)
                {
                    Veritabani.Baglanti.Close();
                }
            }
        }



        private void btnGuncelleme_Click(object sender, EventArgs e)
        {
            // Seçili personel kontrolü
            if (dgvPersoneller.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek personeli seçin.");
                return;
            }

            // Boş alan kontrolü
            if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtMaas.Text))
            {
                MessageBox.Show("Ad, soyad ve maaş alanları boş bırakılamaz.");
                return;
            }

            // Maaş kontrolü
            decimal maas;

            if (!decimal.TryParse(txtMaas.Text, out maas) || maas < 0)
            {
                MessageBox.Show("Geçerli bir maaş girin.");
                return;
            }

            // Personel ID değerini al
            int personelId = Convert.ToInt32(
                dgvPersoneller.SelectedRows[0].Cells["PersonelId"].Value
            );

            // Prim kontrolü
            decimal prim = 0;

            if (cmbPersonelTuru.SelectedIndex == 0)
            {
                if (!decimal.TryParse(txtPrim.Text, out prim) || prim < 0)
                {
                    MessageBox.Show("Geçerli bir prim girin.");
                    return;
                }
            }

            try
            {
                string sorgu = @"UPDATE Personeller SET
        Ad = @Ad,
        Soyad = @Soyad,
        Departman = @Departman,
        Pozisyon = @Pozisyon,
        Maas = @Maas,
        IseGirisTarihi = @IseGirisTarihi,
        Telefon = @Telefon,
        Email = @Email,
        PersonelTuru = @PersonelTuru,
        Prim = @Prim
        WHERE PersonelId = @PersonelId";

                SqlCommand komut = new SqlCommand(sorgu, Veritabani.Baglanti);

                komut.Parameters.AddWithValue("@Ad", txtAd.Text);
                komut.Parameters.AddWithValue("@Soyad", txtSoyad.Text);
                komut.Parameters.AddWithValue("@Departman", txtDepartman.Text);
                komut.Parameters.AddWithValue("@Pozisyon", txtPozisyon.Text);
                komut.Parameters.AddWithValue("@Maas", maas);
                komut.Parameters.AddWithValue("@IseGirisTarihi", dtpIseGirisTarihi.Value);
                komut.Parameters.AddWithValue("@Telefon", txtTelefon.Text);
                komut.Parameters.AddWithValue("@Email", txtEposta.Text);
                komut.Parameters.AddWithValue("@PersonelTuru", cmbPersonelTuru.Text);
                komut.Parameters.AddWithValue("@Prim", prim);
                komut.Parameters.AddWithValue("@PersonelId", personelId);

                Veritabani.Baglanti.Open();

                int etkilenenSatir = komut.ExecuteNonQuery();

                Veritabani.Baglanti.Close();

                PersonelleriListele();

                if (etkilenenSatir > 0)
                {
                    MessageBox.Show("Personel başarıyla güncellendi!");
                }
                else
                {
                    MessageBox.Show("Güncellenecek personel bulunamadı.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);

                if (Veritabani.Baglanti.State ==
                    System.Data.ConnectionState.Open)
                {
                    Veritabani.Baglanti.Close();
                }
            }
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void PersonelleriListele()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Personeller", Veritabani.Baglanti);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvPersoneller.DataSource = dt;
        }

        private void FrmPersonel_Load(object sender, EventArgs e)
        {

        }

     


        private void dgvPersoneller_CellClick1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow satir = dgvPersoneller.Rows[e.RowIndex];

            txtAd.Text = satir.Cells["Ad"].Value.ToString();
            txtSoyad.Text = satir.Cells["Soyad"].Value.ToString();
            txtDepartman.Text = satir.Cells["Departman"].Value.ToString();
            txtPozisyon.Text = satir.Cells["Pozisyon"].Value.ToString();
            txtMaas.Text = satir.Cells["Maas"].Value.ToString();
            txtTelefon.Text = satir.Cells["Telefon"].Value.ToString();
            txtEposta.Text = satir.Cells["Email"].Value.ToString();

            dtpIseGirisTarihi.Value =
                Convert.ToDateTime(satir.Cells["IseGirisTarihi"].Value);

            cmbPersonelTuru.SelectedItem =
                satir.Cells["PersonelTuru"].Value.ToString();

            txtPrim.Text = satir.Cells["Prim"].Value.ToString();
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
