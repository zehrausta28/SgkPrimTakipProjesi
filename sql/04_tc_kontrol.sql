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
