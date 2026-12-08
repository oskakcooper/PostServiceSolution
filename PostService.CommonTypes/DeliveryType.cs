namespace PostService.CommonTypes;

/// <summary>Спосіб доставки поштового відправлення.</summary>
public enum DeliveryType
{
    /// <summary>Доставка до відділення.</summary>
    Department = 0,

    /// <summary>Кур'єрська доставка.</summary>
    Courier = 1,

    /// <summary>Експрес-кур'єрська доставка.</summary>
    ExpressCourier = 2
}
