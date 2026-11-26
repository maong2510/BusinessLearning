// Tat ca test trong assembly nay dung CHUNG 1 Postgres dev database thuc (xem .env.local) va goi
// EnsureMigratedAsync() (chay migration idempotent) o dau moi test -- chay song song nhieu test
// CLASS (xUnit mac dinh parallelize theo collection/class) gay race condition THUC khi 2 ket noi
// cung chay CREATE TABLE/REVOKE cho CUNG 1 migration file chua duoc ghi nhan vao schema_migrations
// (da quan sat truc tiep: "duplicate key value violates unique constraint pg_class_relname_nsp_index"
// va loi permission tam thoi). Tat parallelization o MUC ASSEMBLY de moi test chay noi tiep, dung
// quy uoc cho integration test dung chung 1 tai nguyen ben ngoai (DB), KHONG lien quan gi den
// determinism cua Simulation Core (Sec 3.2 D-06) -- day la rang buoc cua MOI TRUONG TEST, khong
// phai cua Domain/Application.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
