using CapitalPulse.Sim.Domain.Primitives;

namespace CapitalPulse.Sim.Domain.Ordering;

/// <summary>
/// Phien ban toi gian cua CUSTOMER_ORDER (04_technical_architecture_spec.md Sec 5.1/18.2) -- CHI
/// du truong can de minh hoa <see cref="OrderChannel"/> la 1 field tren don hang. Day KHONG phai
/// toan bo Data Dictionary CUSTOMER_ORDER (gom SKU, so luong, khuyen mai, combo -- thuoc OrderSystem
/// M-11, chua code o lan nay, xem src/README.md).
/// </summary>
public sealed record Order(
    int OrderId,
    int CompanyId,
    int StoreId,
    OrderChannel Channel,
    Money NetPrice,
    int PlacedAtTick);
