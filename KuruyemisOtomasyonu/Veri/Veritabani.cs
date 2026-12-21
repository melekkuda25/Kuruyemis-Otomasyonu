using System.Data;
using Microsoft.Data.SqlClient;

namespace KuruyemisOtomasyonu.Veri
{
    
    public static class Veritabani
    {
        
        public static string BaglantiCumlesi =
            @"Server=LOCALHOST;Database=KuruyemisDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private static SqlCommand KomutOlustur(SqlConnection baglanti, string prosedurAdi, SqlParameter[] parametreler)
        {
            var komut = new SqlCommand(prosedurAdi, baglanti)
            {
                CommandType = CommandType.StoredProcedure   // <-- Query değil, Stored Procedure
            };
            if (parametreler != null && parametreler.Length > 0)
                komut.Parameters.AddRange(parametreler);
            return komut;
        }

        
        public static DataTable TabloGetir(string prosedurAdi, params SqlParameter[] parametreler)
        {
            using var baglanti = new SqlConnection(BaglantiCumlesi);
            using var komut = KomutOlustur(baglanti, prosedurAdi, parametreler);
            using var adaptor = new SqlDataAdapter(komut);
            var tablo = new DataTable();
            adaptor.Fill(tablo);
            return tablo;
        }

        
        public static int Calistir(string prosedurAdi, params SqlParameter[] parametreler)
        {
            using var baglanti = new SqlConnection(BaglantiCumlesi);
            using var komut = KomutOlustur(baglanti, prosedurAdi, parametreler);
            baglanti.Open();
            return komut.ExecuteNonQuery();
        }

        
        public static object DegerGetir(string prosedurAdi, params SqlParameter[] parametreler)
        {
            using var baglanti = new SqlConnection(BaglantiCumlesi);
            using var komut = KomutOlustur(baglanti, prosedurAdi, parametreler);
            baglanti.Open();
            return komut.ExecuteScalar();
        }

        
        public static SqlParameter P(string ad, object deger)
        {
            if (deger is string s && string.IsNullOrWhiteSpace(s)) deger = null;
            return new SqlParameter(ad, deger ?? DBNull.Value);
        }
    }
}
