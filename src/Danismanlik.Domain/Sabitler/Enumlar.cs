using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Danismanlik.Domain.Sabitler;

// Enum'lar veritabanında sayı değil METİN olarak saklanır (bkz. Infrastructure yapılandırmaları).
// [Display] etiketleri arayüzde gösterilecek Türkçe adlardır: "AileYani" yerine "Aile yanı".

public enum KayitDurumu
{
    [Display(Name = "Aktif")] Aktif,
    [Display(Name = "Kaydı donduruldu")] KaydiDonduruldu,
    [Display(Name = "Mezun")] Mezun,
    [Display(Name = "Kaydı silindi")] KaydiSilindi
}

/// <summary>Danışman atamasının nereden geldiği. Asıl kaynak OBİS'tir; Excel yedek plandır.</summary>
public enum AtamaKaynagi
{
    [Display(Name = "OBİS")] Obis,
    [Display(Name = "Excel yükleme")] ExcelYukleme
}

public enum BarinmaTuru
{
    [Display(Name = "Aile yanı")] AileYani,
    [Display(Name = "Yurt")] Yurt,
    [Display(Name = "Öğrenci evi")] OgrenciEvi,
    [Display(Name = "Akraba yanı")] AkrabaYani,
    [Display(Name = "Diğer")] Diger
}

public enum GelirAraligi
{
    [Display(Name = "Belirtmek istemiyorum")] Belirtilmedi,
    [Display(Name = "Asgari ücretin altında")] AsgariUcretinAltinda,
    [Display(Name = "1–2 asgari ücret")] BirIkiAsgariUcret,
    [Display(Name = "2–4 asgari ücret")] IkiDortAsgariUcret,
    [Display(Name = "4 asgari ücretin üstü")] DortAsgariUcretUstu
}

public enum NotKategorisi
{
    [Display(Name = "Genel")] Genel,
    [Display(Name = "Devamsızlık")] Devamsizlik,
    [Display(Name = "Burs / maddi durum")] BursMaddiDurum,
    [Display(Name = "Ek iş")] EkIs,
    [Display(Name = "Akademik")] Akademik,
    [Display(Name = "Görüşme")] Gorusme,
    [Display(Name = "Staj arıyor")] StajArayisi,
    [Display(Name = "İş arıyor")] IsArayisi
}

public enum SenkronDurumu
{
    [Display(Name = "Çalışıyor")] Calisiyor,
    [Display(Name = "Başarılı")] Basarili,
    [Display(Name = "Hatalı")] Hatali
}

/// <summary>
/// Yönetici rollerinin hangi birimi kapsadığı. Sistem tüm üniversiteye yayılabileceği için
/// "bölüm başkanı" rolü tek başına yetmez; hangi bölümün başkanı olduğu da tutulur.
/// </summary>
public enum KapsamTuru
{
    [Display(Name = "Üniversite")] Universite,
    [Display(Name = "Fakülte")] Fakulte,
    [Display(Name = "Bölüm")] Bolum
}

public static class EnumAdlari
{
    /// <summary>Enum değerinin [Display] etiketindeki Türkçe adını döndürür.</summary>
    public static string Ad(this Enum deger)
    {
        var uye = deger.GetType().GetMember(deger.ToString()).FirstOrDefault();
        return uye?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? deger.ToString();
    }
}

/// <summary>Müfredattaki dersin türü. Seçmeli dersler havuz halinde tanımlanır (bkz. SecmeliKurali).</summary>
public enum DersTuru
{
    [Display(Name = "Zorunlu")] Zorunlu,
    [Display(Name = "Teknik seçmeli")] TeknikSecmeli,
    [Display(Name = "Sosyal seçmeli")] SosyalSecmeli,
    [Display(Name = "Staj")] Staj
}

/// <summary>
/// Öğrencinin bir dersi bir dönemde aldığındaki sonuç. Bu bilgi OBİS'ten HAZIR gelir;
/// harf notunun geçme/kalma karşılığını biz hesaplamayız (yönetmelik değişirse kod değişmesin diye).
/// </summary>
public enum DersDurumu
{
    [Display(Name = "Geçti")] Gecti,
    [Display(Name = "Koşullu geçti")] KosulluGecti,
    [Display(Name = "Kaldı")] Kaldi,
    [Display(Name = "Devamsızlıktan kaldı")] Devamsiz,
    [Display(Name = "Devam ediyor")] DevamEdiyor
}

public enum Donem
{
    [Display(Name = "Güz")] Guz,
    [Display(Name = "Bahar")] Bahar,
    [Display(Name = "Yaz")] Yaz
}
