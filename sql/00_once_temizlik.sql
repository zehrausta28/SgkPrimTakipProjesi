-- =====================================================================
-- 00_once_temizlik.sql
-- sgk_prim_takip.sql dosyasını Neon'da çalıştırmadan ÖNCE bir kez çalıştırın.
--
-- Neden: Veritabanında bazı fonksiyon/yordamların farklı parametreli veya
-- farklı dönüş tipli sürümleri var. CREATE OR REPLACE bunların üzerine
-- yazamadığı için sgk_prim_takip.sql hata verip yarıda kalır.
-- Bu blok public şemasındaki tüm fonksiyon ve yordamları siler;
-- hepsi sgk_prim_takip.sql tarafından yeniden oluşturulur.
-- (Tablolar ve veriler de sgk_prim_takip.sql tarafından baştan kurulur.)
-- =====================================================================

DROP VIEW IF EXISTS v_bildirge_ozet;

DO $$
DECLARE
    r RECORD;
BEGIN
    FOR r IN
        SELECT p.oid::regprocedure AS imza, p.prokind
        FROM pg_proc p
        JOIN pg_namespace n ON n.oid = p.pronamespace
        WHERE n.nspname = 'public'
          AND p.prokind IN ('f', 'p')
    LOOP
        IF r.prokind = 'p' THEN
            EXECUTE 'DROP PROCEDURE ' || r.imza || ' CASCADE';
        ELSE
            EXECUTE 'DROP FUNCTION ' || r.imza || ' CASCADE';
        END IF;
    END LOOP;
END;
$$;

-- Eski deneme tablosu kaldıysa
DROP TABLE IF EXISTS deneme;
