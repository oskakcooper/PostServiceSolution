using PostService.Models;

namespace PostService.BusinessLogic;

/// <summary>Контракт сервісу бізнес-логіки поштових відправлень.</summary>
public interface IPostingService
{
    /// <summary>Перевіряє дані відправлення. Повертає словник «поле → помилки» (порожній, якщо помилок немає).</summary>
    Dictionary<string, string[]> Validate(Posting posting);

    /// <summary>Створює нове відправлення: присвоює Id та час створення.</summary>
    Posting Create(Posting newPosting);

    /// <summary>Оновлює відправлення. Повертає оновлений запис або null, якщо запису немає.</summary>
    Posting? Update(Posting posting);

    /// <summary>Повертає всі відправлення.</summary>
    List<Posting> GetAll();

    /// <summary>Шукає відправлення за Id.</summary>
    Posting? Find(int postingId);

    /// <summary>Видаляє відправлення. Повертає кількість видалених записів.</summary>
    int Delete(int postingId);
}
