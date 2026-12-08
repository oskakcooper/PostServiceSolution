namespace PostService.CommonTypes;

/// <summary>
/// Правила PostService для даних поштового відправлення.
/// Використовуються і сервером (перевірка в бізнес-логіці), і клієнтами (перевірка у формах).
/// </summary>
public static class PostingRules
{
    /// <summary>Мінімальна довжина імені відправника / отримувача.</summary>
    public const int NameMinLength = 2;

    /// <summary>Максимальна довжина імені відправника / отримувача.</summary>
    public const int NameMaxLength = 100;

    /// <summary>Максимальна довжина опису вмісту.</summary>
    public const int ContentMaxLength = 200;

    /// <summary>Максимальна вага відправлення, кг.</summary>
    public const float MaxWeight = 1000f;

    /// <summary>Максимальна вага для доставки до відділення, кг.</summary>
    public const float MaxDepartmentWeight = 30f;

    /// <summary>Максимальний розмір будь-якої сторони, см.</summary>
    public const int MaxSize = 300;

    /// <summary>Повертає назву способу доставки українською.</summary>
    public static string Title(DeliveryType type) => type switch
    {
        DeliveryType.Department => "До відділення",
        DeliveryType.Courier => "Кур'єрська доставка",
        DeliveryType.ExpressCourier => "Експрес-кур'єрська доставка",
        _ => type.ToString()
    };
}
