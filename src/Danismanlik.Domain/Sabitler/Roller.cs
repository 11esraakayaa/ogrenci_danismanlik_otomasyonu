namespace Danismanlik.Domain.Sabitler;

/// <summary>
/// Rol adları tek yerde tanımlanır. Kodun her yerinde "Danisman" diye elle yazmak yerine
/// Roller.Danisman kullanılır; yazım hatası derleme anında yakalanır.
/// </summary>
public static class Roller
{
    public const string Ogrenci = "Ogrenci";
    public const string Danisman = "Danisman";
    public const string BolumBaskani = "BolumBaskani";
    public const string FakulteYoneticisi = "FakulteYoneticisi";
    public const string SistemYoneticisi = "SistemYoneticisi";

    // [Authorize(Roles = ...)] virgülle ayrılmış sabit metin ister.
    public const string Yoneticiler = BolumBaskani + "," + FakulteYoneticisi;
    public const string OgrenciGorebilenler = Danisman + "," + BolumBaskani + "," + FakulteYoneticisi;

    public static readonly IReadOnlyList<string> Hepsi =
        [Ogrenci, Danisman, BolumBaskani, FakulteYoneticisi, SistemYoneticisi];

    public static string GorunenAd(string rol) => rol switch
    {
        Ogrenci => "Öğrenci",
        Danisman => "Danışman",
        BolumBaskani => "Bölüm Başkanı",
        FakulteYoneticisi => "Fakülte Yöneticisi",
        SistemYoneticisi => "Sistem Yöneticisi",
        _ => rol
    };
}
