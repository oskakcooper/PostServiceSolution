using PostService.Models;

namespace PostService.DataAccess;

/// <summary>Операції доступу до даних поштових відправлень.</summary>
public interface IPostingRepository
{
    /// <summary>Створює таблиці бази даних, якщо їх ще немає (міграція).</summary>
    void CreateDb();

    /// <summary>Повертає список усіх відправлень.</summary>
    List<Posting> GetList();

    /// <summary>Повертає відправлення за ідентифікатором або null.</summary>
    Posting? GetById(int postingId);

    /// <summary>Зберігає нове відправлення і повертає згенерований ідентифікатор.</summary>
    int Create(Posting posting);

    /// <summary>Оновлює наявне відправлення. Повертає кількість змінених рядків.</summary>
    int Update(Posting posting);

    /// <summary>Видаляє відправлення. Повертає кількість видалених рядків.</summary>
    int Delete(int postingId);
}
