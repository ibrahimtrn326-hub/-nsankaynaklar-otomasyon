
using System;

namespace İnsankaynaklarıotomasyon.Classes
{
    public class StandartBordroHesaplayici : BordroHesaplayici
    {
        // Girdiler
        public decimal BrutMaas { get; set; }
        public decimal Prim { get; set; }
        public bool PrimOdenecek { get; set; }
        public int DonemAy { get; set; }
        public decimal OncekiKumulatifVergiMatrahi { get; set; }
        public decimal DigerKesinti { get; set; }

        // Hesaplama sonuçları
        public decimal BrutKazanc { get; private set; }
        public decimal SGKKesintisi { get; private set; }
        public decimal IssizlikKesintisi { get; private set; }
        public decimal GelirVergisiMatrahi { get; private set; }
        public decimal KumulatifVergiMatrahi { get; private set; }
        public decimal GelirVergisi { get; private set; }
        public decimal DamgaVergisi { get; private set; }
        public decimal AsgariUcretGelirVergisiIstisnasi { get; private set; }
        public decimal NetMaas { get; private set; }

        public override void MaasHesapla()
        {
            if (BrutMaas < 0 || Prim < 0 || DigerKesinti < 0)
                throw new ArgumentException("Tutarlar negatif olamaz.");

            if (DonemAy < 1 || DonemAy > 12)
                throw new ArgumentException("Bordro ayı 1-12 arasında olmalıdır.");

            // 1. Brüt kazanç
            BrutKazanc = BrutMaas;

            if (PrimOdenecek)
                BrutKazanc += Prim;

            // 2. SGK ve işsizlik kesintileri
            decimal primeEsasKazanc =
                Math.Min(BrutKazanc, 297270m);

            SGKKesintisi =
                Math.Round(primeEsasKazanc * 0.14m, 2);

            IssizlikKesintisi =
                Math.Round(primeEsasKazanc * 0.01m, 2);

            // 3. Gelir vergisi matrahı
            GelirVergisiMatrahi =
                BrutKazanc - SGKKesintisi - IssizlikKesintisi;

            KumulatifVergiMatrahi =
                OncekiKumulatifVergiMatrahi + GelirVergisiMatrahi;

            // 4. Kümülatif gelir vergisi
            decimal oncekiVergi =
                VergiHesapla(OncekiKumulatifVergiMatrahi);

            decimal toplamVergi =
                VergiHesapla(KumulatifVergiMatrahi);

            decimal aylikVergi =
                toplamVergi - oncekiVergi;

            // 5. Asgari ücret gelir vergisi istisnası
            const decimal asgariUcretBrut = 33030m;
            const decimal asgariUcretMatrah = 28075.50m;

            decimal oncekiAsgariMatrah =
                (DonemAy - 1) * asgariUcretMatrah;

            decimal mevcutAsgariMatrah =
                DonemAy * asgariUcretMatrah;

            AsgariUcretGelirVergisiIstisnasi =
                VergiHesapla(mevcutAsgariMatrah)
                - VergiHesapla(oncekiAsgariMatrah);

            GelirVergisi = Math.Round(
                Math.Max(0m,
                    aylikVergi - AsgariUcretGelirVergisiIstisnasi),
                2);

            // 6. Damga vergisi istisnası
            DamgaVergisi = Math.Round(
                Math.Max(0m, BrutKazanc - asgariUcretBrut)
                * 0.00759m,
                2);

            // 7. Net maaş
            NetMaas = Math.Round(
                BrutKazanc
                - SGKKesintisi
                - IssizlikKesintisi
                - GelirVergisi
                - DamgaVergisi
                - DigerKesinti,
                2);
        }

        // 2026 ücret gelirleri vergi tarifesi
        private decimal VergiHesapla(decimal matrah)
        {
            if (matrah <= 190000m)
                return matrah * 0.15m;

            if (matrah <= 400000m)
                return 28500m + (matrah - 190000m) * 0.20m;

            if (matrah <= 1500000m)
                return 70500m + (matrah - 400000m) * 0.27m;

            if (matrah <= 5300000m)
                return 367500m + (matrah - 1500000m) * 0.35m;

            return 1697500m + (matrah - 5300000m) * 0.40m;
        }
    }
}
