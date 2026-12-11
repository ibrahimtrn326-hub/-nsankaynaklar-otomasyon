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
using System.Globalization;

namespace İnsankaynaklarıotomasyon
{
    public partial class frmBordro : Form
    {
        private StandartBordroHesaplayici hesaplayici;
        public frmBordro()
        {
            InitializeComponent();
            PersonelleriGetir();
            DonemleriGetir();
                BordrolariListele();
            grpMaasHesaplama.BackColor=Color.Transparent;
            grpPersonelBilgileri.BackColor=Color.Transparent;
        }
        private void PersonelleriGetir()
        {
            try
            {
                string sorgu = @"SELECT PersonelId,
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
                MessageBox.Show("Personeller yüklenirken hata oluştu: " + ex.Message);
            }
        }
        private void PersonelBilgileriniGetir()
        {
            int personelId;

            if (!int.TryParse(
                Convert.ToString(cmbPersonel.SelectedValue),
                out personelId))
            {
                return;
            }

            try
            {
                string sorgu = @"SELECT Maas, IseGirisTarihi, Prim, PersonelTuru
                 FROM Personeller
                 WHERE PersonelId = @PersonelId";

                SqlCommand komut = new SqlCommand(sorgu, Veritabani.Baglanti);

                komut.Parameters.AddWithValue("@PersonelId", personelId);

                Veritabani.Baglanti.Open();

                SqlDataReader dr = komut.ExecuteReader();

                if (dr.Read())
                {
                    textBox1.Text = Convert.ToDecimal(dr["Maas"]).ToString("N2");

                    if (dr["PersonelTuru"].ToString().Trim()
                    .Equals("Yönetici", StringComparison.OrdinalIgnoreCase))
                    {
                        txtPrim.Text = Convert.ToDecimal(dr["Prim"]).ToString("N2");
                    }
                    else
                    {
                        txtPrim.Text = "0,00";
                    }

                    if (dr["IseGirisTarihi"] != DBNull.Value)
                    {
                        dtpIseGiris.Value =
                            Convert.ToDateTime(dr["IseGirisTarihi"]);
                    }
                    DateTime iseGiris = Convert.ToDateTime(dr["IseGirisTarihi"]);

                    DateTime bordroTarihi = DateTime.ParseExact(
                        cmbDonem.SelectedItem.ToString(),
                        "MMMM yyyy",
                        new CultureInfo("tr-TR")
                    );

                    bordroTarihi = new DateTime(
                        bordroTarihi.Year,
                        bordroTarihi.Month,
                        DateTime.DaysInMonth(bordroTarihi.Year, bordroTarihi.Month)
                    );

                    txtKidem.Text = KidemHesaplayici.KidemHesapla(
                        iseGiris, bordroTarihi);
                }

                dr.Close();
                Veritabani.Baglanti.Close();
            }
            catch (Exception ex)
            {
                if (Veritabani.Baglanti.State == ConnectionState.Open)
                    Veritabani.Baglanti.Close();

                MessageBox.Show("Personel bilgileri alınamadı: " + ex.Message);
            }
        }
        private void DonemleriGetir()
        {
            cmbDonem.Items.Clear();

            for (int ay = 1; ay <= 12; ay++)
            {
                DateTime tarih = new DateTime(DateTime.Now.Year, ay, 1);

                cmbDonem.Items.Add(
                    tarih.ToString("MMMM yyyy", new CultureInfo("tr-TR"))
                );
            }

            cmbDonem.SelectedIndex = DateTime.Now.Month - 1;
        }
        private void cmbPersonel_SelectedIndexChanged(object sender, EventArgs e)
        {
            PersonelBilgileriniGetir();
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            hesaplayici = new StandartBordroHesaplayici();

            hesaplayici.BrutMaas =
                Convert.ToDecimal(textBox1.Text);

            hesaplayici.Prim =
                Convert.ToDecimal(txtPrim.Text);

            hesaplayici.PrimOdenecek =
                chkPrimOdenecek.Checked;

            hesaplayici.DonemAy =
                DateTime.ParseExact(
                    cmbDonem.SelectedItem.ToString(),
                    "MMMM yyyy",
                    new System.Globalization.CultureInfo("tr-TR")
                ).Month;

            int personelId = Convert.ToInt32(cmbPersonel.SelectedValue);

            DateTime donem = DateTime.ParseExact(
                cmbDonem.SelectedItem.ToString(),
                "MMMM yyyy",
                new System.Globalization.CultureInfo("tr-TR")
            );

            hesaplayici.OncekiKumulatifVergiMatrahi =
                OncekiVergiMatrahiniGetir(personelId, donem.Year, donem.Month);

            hesaplayici.MaasHesapla();



            txtSgk.Text = hesaplayici.SGKKesintisi.ToString("N2");
            txtIssizlik.Text = hesaplayici.IssizlikKesintisi.ToString("N2");
            txtGelirVergisi.Text = hesaplayici.GelirVergisi.ToString("N2");
            txtDamgaVergisi.Text = hesaplayici.DamgaVergisi.ToString("N2");
            txtDigerKesinti.Text = hesaplayici.DigerKesinti.ToString("N2");
            txtNetMaas.Text = hesaplayici.NetMaas.ToString("N2");
        }
        private decimal OncekiVergiMatrahiniGetir(int personelId, int yil, int ay)
        {
            string sorgu = @"
        SELECT ISNULL(SUM(GelirVergisiMatrahi), 0)
        FROM Bordrolar
        WHERE PersonelId = @PersonelId
        AND DonemYil = @Yil
        AND DonemAy < @Ay";

            SqlCommand komut = new SqlCommand(sorgu, Veritabani.Baglanti);

            komut.Parameters.AddWithValue("@PersonelId", personelId);
            komut.Parameters.AddWithValue("@Yil", yil);
            komut.Parameters.AddWithValue("@Ay", ay);

            if (Veritabani.Baglanti.State == System.Data.ConnectionState.Closed)
                Veritabani.Baglanti.Open();

            decimal matrah = Convert.ToDecimal(komut.ExecuteScalar());

            Veritabani.Baglanti.Close();

            return matrah;
        }
        private void btnBordroKaydet_Click(object sender, EventArgs e)
        {
            if (hesaplayici == null)
            {
                MessageBox.Show("Önce maaş hesaplaması yapmalısınız.");
                return;
            }

            if (cmbPersonel.SelectedValue == null ||
                cmbDonem.SelectedItem == null)
            {
                MessageBox.Show("Personel ve bordro dönemi seçiniz.");
                return;
            }

            try
            {
                int personelId =
                    Convert.ToInt32(cmbPersonel.SelectedValue);

                DateTime donem = DateTime.ParseExact(
                    cmbDonem.SelectedItem.ToString(),
                    "MMMM yyyy",
                    new System.Globalization.CultureInfo("tr-TR")
                );

                string sorgu = @"
            INSERT INTO Bordrolar
            (
                PersonelId, DonemYil, DonemAy,
                BrutMaas, Prim, BrutKazanc,
                SGKKesintisi, IssizlikKesintisi,
                GelirVergisi, DamgaVergisi,
                DigerKesinti, GelirVergisiMatrahi,
                KumulatifVergiMatrahi, NetMaas
            )
            VALUES
            (
                @PersonelId, @DonemYil, @DonemAy,
                @BrutMaas, @Prim, @BrutKazanc,
                @SGKKesintisi, @IssizlikKesintisi,
                @GelirVergisi, @DamgaVergisi,
                @DigerKesinti, @GelirVergisiMatrahi,
                @KumulatifVergiMatrahi, @NetMaas
            )";

                SqlCommand komut =
                    new SqlCommand(sorgu, Veritabani.Baglanti);

                komut.Parameters.AddWithValue("@PersonelId", personelId);
                komut.Parameters.AddWithValue("@DonemYil", donem.Year);
                komut.Parameters.AddWithValue("@DonemAy", donem.Month);

                komut.Parameters.AddWithValue("@BrutMaas", hesaplayici.BrutMaas);

                komut.Parameters.AddWithValue(
                    "@Prim",
                    chkPrimOdenecek.Checked ? hesaplayici.Prim : 0m
                );

                komut.Parameters.AddWithValue("@BrutKazanc", hesaplayici.BrutKazanc);
                komut.Parameters.AddWithValue("@SGKKesintisi", hesaplayici.SGKKesintisi);
                komut.Parameters.AddWithValue("@IssizlikKesintisi", hesaplayici.IssizlikKesintisi);
                komut.Parameters.AddWithValue("@GelirVergisi", hesaplayici.GelirVergisi);
                komut.Parameters.AddWithValue("@DamgaVergisi", hesaplayici.DamgaVergisi);
                komut.Parameters.AddWithValue("@DigerKesinti", hesaplayici.DigerKesinti);
                komut.Parameters.AddWithValue("@GelirVergisiMatrahi", hesaplayici.GelirVergisiMatrahi);
                komut.Parameters.AddWithValue("@KumulatifVergiMatrahi", hesaplayici.KumulatifVergiMatrahi);
                komut.Parameters.AddWithValue("@NetMaas", hesaplayici.NetMaas);

                Veritabani.Baglanti.Open();

                komut.ExecuteNonQuery();

                Veritabani.Baglanti.Close();

                MessageBox.Show("Bordro başarıyla kaydedildi!");
                BordrolariListele();
            }
            catch (Exception ex)
            {
                if (Veritabani.Baglanti.State ==
                    System.Data.ConnectionState.Open)
                {
                    Veritabani.Baglanti.Close();
                }

                MessageBox.Show("Bordro kaydedilirken hata oluştu: " + ex.Message);
            }
        }
        private void BordrolariListele()
        {
            try
            {
                string sorgu = @"
            SELECT
                b.BordroId,
                p.Ad + ' ' + p.Soyad AS Personel,
                b.DonemYil,
                b.DonemAy,
                b.BrutMaas,
                b.Prim,
                b.SGKKesintisi,
                b.IssizlikKesintisi,
                b.GelirVergisi,
                b.DamgaVergisi,
                b.NetMaas
            FROM Bordrolar b
            INNER JOIN Personeller p
                ON b.PersonelId = p.PersonelId
            ORDER BY b.DonemYil DESC, b.DonemAy DESC";

                SqlDataAdapter da = new SqlDataAdapter(
                    sorgu, Veritabani.Baglanti);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBordrolar.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Bordrolar listelenirken hata oluştu: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
