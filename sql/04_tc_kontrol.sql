
-- TC kimlik no  11 haneli rakamdan olusur ve 0 ile baslayamaz.

-- Once kurala uymayan kayit var mi bakilir (satir donerse duzeltir, yoksa ALTER hata verir):
SELECT kisi_id, ad, soyad, tc_no FROM kisi WHERE tc_no !~ '^[1-9][0-9]{10}$';

-- Eski CHECK kisitini kaldirir, yenisini ekler (kisit adi PostgreSQL'in otomatik verdigi addir)
ALTER TABLE kisi DROP CONSTRAINT IF EXISTS kisi_tc_no_check;
ALTER TABLE kisi ADD CONSTRAINT kisi_tc_no_check CHECK (tc_no ~ '^[1-9][0-9]{10}$');
