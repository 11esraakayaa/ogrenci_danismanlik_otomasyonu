namespace Danismanlik.Application.Ortak;

/// <summary>Sayfalanmış liste sonucu. Yüzlerce öğrenci tek seferde ekrana basılmaz.</summary>
public sealed record SayfaliSonuc<T>(IReadOnlyList<T> Kayitlar, int Toplam, int Sayfa, int SayfaBoyutu)
{
    public int ToplamSayfa => Math.Max(1, (int)Math.Ceiling(Toplam / (double)SayfaBoyutu));
}
