using PostService.CommonTypes;

namespace PostService.Models;

/// <summary>Модель бізнес-логіки: поштове відправлення.</summary>
public class Posting
{
    /// <summary>Унікальний ідентифікатор запису.</summary>
    public int Id { get; set; }

    /// <summary>Відправник.</summary>
    public string From { get; set; } = string.Empty;

    /// <summary>Отримувач.</summary>
    public string To { get; set; } = string.Empty;

    /// <summary>Короткий опис вмісту.</summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>Спосіб доставки.</summary>
    public DeliveryType DeliveryType { get; set; }

    /// <summary>Вага, кг.</summary>
    public float Weight { get; set; }

    /// <summary>Ширина, см.</summary>
    public int Width { get; set; }

    /// <summary>Висота, см.</summary>
    public int Height { get; set; }

    /// <summary>Довжина (глибина), см.</summary>
    public int Depth { get; set; }

    /// <summary>Оголошена цінність, грн (необов'язково).</summary>
    public float? Value { get; set; }

    /// <summary>Вартість пересилання, грн.</summary>
    public float Price { get; set; }

    /// <summary>Час створення запису (UTC).</summary>
    public DateTime CreatedAt { get; set; }
}
