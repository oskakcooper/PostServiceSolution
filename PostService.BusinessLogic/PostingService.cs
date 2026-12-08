using PostService.CommonTypes;
using PostService.DataAccess;
using PostService.Models;

namespace PostService.BusinessLogic;

/// <summary>Бізнес-логіка поштових відправлень. Дані зберігаються через репозиторій.</summary>
public class PostingService : IPostingService
{
    private readonly IPostingRepository _repository;

    /// <summary>Створює сервіс із репозиторієм, який надає контейнер служб.</summary>
    public PostingService(IPostingRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    public Dictionary<string, string[]> Validate(Posting p)
    {
        var errors = new Dictionary<string, List<string>>();
        void Add(string field, string message)
        {
            if (!errors.TryGetValue(field, out var list)) errors[field] = list = new List<string>();
            list.Add(message);
        }

        CheckName(p.From, "From", "Відправник", Add);
        CheckName(p.To, "To", "Отримувач", Add);

        if (string.IsNullOrWhiteSpace(p.Content))
            Add("Content", "Вкажіть вміст відправлення.");
        else if (p.Content.Length > PostingRules.ContentMaxLength)
            Add("Content", $"Опис вмісту не може бути довшим за {PostingRules.ContentMaxLength} символів.");

        if (!Enum.IsDefined(p.DeliveryType))
            Add("DeliveryType", "Невідомий спосіб доставки.");

        if (p.Weight <= 0 || p.Weight > PostingRules.MaxWeight)
            Add("Weight", $"Вага має бути більшою за 0 і не більшою за {PostingRules.MaxWeight} кг.");
        else if (p.DeliveryType == DeliveryType.Department && p.Weight > PostingRules.MaxDepartmentWeight)
            Add("Weight", $"Для доставки до відділення вага не може перевищувати {PostingRules.MaxDepartmentWeight} кг.");

        CheckSize(p.Width, "Width", "Ширина", Add);
        CheckSize(p.Height, "Height", "Висота", Add);
        CheckSize(p.Depth, "Depth", "Довжина", Add);

        if (p.Value is < 0)
            Add("Value", "Оголошена цінність не може бути від'ємною.");
        if (p.Price < 0)
            Add("Price", "Вартість пересилання не може бути від'ємною.");

        return errors.ToDictionary(e => e.Key, e => e.Value.ToArray());
    }

    /// <inheritdoc />
    public Posting Create(Posting newPosting)
    {
        newPosting.CreatedAt = DateTime.UtcNow;
        newPosting.Id = _repository.Create(newPosting);
        return newPosting;
    }

    /// <inheritdoc />
    public Posting? Update(Posting posting)
    {
        var existing = _repository.GetById(posting.Id);
        if (existing == null) return null;

        _repository.Update(posting);
        posting.CreatedAt = existing.CreatedAt;
        return posting;
    }

    /// <inheritdoc />
    public List<Posting> GetAll() => _repository.GetList();

    /// <inheritdoc />
    public Posting? Find(int postingId) => _repository.GetById(postingId);

    /// <inheritdoc />
    public int Delete(int postingId) => _repository.Delete(postingId);

    private static void CheckName(string value, string field, string title, Action<string, string> add)
    {
        if (string.IsNullOrWhiteSpace(value))
            add(field, $"{title}: поле обов'язкове.");
        else if (value.Trim().Length < PostingRules.NameMinLength || value.Length > PostingRules.NameMaxLength)
            add(field, $"{title}: від {PostingRules.NameMinLength} до {PostingRules.NameMaxLength} символів.");
    }

    private static void CheckSize(int value, string field, string title, Action<string, string> add)
    {
        if (value <= 0 || value > PostingRules.MaxSize)
            add(field, $"{title} має бути від 1 до {PostingRules.MaxSize} см.");
    }
}
