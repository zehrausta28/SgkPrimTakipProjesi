-- =====================================================================
-- neon_guncelle.sql
-- Ogleden beri yapilan TUM veritabani degisikliklerini mevcut Neon veritabanina uygular.
-- (sgk_prim_takip.sql ile kurulmus bir veritabaninda bir kez calistirin; tekrar calistirmak zararsizdir.)
--   - 81 il ve ilceler                         (01)
--   - fn_bildirge_detay_tamamla                (03)
--   - TC kimlik no 0 ile baslayamaz            (04)
--   - trg_calisma_kontrol: Kural 3, 9, 10, 13  (05; 02'deki Kural 10 degisikligini de icerir)
-- NOT: Veritabanini sifirdan kurmak isterseniz bunun yerine 00_once_temizlik.sql + sgk_prim_takip.sql
--      calistirin; sgk_prim_takip.sql bu degisikliklerin hepsini zaten icerir.
-- =====================================================================

-- #####################################################################
-- 01_il_ilce_ek.sql
-- #####################################################################
-- Neon'daki mevcut veritabanina il/ilce eklemek icin bir kez calistirin.
-- ---------------------------------------------------------------------
-- Ek yer verileri: 81 il ve ilceler (isyeri ekraninda daha fazla secenek)
-- Buyuksehirlerde bazi ilceler, diger illerde 'Merkez' ilcesi eklenir.
-- Var olan kayitlar atlanir (ON CONFLICT DO NOTHING); tekrar calistirilabilir.
-- ---------------------------------------------------------------------
INSERT INTO il (il_adi) VALUES
  ('Adana'),
  ('Adıyaman'),
  ('Afyonkarahisar'),
  ('Ağrı'),
  ('Aksaray'),
  ('Amasya'),
  ('Ankara'),
  ('Antalya'),
  ('Ardahan'),
  ('Artvin'),
  ('Aydın'),
  ('Balıkesir'),
  ('Bartın'),
  ('Batman'),
  ('Bayburt'),
  ('Bilecik'),
  ('Bingöl'),
  ('Bitlis'),
  ('Bolu'),
  ('Burdur'),
  ('Bursa'),
  ('Çanakkale'),
  ('Çankırı'),
  ('Çorum'),
  ('Denizli'),
  ('Diyarbakır'),
  ('Düzce'),
  ('Edirne'),
  ('Elazığ'),
  ('Erzincan'),
  ('Erzurum'),
  ('Eskişehir'),
  ('Gaziantep'),
  ('Giresun'),
  ('Gümüşhane'),
  ('Hakkari'),
  ('Hatay'),
  ('Iğdır'),
  ('Isparta'),
  ('İstanbul'),
  ('İzmir'),
  ('Kahramanmaraş'),
  ('Karabük'),
  ('Karaman'),
  ('Kars'),
  ('Kastamonu'),
  ('Kayseri'),
  ('Kırıkkale'),
  ('Kırklareli'),
  ('Kırşehir'),
  ('Kilis'),
  ('Kocaeli'),
  ('Konya'),
  ('Kütahya'),
  ('Malatya'),
  ('Manisa'),
  ('Mardin'),
  ('Mersin'),
  ('Muğla'),
  ('Muş'),
  ('Nevşehir'),
  ('Niğde'),
  ('Ordu'),
  ('Osmaniye'),
  ('Rize'),
  ('Sakarya'),
  ('Samsun'),
  ('Siirt'),
  ('Sinop'),
  ('Sivas'),
  ('Şanlıurfa'),
  ('Şırnak'),
  ('Tekirdağ'),
  ('Tokat'),
  ('Trabzon'),
  ('Tunceli'),
  ('Uşak'),
  ('Van'),
  ('Yalova'),
  ('Yozgat'),
  ('Zonguldak')
ON CONFLICT (il_adi) DO NOTHING;

INSERT INTO ilce (il_id, ilce_adi)
SELECT il.il_id, v.ilce_adi
  FROM (VALUES
    ('Adana', 'Seyhan'),
    ('Adana', 'Çukurova'),
    ('Adana', 'Yüreğir'),
    ('Adana', 'Sarıçam'),
    ('Adana', 'Ceyhan'),
    ('Adıyaman', 'Merkez'),
    ('Afyonkarahisar', 'Merkez'),
    ('Ağrı', 'Merkez'),
    ('Aksaray', 'Merkez'),
    ('Amasya', 'Merkez'),
    ('Ankara', 'Çankaya'),
    ('Ankara', 'Keçiören'),
    ('Ankara', 'Yenimahalle'),
    ('Ankara', 'Mamak'),
    ('Ankara', 'Etimesgut'),
    ('Ankara', 'Sincan'),
    ('Antalya', 'Muratpaşa'),
    ('Antalya', 'Kepez'),
    ('Antalya', 'Konyaaltı'),
    ('Antalya', 'Alanya'),
    ('Antalya', 'Manavgat'),
    ('Ardahan', 'Merkez'),
    ('Artvin', 'Merkez'),
    ('Aydın', 'Efeler'),
    ('Aydın', 'Nazilli'),
    ('Aydın', 'Kuşadası'),
    ('Aydın', 'Söke'),
    ('Balıkesir', 'Altıeylül'),
    ('Balıkesir', 'Karesi'),
    ('Balıkesir', 'Bandırma'),
    ('Balıkesir', 'Edremit'),
    ('Bartın', 'Merkez'),
    ('Batman', 'Merkez'),
    ('Bayburt', 'Merkez'),
    ('Bilecik', 'Merkez'),
    ('Bingöl', 'Merkez'),
    ('Bitlis', 'Merkez'),
    ('Bolu', 'Merkez'),
    ('Burdur', 'Merkez'),
    ('Bursa', 'Osmangazi'),
    ('Bursa', 'Nilüfer'),
    ('Bursa', 'Yıldırım'),
    ('Bursa', 'İnegöl'),
    ('Bursa', 'Gemlik'),
    ('Çanakkale', 'Merkez'),
    ('Çankırı', 'Merkez'),
    ('Çorum', 'Merkez'),
    ('Denizli', 'Pamukkale'),
    ('Denizli', 'Merkezefendi'),
    ('Denizli', 'Çivril'),
    ('Diyarbakır', 'Bağlar'),
    ('Diyarbakır', 'Kayapınar'),
    ('Diyarbakır', 'Yenişehir'),
    ('Diyarbakır', 'Sur'),
    ('Düzce', 'Merkez'),
    ('Edirne', 'Merkez'),
    ('Elazığ', 'Merkez'),
    ('Erzincan', 'Merkez'),
    ('Erzurum', 'Yakutiye'),
    ('Erzurum', 'Palandöken'),
    ('Erzurum', 'Aziziye'),
    ('Eskişehir', 'Odunpazarı'),
    ('Eskişehir', 'Tepebaşı'),
    ('Gaziantep', 'Şahinbey'),
    ('Gaziantep', 'Şehitkamil'),
    ('Gaziantep', 'Nizip'),
    ('Giresun', 'Merkez'),
    ('Gümüşhane', 'Merkez'),
    ('Hakkari', 'Merkez'),
    ('Hatay', 'Antakya'),
    ('Hatay', 'İskenderun'),
    ('Hatay', 'Defne'),
    ('Hatay', 'Dörtyol'),
    ('Iğdır', 'Merkez'),
    ('Isparta', 'Merkez'),
    ('İstanbul', 'Kadıköy'),
    ('İstanbul', 'Şişli'),
    ('İstanbul', 'Beşiktaş'),
    ('İstanbul', 'Üsküdar'),
    ('İstanbul', 'Ataşehir'),
    ('İstanbul', 'Bakırköy'),
    ('İstanbul', 'Beylikdüzü'),
    ('İstanbul', 'Pendik'),
    ('İstanbul', 'Fatih'),
    ('İstanbul', 'Esenyurt'),
    ('İzmir', 'Konak'),
    ('İzmir', 'Karşıyaka'),
    ('İzmir', 'Bornova'),
    ('İzmir', 'Buca'),
    ('İzmir', 'Çiğli'),
    ('İzmir', 'Bayraklı'),
    ('Kahramanmaraş', 'Onikişubat'),
    ('Kahramanmaraş', 'Dulkadiroğlu'),
    ('Kahramanmaraş', 'Elbistan'),
    ('Karabük', 'Merkez'),
    ('Karaman', 'Merkez'),
    ('Kars', 'Merkez'),
    ('Kastamonu', 'Merkez'),
    ('Kayseri', 'Melikgazi'),
    ('Kayseri', 'Kocasinan'),
    ('Kayseri', 'Talas'),
    ('Kırıkkale', 'Merkez'),
    ('Kırklareli', 'Merkez'),
    ('Kırşehir', 'Merkez'),
    ('Kilis', 'Merkez'),
    ('Kocaeli', 'İzmit'),
    ('Kocaeli', 'Gebze'),
    ('Kocaeli', 'Gölcük'),
    ('Kocaeli', 'Darıca'),
    ('Kocaeli', 'Körfez'),
    ('Konya', 'Selçuklu'),
    ('Konya', 'Meram'),
    ('Konya', 'Karatay'),
    ('Konya', 'Ereğli'),
    ('Kütahya', 'Merkez'),
    ('Malatya', 'Battalgazi'),
    ('Malatya', 'Yeşilyurt'),
    ('Manisa', 'Şehzadeler'),
    ('Manisa', 'Yunusemre'),
    ('Manisa', 'Akhisar'),
    ('Manisa', 'Turgutlu'),
    ('Mardin', 'Artuklu'),
    ('Mardin', 'Kızıltepe'),
    ('Mardin', 'Midyat'),
    ('Mersin', 'Yenişehir'),
    ('Mersin', 'Mezitli'),
    ('Mersin', 'Toroslar'),
    ('Mersin', 'Akdeniz'),
    ('Mersin', 'Tarsus'),
    ('Muğla', 'Menteşe'),
    ('Muğla', 'Bodrum'),
    ('Muğla', 'Fethiye'),
    ('Muğla', 'Marmaris'),
    ('Muş', 'Merkez'),
    ('Nevşehir', 'Merkez'),
    ('Niğde', 'Merkez'),
    ('Ordu', 'Altınordu'),
    ('Ordu', 'Ünye'),
    ('Ordu', 'Fatsa'),
    ('Osmaniye', 'Merkez'),
    ('Rize', 'Merkez'),
    ('Sakarya', 'Serdivan'),
    ('Sakarya', 'Adapazarı'),
    ('Sakarya', 'Erenler'),
    ('Sakarya', 'Arifiye'),
    ('Sakarya', 'Sapanca'),
    ('Sakarya', 'Hendek'),
    ('Samsun', 'İlkadım'),
    ('Samsun', 'Atakum'),
    ('Samsun', 'Canik'),
    ('Samsun', 'Bafra'),
    ('Siirt', 'Merkez'),
    ('Sinop', 'Merkez'),
    ('Sivas', 'Merkez'),
    ('Şanlıurfa', 'Eyyübiye'),
    ('Şanlıurfa', 'Haliliye'),
    ('Şanlıurfa', 'Karaköprü'),
    ('Şanlıurfa', 'Siverek'),
    ('Şırnak', 'Merkez'),
    ('Tekirdağ', 'Süleymanpaşa'),
    ('Tekirdağ', 'Çorlu'),
    ('Tekirdağ', 'Çerkezköy'),
    ('Tokat', 'Merkez'),
    ('Trabzon', 'Ortahisar'),
    ('Trabzon', 'Akçaabat'),
    ('Trabzon', 'Of'),
    ('Tunceli', 'Merkez'),
    ('Uşak', 'Merkez'),
    ('Van', 'İpekyolu'),
    ('Van', 'Tuşba'),
    ('Van', 'Edremit'),
    ('Yalova', 'Merkez'),
    ('Yozgat', 'Merkez'),
    ('Zonguldak', 'Merkez')
  ) AS v(il_adi, ilce_adi)
  JOIN il ON il.il_adi = v.il_adi
ON CONFLICT (il_id, ilce_adi) DO NOTHING;


-- #####################################################################
-- 03_bildirge_tamamla.sql
-- #####################################################################
-- Neon'daki veritabanina 'Eksik calisanlari ekle' icin gereken fonksiyonu ekler. Bir kez calistirin.

-- F3b) Var olan bildirgeyi tamamla: bildirge olusturulduktan sonra eklenen (o donemde calisan)
--      sigortalilari bildirgeye ekler (Kural 16-19). Eklenen satir sayisini dondurur.
--      Borc degistigi icin bildirgenin durumu yeniden hesaplanir (Kural 23).
CREATE OR REPLACE FUNCTION fn_bildirge_detay_tamamla(p_bildirge_id INT)
RETURNS INT
LANGUAGE plpgsql AS $$
DECLARE
    v_isyeri  INT;
    v_ay_basi DATE;
    v_ay_sonu DATE;
    v_oran    prim_orani;
    v_adet    INT := 0;
    v_n       INT;
    r         RECORD;
    v_bas     DATE;
    v_bit     DATE;
    v_gun     INT;
    v_kazanc  NUMERIC;
    v_odenen  NUMERIC;
    v_borc    NUMERIC;
BEGIN
    SELECT b.isyeri_id, make_date(d.yil, d.ay, 1) INTO v_isyeri, v_ay_basi
      FROM prim_bildirgesi b JOIN donem d ON d.donem_id = b.donem_id
     WHERE b.bildirge_id = p_bildirge_id;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Bildirge bulunamadi: %', p_bildirge_id;
    END IF;
    v_ay_sonu := (v_ay_basi + INTERVAL '1 month' - INTERVAL '1 day')::DATE;

    SELECT * INTO v_oran FROM fn_prim_orani_getir(v_ay_basi);
    IF v_oran.oran_id IS NULL THEN
        RAISE EXCEPTION '% tarihi icin gecerli prim orani tanimli degil', v_ay_basi;
    END IF;

    -- Donemde calisan ama bildirgede olmayan sigortalilar
    FOR r IN
        SELECT c.sigortali_id, c.aylik_brut_kazanc, c.giris_tarihi, c.cikis_tarihi
          FROM calisma_kaydi c
         WHERE c.isyeri_id = v_isyeri
           AND c.giris_tarihi <= v_ay_sonu
           AND COALESCE(c.cikis_tarihi, v_ay_sonu) >= v_ay_basi
           AND NOT EXISTS (SELECT 1 FROM prim_bildirgesi_detay x
                            WHERE x.bildirge_id = p_bildirge_id AND x.sigortali_id = c.sigortali_id)
    LOOP
        v_bas := GREATEST(r.giris_tarihi, v_ay_basi);
        v_bit := LEAST(COALESCE(r.cikis_tarihi, v_ay_sonu), v_ay_sonu);
        IF v_bas = v_ay_basi AND v_bit = v_ay_sonu THEN
            v_gun := 30;                              -- tam ay = 30 gun (Kural 17)
        ELSE
            v_gun := LEAST(30, (v_bit - v_bas) + 1);
        END IF;

        v_kazanc := ROUND(r.aylik_brut_kazanc * v_gun / 30.0, 2);
        -- asgari / tavan sinirina cek (Kural 18)
        v_kazanc := LEAST(GREATEST(v_kazanc, ROUND(v_oran.asgari_kazanc * v_gun / 30.0, 2)),
                          ROUND(v_oran.tavan_kazanc * v_gun / 30.0, 2));

        INSERT INTO prim_bildirgesi_detay (bildirge_id, sigortali_id, gun_sayisi, prime_esas_kazanc)
        VALUES (p_bildirge_id, r.sigortali_id, v_gun, v_kazanc)
        ON CONFLICT (bildirge_id, sigortali_id) DO NOTHING;   -- prim tutarini tetikleyici hesaplar
        GET DIAGNOSTICS v_n = ROW_COUNT;
        v_adet := v_adet + v_n;
    END LOOP;

    -- Borc arttiysa durum degisebilir (ör. ODENDI -> KISMEN_ODENDI)
    IF v_adet > 0 THEN
        SELECT COALESCE(SUM(dagitilan_tutar), 0) INTO v_odenen
          FROM odeme_dagitim WHERE bildirge_id = p_bildirge_id;
        v_borc := fn_bildirge_borc(p_bildirge_id);
        UPDATE prim_bildirgesi
           SET durum = CASE WHEN v_borc > 0 AND v_odenen >= v_borc THEN 'ODENDI'
                            WHEN v_odenen > 0                      THEN 'KISMEN_ODENDI'
                            ELSE 'ODENMEDI' END
         WHERE bildirge_id = p_bildirge_id;
    END IF;
    RETURN v_adet;
END;
$$;


-- #####################################################################
-- 04_tc_kontrol.sql
-- #####################################################################
-- =====================================================================
-- 04_tc_kontrol.sql
-- TC kimlik no kuralini sikilastirir: 11 haneli rakam ve 0 ile baslayamaz.
-- Neon'da bir kez calistirin.
-- =====================================================================

-- Once kurala uymayan kayit var mi bakin (satir donerse duzeltin, yoksa ALTER hata verir):
SELECT kisi_id, ad, soyad, tc_no FROM kisi WHERE tc_no !~ '^[1-9][0-9]{10}$';

-- Eski CHECK kisitini kaldir, yenisini ekle (kisit adi PostgreSQL'in otomatik verdigi addir)
ALTER TABLE kisi DROP CONSTRAINT IF EXISTS kisi_tc_no_check;
ALTER TABLE kisi ADD CONSTRAINT kisi_tc_no_check CHECK (tc_no ~ '^[1-9][0-9]{10}$');


-- #####################################################################
-- 05_kural3_calisma_4a.sql
-- #####################################################################
-- =====================================================================
-- 05_kural3_calisma_4a.sql
-- Calisma kaydi yalnizca 4/a sigortali icin acilabilir (Kural 3).
-- 1) Calisma kaydi olan 4/b sigortalilar 4/a'ya cevrilir (veri tutarliligi)
-- 2) trg_calisma_kontrol fonksiyonu guncellenir
-- =====================================================================

-- 1) Mevcut tutarsiz veriyi duzelt: calisma kaydi olan 4/b sigortalilari 4/a yap
DO $$
DECLARE
    r RECORD;
BEGIN
    FOR r IN SELECT DISTINCT s.kisi_id FROM sigortali s
              JOIN calisma_kaydi c ON c.sigortali_id = s.kisi_id
             WHERE s.sigortali_turu = '4B'
    LOOP
        DELETE FROM sigortali_4b WHERE kisi_id = r.kisi_id;
        UPDATE sigortali SET sigortali_turu = '4A' WHERE kisi_id = r.kisi_id;
        INSERT INTO sigortali_4a (kisi_id, sozlesme_turu) VALUES (r.kisi_id, 'Belirsiz süreli')
        ON CONFLICT (kisi_id) DO NOTHING;
        RAISE NOTICE 'Sigortali % 4/b -> 4/a cevrildi', r.kisi_id;
    END LOOP;
END;
$$;

-- 2) Tetikleyici fonksiyonu
-- T3) Calisma kaydi: yalnizca 4/a sigortali (Kural 3), kapanmis isyerine giris yok (Kural 9),
--     ayni isyerinde tarih cakismasi yok (Kural 13),
--     sigortali ayni anda baska bir isyerinde calisamaz (Kural 10: farkli isyerlerinde zaman icinde, sirayla)
CREATE OR REPLACE FUNCTION trg_fn_calisma_kontrol() RETURNS TRIGGER
LANGUAGE plpgsql AS $$
DECLARE
    v_kapanis  DATE;
    v_diger    TEXT;
BEGIN
    -- Kural 3: calisma kaydi (isverene bagli, hizmet akdiyle calisma) yalnizca 4/a sigortali icin acilir.
    -- 4/b sigortali kendi nam ve hesabina calisir; primini isyeri bildirgesiyle degil kendisi oder.
    IF NOT EXISTS (SELECT 1 FROM sigortali WHERE kisi_id = NEW.sigortali_id AND sigortali_turu = '4A') THEN
        RAISE EXCEPTION 'Calisma kaydi yalnizca 4/a (hizmet akdiyle calisan) sigortali icin acilabilir (Kural 3)';
    END IF;

    SELECT kapanis_tarihi INTO v_kapanis FROM isyeri WHERE isyeri_id = NEW.isyeri_id;
    IF v_kapanis IS NOT NULL AND NEW.giris_tarihi >= v_kapanis THEN
        RAISE EXCEPTION 'Isyeri % tarihinde kapanmis, bu tarihten sonra calisma kaydi eklenemez (Kural 9)', v_kapanis;
    END IF;

    -- Kural 13: ayni sigortali, ayni isyerinde, tarihleri cakisan iki kayit olamaz
    IF EXISTS (
        SELECT 1 FROM calisma_kaydi c
         WHERE c.sigortali_id = NEW.sigortali_id
           AND c.isyeri_id    = NEW.isyeri_id
           AND c.kayit_id    <> COALESCE(NEW.kayit_id, -1)
           AND daterange(c.giris_tarihi, COALESCE(c.cikis_tarihi, DATE 'infinity'), '[]')
            && daterange(NEW.giris_tarihi, COALESCE(NEW.cikis_tarihi, DATE 'infinity'), '[]')
    ) THEN
        RAISE EXCEPTION 'Sigortali bu isyerinde ayni tarihlerde zaten calisiyor (tarih cakismasi, Kural 13)';
    END IF;

    -- Kural 10: sigortali farkli isyerlerinde ancak sirayla calisabilir; baska bir isyerindeki
    -- kaydiyla tarihleri cakisamaz (once diger isyerindeki kayda cikis tarihi girilmelidir)
    SELECT i.unvan INTO v_diger
      FROM calisma_kaydi c JOIN isyeri i ON i.isyeri_id = c.isyeri_id
     WHERE c.sigortali_id = NEW.sigortali_id
       AND c.isyeri_id   <> NEW.isyeri_id
       AND c.kayit_id    <> COALESCE(NEW.kayit_id, -1)
       AND daterange(c.giris_tarihi, COALESCE(c.cikis_tarihi, DATE 'infinity'), '[]')
        && daterange(NEW.giris_tarihi, COALESCE(NEW.cikis_tarihi, DATE 'infinity'), '[]')
     LIMIT 1;
    IF v_diger IS NOT NULL THEN
        RAISE EXCEPTION 'Sigortali bu tarihlerde "%" isyerinde calisiyor. Ayni anda iki isyerinde calisamaz; once o kayda cikis tarihi girin (Kural 10)', v_diger;
    END IF;
    RETURN NEW;
END;
$$;

