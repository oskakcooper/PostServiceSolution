using System.Text.Json.Serialization;
using PostService.CommonTypes;

namespace PostService.Dtos;

/// <summary>Дані нового відправлення, які надсилає клієнт (без Id і CreatedAt).</summary>
public class PostingPostDto
{
    /// <summary>Відправник (2–100 символів).</summary>
    public string From { get; set; } = string.Empty;

    /// <summary>Отримувач (2–100 символів).</summary>
    public string To { get; set; } = string.Empty;

    /// <summary>Опис вмісту (до 200 символів).</summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>Спосіб доставки: 0 — до відділення, 1 — кур'єр, 2 — експрес-кур'єр.</summary>
    public DeliveryType DeliveryType { get; set; }

    /// <summary>Вага, кг (більше 0; до відділення — не більше 30).</summary>
    public float Weight { get; set; }

    /// <summary>Ширина, см (1–300).</summary>
    public int Width { get; set; }

    /// <summary>Висота, см (1–300).</summary>
    public int Height { get; set; }

    /// <summary>Довжина, см (1–300).</summary>
    public int Depth { get; set; }

    /// <summary>Оголошена цінність, грн (необов'язково, не від'ємна).</summary>
    public float? Value { get; set; }

    /// <summary>Вартість пересилання, грн (не від'ємна).</summary>
    public float Price { get; set; }
}

/// <summary>Дані для редагування відправлення: ті самі поля плюс Id наявного запису.</summary>
public class PostingPutDto : PostingPostDto
{
    /// <summary>Ідентифікатор відправлення, яке редагується.</summary>
    [JsonPropertyOrder(-1)]
    public int Id { get; set; }
}

/// <summary>Відправлення у відповіді сервера: усі поля, включно з Id і CreatedAt.</summary>
public class PostingGetDto : PostingPutDto
{
    /// <summary>Час створення запису (UTC).</summary>
    [JsonPropertyOrder(1)]
    public DateTime CreatedAt { get; set; }
}
