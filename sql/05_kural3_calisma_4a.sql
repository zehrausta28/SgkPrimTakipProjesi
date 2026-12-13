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

