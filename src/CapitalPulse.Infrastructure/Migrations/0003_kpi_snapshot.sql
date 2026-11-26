-- 0003_kpi_snapshot.sql
-- Nguon: docs/phase1/04_technical_architecture_spec.md Sec 5.4 "Schema KpiSnapshot (time-series)".
-- Chep DUNG toan bo danh sach cot cua bang kpi_snapshot (doc het muc 5.4 truoc khi viet, dung yeu
-- cau nhiem vu) -- KHONG rut gon, KHONG them cot ngoai tai lieu.
--
-- Ghi chu thiet ke quan trong (giu nguyen y tai lieu, KHONG thuc thi o migration nay vi anh huong
-- NULL-ability/kieu du lieu):
--  * Moi KPI dan xuat duoc luu kem CA tu so va mau so (vi du new_customers + marketing_spend_vnd
--    canh cac_vnd) -- da the hien dung trong danh sach cot duoi, khong gop lai.
--  * KPI khong xac dinh duoc luu NULL, khong luu 0 (dol_bps, runway_tenth_months, cac_vnd, ltv_vnd,
--    ltv_cac_ratio_bps, cac_payback_tenth_mo, roic_bps, burn_multiple_bps, enterprise_value_vnd --
--    TAT CA cac cot nay KHONG co NOT NULL, dung y tai lieu, de phan biet "khong xac dinh" voi "0").
--  * ruleset_version luu tung dong de biet dong do tinh theo luat nao khi ruleset doi giua ky.

CREATE TABLE kpi_snapshot (
    company_id             INTEGER NOT NULL,
    tick                   INTEGER NOT NULL,
    period_kind            SMALLINT NOT NULL,   -- 1=Day 2=Week 3=Month 4=Quarter
    period_index           INTEGER NOT NULL,
    ruleset_version        TEXT    NOT NULL,    -- de biet snapshot nay tinh theo luat nao

    revenue_vnd            BIGINT NOT NULL,
    revenue_deduction_vnd  BIGINT NOT NULL,     -- giam gia, voucher
    cogs_vnd               BIGINT NOT NULL,
    variable_cost_vnd      BIGINT NOT NULL,     -- COGS + bao bi + hoa hong + thuong/don
    total_cm_vnd           BIGINT NOT NULL,
    cm_ratio_bps           INTEGER NOT NULL,
    units_sold             BIGINT NOT NULL,
    cm_per_unit_vnd        BIGINT NOT NULL,
    fixed_cost_vnd         BIGINT NOT NULL,     -- thue + luong cung + khau hao + lai vay
    bep_units              BIGINT NOT NULL,
    bep_revenue_vnd        BIGINT NOT NULL,
    ebit_vnd               BIGINT NOT NULL,
    net_income_vnd         BIGINT NOT NULL,
    dol_bps                INTEGER,             -- NULL khi EBIT = 0

    dio_tenth_days         INTEGER NOT NULL,
    dso_tenth_days         INTEGER NOT NULL,
    dpo_tenth_days         INTEGER NOT NULL,
    ccc_tenth_days         INTEGER NOT NULL,
    working_capital_vnd    BIGINT NOT NULL,

    ocf_vnd                BIGINT NOT NULL,
    capex_vnd              BIGINT NOT NULL,
    fcf_vnd                BIGINT NOT NULL,
    net_burn_vnd           BIGINT NOT NULL,
    cash_balance_vnd       BIGINT NOT NULL,
    runway_tenth_months    INTEGER,             -- NULL khi net_burn <= 0 (khong dot tien)

    opportunity_cost_vnd   BIGINT NOT NULL,
    economic_profit_vnd    BIGINT NOT NULL,

    new_customers          INTEGER NOT NULL,
    marketing_spend_vnd    BIGINT NOT NULL,
    cac_vnd                BIGINT,              -- NULL khi new_customers = 0
    aov_vnd                BIGINT NOT NULL,
    purchase_freq_centi    INTEGER NOT NULL,    -- lan/thang x100
    lifespan_tenth_months  INTEGER NOT NULL,
    ltv_vnd                BIGINT,
    ltv_cac_ratio_bps      INTEGER,
    cac_payback_tenth_mo   INTEGER,

    nopat_vnd              BIGINT NOT NULL,
    invested_capital_vnd   BIGINT NOT NULL,
    roic_bps               INTEGER,
    wacc_bps               INTEGER NOT NULL,
    burn_multiple_bps      INTEGER,
    enterprise_value_vnd   BIGINT,              -- chi tinh o period_kind = Quarter

    PRIMARY KEY (company_id, period_kind, period_index)
);

-- Phase 3: hypertable Timescale -- CAN extension "timescaledb" (chua cai o Postgres 18 local lan
-- nay, xem src/README.md "can xac nhan lai"/rui ro). KHONG thuc thi o migration nay de tranh loi
-- "extension timescaledb does not exist" tren moi truong dev hien tai; bang van la bang Postgres
-- thuong (khong partition), van dung duoc cho M0/M1.
-- SELECT create_hypertable('kpi_snapshot', 'tick', chunk_time_interval => 43200);
