BEGIN;

CREATE OR REPLACE FUNCTION public.fn_hitung_skor(p_status text, p_fitur integer, p_bug integer)
RETURNS numeric
LANGUAGE sql IMMUTABLE STRICT
AS $$
    SELECT CASE
        WHEN p_status = 'Fulltime' THEN 10::numeric * p_fitur - 5::numeric * p_bug
        WHEN p_status = 'Freelance' AND p_fitur = 0 THEN 0
        WHEN p_status = 'Freelance' THEN
            100::numeric * (3::numeric * p_fitur - 2::numeric * p_bug) / (3::numeric * p_fitur)
    END;
$$;

CREATE OR REPLACE FUNCTION public.fn_hitung_gaji(p_status text, p_fitur integer, p_bug integer)
RETURNS bigint
LANGUAGE sql IMMUTABLE STRICT
AS $$
    SELECT CASE p_status
        WHEN 'Fulltime' THEN 5000000 + public.fn_hitung_skor(p_status, p_fitur, p_bug)::bigint * 20000
        WHEN 'Freelance' THEN p_fitur::bigint * CASE
            WHEN public.fn_hitung_skor(p_status, p_fitur, p_bug) >= 80 THEN 500000
            WHEN public.fn_hitung_skor(p_status, p_fitur, p_bug) >= 50 THEN 400000
            ELSE 250000
        END
    END;
$$;

CREATE OR REPLACE FUNCTION public.proyek_select()
RETURNS TABLE (id_proyek integer, nama_proyek text, client text, budget bigint)
LANGUAGE sql STABLE
AS $$
    SELECT p.id_proyek, p.nama_proyek::text, p.client::text, p.budget
    FROM public.proyek AS p;
$$;

CREATE OR REPLACE FUNCTION public.dev_select()
RETURNS TABLE (
    id_dev integer,
    nama_dev text,
    status_kontrak text,
    fitur_selesai integer,
    jumlah_bug integer,
    id_proyek integer,
    nama_proyek text
)
LANGUAGE sql STABLE
AS $$
    SELECT d.id_dev, d.nama_dev::text, d.status_kontrak::text,
           d.fitur_selesai, d.jumlah_bug, d.id_proyek, p.nama_proyek::text
    FROM public.developer AS d
    LEFT JOIN public.proyek AS p ON p.id_proyek = d.id_proyek;
$$;

CREATE OR REPLACE FUNCTION public.fn_pastikan_budget(
    p_id_proyek integer, p_kecuali_id_dev integer, p_tambahan_gaji bigint
)
RETURNS void
LANGUAGE plpgsql
AS $$
DECLARE
    v_nama_proyek text;
    v_budget bigint;
    v_total numeric;
BEGIN
    IF p_id_proyek IS NULL THEN
        RETURN;
    END IF;

    SELECT p.nama_proyek, p.budget
    INTO v_nama_proyek, v_budget
    FROM public.proyek AS p
    WHERE p.id_proyek = p_id_proyek
    FOR SHARE;

    IF NOT FOUND THEN
        RAISE EXCEPTION USING ERRCODE = '23503', MESSAGE = 'Proyek tidak ditemukan.';
    END IF;

    SELECT COALESCE(SUM(public.fn_hitung_gaji(d.status_kontrak, d.fitur_selesai, d.jumlah_bug)), 0)
    INTO v_total
    FROM public.developer AS d
    WHERE d.id_proyek = p_id_proyek AND d.id_dev IS DISTINCT FROM p_kecuali_id_dev;

    v_total := v_total + p_tambahan_gaji;
    IF v_total > v_budget THEN
        RAISE EXCEPTION USING
            ERRCODE = 'P2001',
            MESSAGE = format('Budget proyek "%s" tidak cukup. Total gaji setelah perubahan Rp %s, budget Rp %s.',
                v_nama_proyek, v_total, v_budget);
    END IF;
END;
$$;

CREATE OR REPLACE FUNCTION public.dev_insert(
    p_nama text, p_status text, p_fitur integer, p_bug integer, p_id_proyek integer
)
RETURNS integer
LANGUAGE plpgsql
AS $$
DECLARE
    v_id integer;
BEGIN
    -- Serialize the budget check and write so concurrent changes cannot spend the same budget.
    LOCK TABLE public.developer IN SHARE ROW EXCLUSIVE MODE;
    PERFORM public.fn_pastikan_budget(
        p_id_proyek, NULL, public.fn_hitung_gaji(p_status, p_fitur, p_bug));

    INSERT INTO public.developer (nama_dev, status_kontrak, fitur_selesai, jumlah_bug, id_proyek)
    VALUES (p_nama, p_status, p_fitur, p_bug, p_id_proyek)
    RETURNING id_dev INTO v_id;
    RETURN v_id;
END;
$$;

CREATE OR REPLACE FUNCTION public.dev_update(
    p_id integer, p_nama text, p_status text, p_fitur integer, p_bug integer, p_id_proyek integer
)
RETURNS integer
LANGUAGE plpgsql
AS $$
DECLARE
    v_proyek_lama integer;
BEGIN
    LOCK TABLE public.developer IN SHARE ROW EXCLUSIVE MODE;
    SELECT d.id_proyek INTO v_proyek_lama
    FROM public.developer AS d
    WHERE d.id_dev = p_id;

    IF NOT FOUND THEN
        RETURN 0;
    END IF;

    -- If the developer moves, check both the project left behind and the new project.
    IF v_proyek_lama IS DISTINCT FROM p_id_proyek THEN
        PERFORM public.fn_pastikan_budget(v_proyek_lama, p_id, 0);
    END IF;

    PERFORM public.fn_pastikan_budget(
        p_id_proyek, p_id, public.fn_hitung_gaji(p_status, p_fitur, p_bug));

    UPDATE public.developer
    SET nama_dev = p_nama, status_kontrak = p_status, fitur_selesai = p_fitur,
        jumlah_bug = p_bug, id_proyek = p_id_proyek
    WHERE id_dev = p_id;
    RETURN 1;
END;
$$;

CREATE OR REPLACE FUNCTION public.dev_delete(p_id integer)
RETURNS integer
LANGUAGE sql
AS $$
    WITH deleted AS (
        DELETE FROM public.developer
        WHERE id_dev = p_id
        RETURNING id_dev
    )
    SELECT count(*)::integer FROM deleted;
$$;

COMMIT;
