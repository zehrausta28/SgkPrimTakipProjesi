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


