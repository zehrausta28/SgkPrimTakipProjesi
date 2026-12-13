-- =====================================================================
-- 02_kural10_guncelleme.sql
-- trg_calisma_kontrol tetikleyicisinin fonksiyonunu gunceller:
-- bir sigortali ayni anda iki farkli isyerinde calisamaz (Kural 10).
-- Neon'da bir kez calistirin. Tetikleyicinin kendisi degismez (ayni fonksiyonu kullanir).
-- =====================================================================

-- T3) Calisma kaydi: kapanmis isyerine giris yok (Kural 9),
--     ayni isyerinde tarih cakismasi yok (Kural 13),
--     sigortali ayni anda baska bir isyerinde calisamaz (Kural 10: farkli isyerlerinde zaman icinde, sirayla)
CREATE OR REPLACE FUNCTION trg_fn_calisma_kontrol() RETURNS TRIGGER
LANGUAGE plpgsql AS $$
DECLARE
    v_kapanis  DATE;
    v_diger    TEXT;
BEGIN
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


-- Kontrol: su an kurala aykiri (baska isyerindeki kayitla cakisan) kayitlar
-- Bu sorgu satir donduruyorsa o kayitlari duzeltin (cikis tarihi girin veya silin).
SELECT a.kayit_id, k.ad || ' ' || k.soyad AS sigortali,
       ia.unvan AS isyeri, a.giris_tarihi, a.cikis_tarihi,
       ib.unvan AS cakisan_isyeri, b.kayit_id AS cakisan_kayit
  FROM calisma_kaydi a
  JOIN calisma_kaydi b ON b.sigortali_id = a.sigortali_id
                      AND b.isyeri_id <> a.isyeri_id
                      AND b.kayit_id > a.kayit_id
                      AND daterange(a.giris_tarihi, COALESCE(a.cikis_tarihi, DATE 'infinity'), '[]')
                       && daterange(b.giris_tarihi, COALESCE(b.cikis_tarihi, DATE 'infinity'), '[]')
  JOIN kisi k    ON k.kisi_id = a.sigortali_id
  JOIN isyeri ia ON ia.isyeri_id = a.isyeri_id
  JOIN isyeri ib ON ib.isyeri_id = b.isyeri_id;
