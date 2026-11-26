-- 0001_chart_of_accounts.sql
-- Nguon: docs/phase1/04_technical_architecture_spec.md Sec 6.1 "He thong tai khoan (Chart of
-- Accounts)" (ban day du ~46 tai khoan khung Thong tu 200/VAS rut gon) + AccountMeta record (cung
-- Sec 6.1, ngay sau enum AccountCode) quy dinh cac truong metadata: NormalSide, CostBehavior,
-- IsCashAccount, IsContra, IsPledgeable, DefaultLtvBps.
--
-- DOI CHIEU 2 NGUON (yeu cau nhiem vu): da doi chieu toan bo 15 gia tri enum trong
-- src/CapitalPulse.Sim/Domain/Ledger/AccountCode.cs (tap con dung cho LedgerSystem.PostFnbSale)
-- voi bang Sec 6.1 duoi day -- CA 15 KHOP TUYET DOI ve ma so (vi du Cash=1111, ChannelCommission=
-- 6412, PaymentProcessingFee=6413, ShippingExpenseMerchant=6414...), KHONG lech. AccountCode.cs
-- chi la TAP CON (15/46) vi code hien tai moi dung den 1 use-case "ghi so 1 don ban F&B"; bang
-- `account` o day nap DAY DU 46 tai khoan cua Sec 6.1 de journal_line (migration 0002) co the
-- tham chieu FK toi BAT KY tai khoan nao trong Chart of Accounts chinh thuc, khong chi 15 tai
-- khoan code dang dung -- tranh phai sua migration mot lan nua khi AccountCode.cs duoc mo rong o
-- cac lan code sau (Payroll/Loan/Rent/Tax, xem "Da CHUA code" trong src/README.md).
--
-- KHONG them cot nao ngoai AccountMeta record da chot trong tai lieu.

CREATE TABLE account (
    account_code     INTEGER     PRIMARY KEY,
    name_vi          TEXT        NOT NULL,
    account_type     TEXT        NOT NULL
        CHECK (account_type IN ('Asset', 'Liability', 'Equity', 'Revenue', 'Expense')),
    normal_side      SMALLINT    NOT NULL
        CHECK (normal_side IN (1, -1)),              -- +1 = Debit, -1 = Credit
    cost_behavior    TEXT        NOT NULL
        CHECK (cost_behavior IN ('NotApplicable', 'Variable', 'Fixed', 'Mixed', 'Financing')),
    is_cash_account  BOOLEAN     NOT NULL DEFAULT FALSE,   -- de dung OCF truc tiep
    is_contra        BOOLEAN     NOT NULL DEFAULT FALSE,
    is_pledgeable    BOOLEAN     NOT NULL DEFAULT FALSE,   -- DEC-054: co the lam the chap khong
    default_ltv_bps  INTEGER     NOT NULL DEFAULT 0        -- DEC-055: 0 neu is_pledgeable = FALSE
        CHECK (default_ltv_bps >= 0 AND default_ltv_bps <= 10000)
);

COMMENT ON TABLE account IS
    'Chart of Accounts chinh thuc (Sec 6.1). Tang goc de journal_line FK toi -- KHONG UPDATE/DELETE '
    'trong van hanh binh thuong (them tai khoan moi = them dong moi, khong doi ma da cap).';

-- ===== TAI SAN (Asset) — normal_side mac dinh +1 (Debit), tru 2 dong contra-asset =====
INSERT INTO account (account_code, name_vi, account_type, normal_side, cost_behavior, is_cash_account, is_contra, is_pledgeable, default_ltv_bps) VALUES
    (1111, 'Tien mat tai ket',                 'Asset', 1, 'NotApplicable', TRUE,  FALSE, FALSE, 0),
    (1121, 'Tien gui ngan hang',                'Asset', 1, 'NotApplicable', TRUE,  FALSE, FALSE, 0),
    (1311, 'Phai thu -- ung dung giao hang',    'Asset', 1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (1312, 'Phai thu -- khach doanh nghiep',    'Asset', 1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (1421, 'Tien thue tra truoc',               'Asset', 1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (2441, 'Tien coc mat bang (dai han)',       'Asset', 1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (1561, 'Nguyen lieu ton kho',               'Asset', 1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (1562, 'Bao bi',                            'Asset', 1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    -- [GIA DINH] IsPledgeable=TRUE theo dung mo ta van ban Sec 6.1 ("FixedAssetFitOut/
    -- FixedAssetEquipment da khau hao duoi mot nguong ... duoc danh IsPledgeable=TRUE"); nguong
    -- khau hao cu the (vi du 50%) VA default_ltv_bps THUC (tu CSV config PE4 theo Sec 1.4) CHUA co
    -- gia tri chinh thuc -- de 0 tam, CAN Chuyen gia Kinh te/BA xac nhan lai truoc khi LoanSystem
    -- (G2 gate) dung so nay de tinh han muc vay. Xem src/README.md muc "can xac nhan lai".
    (2111, 'TSCD -- thiet bi',                  'Asset', 1, 'NotApplicable', FALSE, FALSE, TRUE,  0),
    (2112, 'TSCD -- xay dung/noi that',         'Asset', 1, 'NotApplicable', FALSE, FALSE, TRUE,  0),
    (2141, 'Khau hao luy ke (contra-asset)',    'Asset', -1, 'NotApplicable', FALSE, TRUE,  FALSE, 0);

-- ===== NO PHAI TRA (Liability) — normal_side -1 (Credit) =====
INSERT INTO account (account_code, name_vi, account_type, normal_side, cost_behavior, is_cash_account, is_contra, is_pledgeable, default_ltv_bps) VALUES
    (3311, 'Phai tra nguoi ban',                'Liability', -1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (3341, 'Phai tra nguoi lao dong',           'Liability', -1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (3383, 'Bao hiem phai tra',                 'Liability', -1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (3351, 'Dien nuoc phai tra',                'Liability', -1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (3411, 'Vay ngan han',                      'Liability', -1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (3412, 'Thau chi',                          'Liability', -1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (3418, 'Vay nong',                          'Liability', -1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (3352, 'Lai vay phai tra',                  'Liability', -1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (3331, 'Thue phai tra',                     'Liability', -1, 'NotApplicable', FALSE, FALSE, FALSE, 0);

-- ===== VON CHU SO HUU (Equity) — normal_side -1 (Credit), tru DividendPaid (contra-equity) =====
INSERT INTO account (account_code, name_vi, account_type, normal_side, cost_behavior, is_cash_account, is_contra, is_pledgeable, default_ltv_bps) VALUES
    (4111, 'Von gop chu so huu',                'Equity', -1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (4112, 'Von gop nha dau tu',                'Equity', -1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (4211, 'Loi nhuan giu lai',                  'Equity', -1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (4212, 'Co tuc da chia (contra-equity)',     'Equity', 1,  'NotApplicable', FALSE, TRUE,  FALSE, 0);

-- ===== DOANH THU (Revenue) — normal_side -1 (Credit), tru SalesDiscount (contra-revenue) =====
INSERT INTO account (account_code, name_vi, account_type, normal_side, cost_behavior, is_cash_account, is_contra, is_pledgeable, default_ltv_bps) VALUES
    (5111, 'Doanh thu tai quan',                 'Revenue', -1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (5112, 'Doanh thu mang di',                  'Revenue', -1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (5113, 'Doanh thu kenh App',                 'Revenue', -1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (5114, 'Doanh thu B2B',                      'Revenue', -1, 'NotApplicable', FALSE, FALSE, FALSE, 0),
    (5211, 'Giam gia hang ban (contra-revenue)', 'Revenue', 1,  'NotApplicable', FALSE, TRUE,  FALSE, 0),
    (7111, 'Thu nhap khac (thanh ly tai san...)','Revenue', -1, 'NotApplicable', FALSE, FALSE, FALSE, 0);

-- ===== CHI PHI (Expense) — normal_side +1 (Debit) =====
-- CostBehavior cho Cogs/ChannelCommission/PaymentProcessingFee/ShippingExpenseMerchant =
-- 'Variable' dung theo comment "<-- BIEN PHI, vao CM" ngay trong enum goc Sec 6.1. PackagingExpense/
-- SpoilageExpense cung 'Variable' -- khong co comment "<--" truc tiep tren 2 dong nay trong enum,
-- nhung CA 2 la so hang cua cong thuc CM da CHOT CHINH THUC (01_economic_model_spec.md Sec 17.2,
-- da code trong Domain/Economics/MarginBasedCalculator.cs: c_pack,ch va psi*c_ing deu tru truc
-- tiep vao CM) -- gan 'Variable' la suy dien truc tiep tu cong thuc da duyet, KHONG phai gia dinh
-- moi.
INSERT INTO account (account_code, name_vi, account_type, normal_side, cost_behavior, is_cash_account, is_contra, is_pledgeable, default_ltv_bps) VALUES
    (6321, 'Gia von hang ban',                   'Expense', 1, 'Variable',      FALSE, FALSE, FALSE, 0),
    (6322, 'Chi phi bao bi',                     'Expense', 1, 'Variable',      FALSE, FALSE, FALSE, 0),
    (6323, 'Hao hut/hu hong',                     'Expense', 1, 'Variable',      FALSE, FALSE, FALSE, 0),
    (6412, 'Hoa hong App',                        'Expense', 1, 'Variable',      FALSE, FALSE, FALSE, 0),
    (6413, 'Phi xu ly thanh toan/nen tang giao hang', 'Expense', 1, 'Variable',  FALSE, FALSE, FALSE, 0),
    (6414, 'Chi phi van chuyen quan tu chiu',     'Expense', 1, 'Variable',      FALSE, FALSE, FALSE, 0),
    -- [GIA DINH] 6 dong duoi day KHONG co comment CostBehavior ro rang trong enum goc Sec 6.1 (chi
    -- co <-- DINH PHI/<-- MIXED/<-- FINANCING cho 5 dong khac, xem duoi). Tam dat 'Fixed' theo quy
    -- uoc ke toan chi phi van hanh pho thong (ngan sach theo ky, khong ti le truc tiep theo tung
    -- don hang) -- CAN Chuyen gia Kinh te xac nhan lai, dac biet MarketingExpense (co the la
    -- campaign-based, khong hoan toan Fixed) va UtilitiesExpense (quasi-variable theo san luong).
    (6418, 'Quang cao, voucher',                  'Expense', 1, 'Fixed',         FALSE, FALSE, FALSE, 0),
    (6424, 'Bao hiem (nhan vien)',                'Expense', 1, 'Fixed',         FALSE, FALSE, FALSE, 0),
    (6428, 'Dien nuoc',                           'Expense', 1, 'Fixed',         FALSE, FALSE, FALSE, 0),
    (6429, 'Sua chua thiet bi',                   'Expense', 1, 'Fixed',         FALSE, FALSE, FALSE, 0),
    -- Cac dong co comment CostBehavior ro rang trong enum goc:
    (6427, 'Tien thue mat bang',                  'Expense', 1, 'Fixed',         FALSE, FALSE, FALSE, 0),  -- <-- DINH PHI
    (6421, 'Luong cung',                          'Expense', 1, 'Fixed',         FALSE, FALSE, FALSE, 0),  -- ten da ham y Fixed
    (6423, 'Luong gio part-time',                 'Expense', 1, 'Mixed',         FALSE, FALSE, FALSE, 0),  -- <-- MIXED/step-fixed (Sua Vong 2)
    (6425, 'Khau hao',                            'Expense', 1, 'Fixed',         FALSE, FALSE, FALSE, 0),  -- <-- DINH PHI
    (6351, 'Lai vay',                              'Expense', 1, 'Financing',     FALSE, FALSE, FALSE, 0),  -- <-- FINANCING (Sua Vong 2, KHONG phai Fixed)
    -- [GIA DINH] OtherExpense la chi phi khac/bat thuong (lo thanh ly...), khong thuoc CM lan FC
    -- hoat dong thuong xuyen -> NotApplicable, khong gom vao bat ky mau so BEP nao.
    (8111, 'Chi phi khac (lo thanh ly...)',       'Expense', 1, 'NotApplicable', FALSE, FALSE, FALSE, 0);
