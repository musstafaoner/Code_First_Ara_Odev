namespace Code_First_Ara_Odev.Models
{
    public class Uye
    {
        public int Id { get; set; }
        public string UyeAdi { get; set; }
        public string UyeSoyadi { get; set; }
        public string Telefon { get; set; }
        public DateTime KayitTarihi { get; set; }
        public string? Aciklama { get; set; }
    }
}
