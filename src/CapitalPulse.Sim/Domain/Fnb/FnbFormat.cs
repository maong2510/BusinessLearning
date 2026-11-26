namespace CapitalPulse.Sim.Domain.Fnb;

/// <summary>
/// 5 dinh dang F&amp;B + 1 baseline "Khac/Tu do" (Scope Change Brief #07, DEC-080/081;
/// 04_technical_architecture_spec.md Sec 18.1 FNB_FORMAT.code: Lau|NuocCafe|AnVat|QuanCom|
/// PhoVanPhong|KhacTuDo). Ten enum tieng Anh theo dung yeu cau nhiem vu ban giao lan nay.
/// Chon 1 LAN LUC THANH LAP, khong doi sau do (DEC-080) -- xem FnbFormatAssignment.
/// </summary>
public enum FnbFormat
{
    /// <summary>Quan lau. deliverySuitability = Thap (DEC-082).</summary>
    HotPot = 0,

    /// <summary>Quan nuoc / Ca phe. deliverySuitability = Cao.</summary>
    Beverage = 1,

    /// <summary>Quan an vat (kiosk/xe day). deliverySuitability = Cao.</summary>
    StreetSnack = 2,

    /// <summary>Quan com. deliverySuitability = Trung binh-Cao.</summary>
    RiceMeal = 3,

    /// <summary>Pho van phong. deliverySuitability = Trung binh-Cao.</summary>
    OfficePho = 4,

    /// <summary>Khac/Tu do -- baseline goc kich_ban_game.md, khong rang buoc them (DEC-080/087).
    /// Moi Company F&amp;B da ton tai truoc Brief #07 duoc gan dinh dang nay qua migration, KHONG
    /// hoi to so lieu (DEC-087).</summary>
    Freeform = 5,
}

/// <summary>Nhan dinh huong deliverySuitability (DEC-081/082) -- anh huong CACH DOC, khong phai he
/// so nhan thang vao CM (xem 01_economic_model_spec.md Sec 17.1 "He qua thiet ke truc tiep").</summary>
public enum DeliverySuitability
{
    Low = 0,
    Medium = 1,
    High = 2,
}
