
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
