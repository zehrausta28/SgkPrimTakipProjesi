# SGK Sigortalı İşyeri Prim Takip Sistemi

BSM 211 Veritabanı Yönetim Sistemleri dönem projesi.
PostgreSQL (Database-First) + C# Windows Forms (Npgsql).

## Klasörler
| Yol | İçerik |
|---|---|
| `SgkPrimTakip.sln` | Visual Studio çözüm dosyası (çift tıklayarak açın) |
| `SgkPrimTakip/` | Uygulama kaynak kodu |
| `sql/sgk_prim_takip.sql` | Veritabanını tablolar, fonksiyonlar, tetikleyiciler ve örnek verilerle sıfırdan oluşturan dosya (raporun (c) bölümü) |
| `sql/00_once_temizlik.sql` | Sıfırdan kurulumdan önce eski fonksiyon sürümlerini temizler |
| `sql/neon_guncelle.sql` | Var olan veritabanına sonradan yapılan tüm değişiklikleri uygular (01, 03, 04, 05 birleşimi) |
| `sql/01..05_*.sql` | Değişikliklerin tek tek hâlleri |

## Kurulum
**Sıfırdan:** pgAdmin Query Tool'da önce `sql/00_once_temizlik.sql`, sonra `sql/sgk_prim_takip.sql` (F5).
**Var olan veritabanını güncellemek:** `sql/neon_guncelle.sql` (F5).

Ardından `SgkPrimTakip.sln` dosyasını Visual Studio ile açıp F5 ile çalıştırın. Açılan pencerede şifreyi girin (şifre kodda saklanmaz).

## Ekran dosyaları
| Dosya | Ekran |
|---|---|
| `MainForm.cs` | Ana pencere: başlık, sekmeler, durum çubuğu |
| `IsyeriPanel.cs` | İşyeri: arama, ekleme, silme, güncelleme; işlem günlüğü |
| `CalismaPanel.cs` | Çalışanlar: arama (TC, ad soyad...), ekleme, güncelleme, silme |
| `BildirgePanel.cs` | Prim bildirgesi (oluşturma, eksik çalışanları ekleme), borç durumu, prim kontrolü, gecikme zammı |
| `OdemePanel.cs` | Ödeme girişi; işlem günlüğü |
| `YeniIsverenForm.cs`, `YeniSigortaliForm.cs`, `YeniMeslekForm.cs`, `YeniIsyeriForm.cs` | Kayıtlı olmayan değer yazıldığında açılan ekleme pencereleri |
| `Ortak.cs` | Ortak yardımcılar (hata gösterme, liste doldurma, işlem günlüğü) |
| `Db.cs` | Veritabanı erişimi (parametreli sorgular) |
| `BaglantiForm.cs` | Açılıştaki bağlantı penceresi |

## Uygulamadan kullanılan veritabanı nesneleri
| Sekme | Veritabanı nesnesi |
|---|---|
| İşyeri İşlemleri | `isyeri`, `il`, `ilce`, `isveren`, `kisi`; `trg_isyeri_log`; `islem_log` |
| Çalışanlar | `calisma_kaydi`, `sigortali`, `sigortali_4a/4b`, `meslek_kodu`; `trg_calisma_kontrol`; `fn_prim_orani_getir` |
| Prim Bildirgesi ve Borç | `sp_bildirge_olustur()`, `fn_bildirge_detay_tamamla()`, `CALL sp_gecikme_zammi_isle()`, `v_bildirge_ozet`, `fn_isyeri_borc_durumu()`, `fn_prim_hesapla()`, `fn_gecikme_zammi_hesapla()`; `trg_detay_1_kazanc_kontrol`, `trg_detay_2_prim_hesapla` |
| Ödeme Girişi | `CALL sp_odeme_kaydet()`; `trg_dagitim_1_kontrol`, `trg_dagitim_2_durum`, `trg_odeme_log`; `islem_log` |
