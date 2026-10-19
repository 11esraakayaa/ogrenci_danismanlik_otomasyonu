namespace Danismanlik.Domain.Sabitler;

// Enum'lar veritabanında sayı değil METİN olarak saklanır (bkz. Infrastructure yapılandırmaları).
// Böylece SSMS'te tabloya bakan biri "2" yerine "Yurt" görür; devirde okunabilirlik artar.

public enum KayitDurumu
{
    Aktif,
    KaydiDonduruldu,
    Mezun,
    KaydiSilindi
}

/// <summary>Danışman atamasının nereden geldiği. Asıl kaynak OBİS'tir; Excel yedek plandır.</summary>
public enum AtamaKaynagi
{
    Obis,
    ExcelYukleme
}

public enum BarinmaTuru
{
    AileYani,
    Yurt,
    OgrenciEvi,
    AkrabaYani,
    Diger
}

public enum GelirAraligi
{
    Belirtilmedi,
    AsgariUcretinAltinda,
    BirIkiAsgariUcret,
    IkiDortAsgariUcret,
    DortAsgariUcretUstu
}

public enum NotKategorisi
{
    Genel,
    Devamsizlik,
    BursMaddiDurum,
    EkIs,
    Akademik,
    Gorusme
}

public enum SenkronDurumu
{
    Calisiyor,
    Basarili,
    Hatali
}

/// <summary>
/// Yönetici rollerinin hangi birimi kapsadığı. Sistem tüm üniversiteye yayılabileceği için
/// "bölüm başkanı" rolü tek başına yetmez; hangi bölümün başkanı olduğu da tutulur.
/// </summary>
public enum KapsamTuru
{
    Universite,
    Fakulte,
    Bolum
}
