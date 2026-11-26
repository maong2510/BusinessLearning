-- 0002_ledger_event_sourcing.sql
-- Nguon: docs/phase1/04_technical_architecture_spec.md Sec 5.3 "Event sourcing cho Ledger" + Sec 19.4
-- (DEC-094, them luot nay). Giu DUNG ten bang/cot/PARTITION BY RANGE/CHECK constraint
-- ("ck_entry_balanced"/"ck_entry_nonzero"/"ck_line_one_side")/UNIQUE nhu tai lieu. CO 2 DIEM LECH
-- SO VOI DDL CHU IN GOC, CA 2 DEU BAT BUOC VE MAT KY THUAT (da kiem chung thuc te tren Postgres
-- 18.7, KHONG phai lua chon tuy y) -- xem comment chi tiet ngay canh tung diem trong file nay +
-- muc Infrastructure trong src/README.md:
--  1. PRIMARY KEY/UNIQUE cua ledger_event phai THEM cot partition key (day_index) -- yeu cau cung
--     cua Postgres cho MOI bang PARTITION BY.
--  2. journal_entry THEM cot day_index (denormalize tu ledger_event) de co the dung FK composite
--     (event_id, day_index) -> ledger_event(event_id, day_index) -- Postgres khong cho FK toi 1
--     cot don le cua bang partition khi khoa duy nhat la CAP (event_id, day_index).
--
-- [DEC-094 -- QUYET DINH KY THUAT DOI TU LUOT TRUOC] Luot truoc da dung "REVOKE UPDATE, DELETE ...
-- FROM capitalpulse_app" de bat buoc tang 1 immutable, roi phat hien REVOKE nay lam MOI insert vao
-- journal_line loi "42501 permission denied" (co che FK check cua Postgres tu khoa dong cha bang
-- "FOR KEY SHARE", can quyen UPDATE tren bang do) -- nen da tam BO 2 FK (journal_entry.event_id ->
-- ledger_event, journal_line.entry_id -> journal_entry) de ne xung dot, chi dam bao thu tu INSERT
-- dung o tang Application. Dieu phoi vien da can nhac va CHOT phuong an chac hon cho dai han: DUNG
-- TRIGGER "BEFORE UPDATE OR DELETE ... RAISE EXCEPTION" thay REVOKE. Ly do chon trigger thay REVOKE:
--  - REVOKE theo role chi chan dung 1 role cu the -- ai ket noi bang role khac (hoac superuser) van
--    UPDATE/DELETE duoc, la lo hong am tham ve lau dai, kho audit.
--  - TRIGGER chan o MUC BANG, ap dung cho MOI role (tru khi ai do CO Y disable trigger -- hanh dong
--    do tu no da la dau hieu bat thuong, de audit hon REVOKE bi bypass am tham bang role khac).
--  - QUAN TRONG NHAT: trigger KHONG anh huong co che FK check noi bo cua Postgres, vi FK check dung
--    SELECT ... FOR KEY SHARE (mot cau lock, KHONG phai 1 cau UPDATE SQL thuc su) nen KHONG lam
--    trigger "BEFORE UPDATE" cua ta kich hoat -- giu duoc CA 2 FK ma khong xung dot, khac REVOKE
--    (REVOKE chan ca FOR KEY SHARE vi no can quyen UPDATE tren bang).
-- Da kiem chung thuc te lai tu dau (DROP toan bo + chay migration sach) truoc khi chot phuong an nay
-- -- xem ket qua test trong src/README.md.
--
-- Tang 1 (ledger_event/journal_entry/journal_line) la BAT BIEN, append-only -- khong UPDATE/DELETE,
-- cuong che boi trigger reject_mutation() duoi day, KHONG con boi REVOKE privilege.
-- Tang 2 (account_balance_daily) la PROJECTION, co the DROP va rebuild tu tang 1.

-- ===== TANG 1: BAT BIEN =====
--
-- [LECH SO VOI DDL GOC Sec 5.3 -- BAT BUOC VE MAT KY THUAT, da kiem chung thuc te luc code, xem
-- bao cao ban giao]: tai lieu goc viet "event_id BIGSERIAL PRIMARY KEY" (1 cot) va
-- "UNIQUE (company_id, idempotency_key)" (2 cot). Postgres THAT (18.7) tu choi ca hai voi loi
-- "0A000 unique constraint on partitioned table must include all partitioning columns" NGAY LUC
-- CREATE TABLE -- day la rang buoc cung cua Postgres cho MOI bang co PARTITION BY (khong co cach
-- nao vuot qua ma van giu PARTITION BY RANGE (day_index) nhu yeu cau nhiem vu): unique/primary key
-- constraint tren bang partition PHAI chua cot partition key. Sua bang cach THEM day_index vao ca
-- PRIMARY KEY va UNIQUE -- KHONG doi nghia nghiep vu, vi idempotency_key da nhung tick trong chinh
-- noi dung ('{tick}:{system}:{entityId}:{seq}'), va tick xac dinh day_index 1-1 (GameCalendar,
-- CapitalPulse.Sim/Domain/Time/GameCalendar.cs) -- nen 2 ban ghi cung company_id+idempotency_key
-- LUON cung day_index trong thuc te, them cot nay vao UNIQUE khong lam yeu di bat bien chong trung
-- lap, chi la yeu cau cau truc cua Postgres. PRIMARY KEY (event_id, day_index) nay DONG THOI la
-- "khoa duy nhat" lam DICH cho FK composite cua journal_entry (xem duoi).
CREATE TABLE ledger_event (
    event_id         BIGSERIAL,
    company_id       INTEGER NOT NULL,
    tick             INTEGER NOT NULL,
    day_index        INTEGER NOT NULL,
    event_type       TEXT    NOT NULL,     -- 'SaleViaApp', 'GoodsReceived', 'PayrollAccrued', ...
    payload          JSONB   NOT NULL,     -- chi tiet nghiep vu, de truy nguyen
    idempotency_key  TEXT    NOT NULL,     -- '{tick}:{system}:{entityId}:{seq}'
    created_tick     INTEGER NOT NULL,
    CONSTRAINT pk_ledger_event PRIMARY KEY (event_id, day_index),
    CONSTRAINT uq_ledger_idem UNIQUE (company_id, day_index, idempotency_key)
) PARTITION BY RANGE (day_index);          -- partition theo thang game

-- [DEV-ONLY] 3 partition mau duoi day CHI de co the INSERT vao ledger_event khi chay migration +
-- integration test tren may dev (PARTITION BY RANGE bat buoc phai co it nhat 1 partition con moi
-- INSERT duoc, Postgres se tu bao loi "no partition of relation found for row" neu thieu). Gateway/
-- SimHost THAT (chua code o lan nay) se tu tao partition moi theo lich (vi du dau moi thang game,
-- truoc khi thang do bat dau) qua mot job rieng -- KHONG dua vao 3 partition mau nay cho production.
-- day_index=0 la ngay dau game (xem GameCalendar.DaysPerGameMonth=30, src/CapitalPulse.Sim).
CREATE TABLE ledger_event_dev_month1 PARTITION OF ledger_event
    FOR VALUES FROM (0) TO (30);
CREATE TABLE ledger_event_dev_month2 PARTITION OF ledger_event
    FOR VALUES FROM (30) TO (60);
-- Partition DEFAULT bat moi day_index ngoai 2 khoang tren, de dev/test khong bi chan boi thieu
-- partition trong luc chua co job tao partition theo lich. Mot khi co partition cu the trung
-- khoang, Postgres tu dinh tuyen vao partition cu the do, khong vao DEFAULT.
CREATE TABLE ledger_event_dev_default PARTITION OF ledger_event DEFAULT;

-- [LECH SO VOI DDL GOC Sec 5.3 -- BAT BUOC VE MAT KY THUAT, DA KHOI PHUC FK luot nay, xem DEC-094
-- o dau file]: tai lieu goc viet "event_id BIGINT NOT NULL REFERENCES ledger_event(event_id)". Vi
-- ledger_event la bang PARTITION BY RANGE voi khoa duy nhat la CAP (event_id, day_index) (xem ly
-- do o tren), Postgres KHONG cho FK chi tham chieu 1 cot event_id don le toi bang partition ("there
-- is no unique constraint matching given keys"). Giai phap: THEM cot day_index (denormalize tu
-- ledger_event, CHAP NHAN DUOC -- day la pattern chuan khi FK vao bang partition) vao chinh
-- journal_entry, roi dung FK COMPOSITE (event_id, day_index) -> ledger_event(event_id, day_index).
-- Luot truoc da thu nghiem rieng cach nay thanh cong (bang xac minh rieng) nhung CHUA ap dung vi
-- REVOKE UPDATE con xung dot voi FK check cua journal_line (xem diem duoi) -- nay REVOKE da duoc
-- thay bang trigger (DEC-094) nen ap dung lai FK composite nay, khong con xung dot.
CREATE TABLE journal_entry (
    entry_id         BIGSERIAL PRIMARY KEY,
    event_id         BIGINT  NOT NULL,
    day_index        INTEGER NOT NULL,       -- [MOI, denormalize tu ledger_event] -- xem comment tren
    company_id       INTEGER NOT NULL,
    tick             INTEGER NOT NULL,
    memo             TEXT    NOT NULL,
    total_debit_vnd  BIGINT  NOT NULL,
    total_credit_vnd BIGINT  NOT NULL,
    -- BAT BIEN CUNG MUC DATABASE, khong chi trong code (Sec 6.4, lop phong thu L5):
    CONSTRAINT ck_entry_balanced CHECK (total_debit_vnd = total_credit_vnd),
    CONSTRAINT ck_entry_nonzero  CHECK (total_debit_vnd > 0),
    CONSTRAINT fk_journal_entry_event FOREIGN KEY (event_id, day_index)
        REFERENCES ledger_event (event_id, day_index)
);

-- [KHOI PHUC FK luot nay, xem DEC-094 o dau file]: tai lieu goc viet
-- "entry_id BIGINT NOT NULL REFERENCES journal_entry(entry_id)". Luot truoc da BO FK nay vi REVOKE
-- UPDATE tren journal_entry (luc do dung de bao ve bat bien immutable) lam MOI insert vao
-- journal_line loi "42501 permission denied cho table journal_entry" -- co che kiem tra FK cua
-- Postgres tu dong khoa dong cha bang "FOR KEY SHARE", can quyen UPDATE tren bang do, ma quyen nay
-- da bi REVOKE. Nay da doi sang dung TRIGGER (duoi day) thay REVOKE de bao ve immutable -- trigger
-- KHONG can quyen UPDATE cua role va KHONG bi kich hoat boi FOR KEY SHARE (khong phai 1 cau UPDATE
-- SQL thuc su) -- nen phuc hoi lai FK binh thuong nay khong con xung dot.
CREATE TABLE journal_line (
    entry_id     BIGINT  NOT NULL REFERENCES journal_entry(entry_id),
    line_no      SMALLINT NOT NULL,
    account_code INTEGER NOT NULL REFERENCES account(account_code),
    debit_vnd    BIGINT  NOT NULL DEFAULT 0,
    credit_vnd   BIGINT  NOT NULL DEFAULT 0,
    store_id     INTEGER,                  -- cost center dimension
    channel_id   INTEGER,
    menu_item_id INTEGER,
    PRIMARY KEY (entry_id, line_no),
    CONSTRAINT ck_line_one_side CHECK (
        (debit_vnd > 0 AND credit_vnd = 0) OR (credit_vnd > 0 AND debit_vnd = 0)
    )
);

-- [DEC-094 -- bao ve immutable bang TRIGGER, KHONG con bang REVOKE privilege, xem giai thich day du
-- o dau file]. Mot ham PL/pgSQL dung chung cho ca 3 bang tang 1 -- raise exception ro rang (khac
-- loi quyen 42501 chung cua REVOKE, de phan biet "co y chan immutable" voi "thieu quyen DB thong
-- thuong" khi doc log/test).
CREATE FUNCTION reject_mutation() RETURNS TRIGGER AS $$
BEGIN
    RAISE EXCEPTION 'Ledger is append-only: UPDATE/DELETE forbidden on %', TG_TABLE_NAME;
END;
$$ LANGUAGE plpgsql;

-- Trigger tren CHINH bang partition ledger_event -- Postgres (tu ban 11) tu dong "nhan ban" trigger
-- nay xuong MOI partition con (ke ca partition tao sau nay), khong can khai bao rieng tung
-- partition.
CREATE TRIGGER trg_ledger_event_no_mutation
    BEFORE UPDATE OR DELETE ON ledger_event
    FOR EACH ROW EXECUTE FUNCTION reject_mutation();

CREATE TRIGGER trg_journal_entry_no_mutation
    BEFORE UPDATE OR DELETE ON journal_entry
    FOR EACH ROW EXECUTE FUNCTION reject_mutation();

CREATE TRIGGER trg_journal_line_no_mutation
    BEFORE UPDATE OR DELETE ON journal_line
    FOR EACH ROW EXECUTE FUNCTION reject_mutation();

-- KHONG con REVOKE UPDATE/DELETE o day (da bo, xem DEC-094). Quyen cua app user van la INSERT +
-- SELECT tren thuc te (khong co business logic nao con UPDATE/DELETE tang 1), nhung gio bat bien
-- duoc cuong che boi trigger tren -- ap dung cho MOI role ket noi, khong chi 1 role cu the.

-- ===== TANG 2: PROJECTION (co the DROP va rebuild) =====
CREATE TABLE account_balance_daily (
    company_id    INTEGER NOT NULL,
    day_index     INTEGER NOT NULL,
    account_code  INTEGER NOT NULL,
    opening_vnd   BIGINT  NOT NULL,
    debit_vnd     BIGINT  NOT NULL,
    credit_vnd    BIGINT  NOT NULL,
    closing_vnd   BIGINT  NOT NULL,
    PRIMARY KEY (company_id, day_index, account_code)
);
CREATE INDEX ix_abd_account ON account_balance_daily (company_id, account_code, day_index);
