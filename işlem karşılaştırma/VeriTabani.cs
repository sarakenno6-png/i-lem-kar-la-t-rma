using System;
using System.Data;
using System.Data.SQLite;

namespace işlem_karşılaştırma
{
    public static class VeriTabani
    {
        static string cs = "Data Source=oyun.db;Version=3;";

        public static void Baslat()
        {
            using (var con = new SQLiteConnection(cs))
            {
                con.Open();
                string sql = @"
                    CREATE TABLE IF NOT EXISTS Users(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT UNIQUE NOT NULL,
                        Sifre TEXT NOT NULL);
                    CREATE TABLE IF NOT EXISTS Scores(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT NOT NULL,
                        Puan INTEGER,
                        Seviye INTEGER,
                        Tarih TEXT);";
                new SQLiteCommand(sql, con).ExecuteNonQuery();
            }
        }

        public static bool KayitOl(string kullanici, string sifre)
        {
            try
            {
                using (var con = new SQLiteConnection(cs))
                {
                    con.Open();
                    var cmd = new SQLiteCommand("INSERT INTO Users(KullaniciAdi, Sifre) VALUES(@k, @s)", con);
                    cmd.Parameters.AddWithValue("@k", kullanici);
                    cmd.Parameters.AddWithValue("@s", sifre);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }

        public static bool GirisYap(string kullanici, string sifre)
        {
            using (var con = new SQLiteConnection(cs))
            {
                con.Open();
                var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Users WHERE KullaniciAdi=@k AND Sifre=@s", con);
                cmd.Parameters.AddWithValue("@k", kullanici);
                cmd.Parameters.AddWithValue("@s", sifre);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static void SkorKaydet(string kullanici, int puan, int seviye)
        {
            using (var con = new SQLiteConnection(cs))
            {
                con.Open();
                var cmd = new SQLiteCommand("INSERT INTO Scores(KullaniciAdi, Puan, Seviye, Tarih) VALUES(@k,@p,@s,@t)", con);
                cmd.Parameters.AddWithValue("@k", kullanici);
                cmd.Parameters.AddWithValue("@p", puan);
                cmd.Parameters.AddWithValue("@s", seviye);
                cmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable SkorlariGetir(string kullanici)
        {
            var dt = new DataTable();
            using (var con = new SQLiteConnection(cs))
            {
                con.Open();
                var da = new SQLiteDataAdapter("SELECT Tarih, Puan, Seviye FROM Scores WHERE KullaniciAdi=@k ORDER BY Id", con);
                da.SelectCommand.Parameters.AddWithValue("@k", kullanici);
                da.Fill(dt);
            }
            return dt;
        }
    }
}