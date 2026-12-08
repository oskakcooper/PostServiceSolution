using PostService.Dtos;
using PostService.Models;

namespace PostService.Mappings;

/// <summary>Перетворення між моделлю бізнес-логіки Posting і класами дата-контракту.</summary>
public static class PostingMapper
{
    /// <summary>Вхідний DTO створення → модель Posting.</summary>
    public static Posting ToPosting(PostingPostDto dto) => new()
    {
        From = dto.From.Trim(),
        To = dto.To.Trim(),
        Content = dto.Content.Trim(),
        DeliveryType = dto.DeliveryType,
        Weight = dto.Weight,
        Width = dto.Width,
        Height = dto.Height,
        Depth = dto.Depth,
        Value = dto.Value,
        Price = dto.Price
    };

    /// <summary>Вхідний DTO редагування → модель Posting (з Id).</summary>
    public static Posting ToPosting(PostingPutDto dto)
    {
        var posting = ToPosting((PostingPostDto)dto);
        posting.Id = dto.Id;
        return posting;
    }

    /// <summary>Модель Posting → DTO відповіді.</summary>
    public static PostingGetDto ToPostingGetDto(Posting posting) => new()
    {
        Id = posting.Id,
        From = posting.From,
        To = posting.To,
        Content = posting.Content,
        DeliveryType = posting.DeliveryType,
        Weight = posting.Weight,
        Width = posting.Width,
        Height = posting.Height,
        Depth = posting.Depth,
        Value = posting.Value,
        Price = posting.Price,
        CreatedAt = posting.CreatedAt
    };
}
