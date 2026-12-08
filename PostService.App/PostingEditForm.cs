using System.ComponentModel;
using System.Globalization;
using PostService.App.Services;
using PostService.CommonTypes;
using PostService.Dtos;

namespace PostService.App;

/// <summary>Спільне діалогове вікно створення та редагування відправлення.</summary>
public partial class PostingEditForm : Form
{
    private readonly PostingApiClient _api;
    private readonly int? _postingId;

    /// <summary>Id збереженого запису (після натискання «Зберегти»).</summary>
    public int? SavedId { get; private set; }

    /// <param name="api">клієнт REST API</param>
    /// <param name="postingId">null — створення нового; інакше — редагування запису з цим Id</param>
    public PostingEditForm(PostingApiClient api, int? postingId)
    {
        _api = api;
        _postingId = postingId;
        InitializeComponent();

        foreach (DeliveryType type in Enum.GetValues<DeliveryType>())
            cmbDelivery.Items.Add(new DeliveryItem(type));
        cmbDelivery.SelectedIndex = 0;

        Text = postingId == null ? "Нове відправлення" : $"Редагування відправлення №{postingId}";
    }

    /// <summary>У режимі редагування завантажує дані вибраного запису (GET /postings/{id}).</summary>
    private async void PostingEditForm_Load(object? sender, EventArgs e)
    {
        if (_postingId == null) return;

        try
        {
            UseWaitCursor = true;
            var p = await _api.GetAsync(_postingId.Value);
            if (p == null)
            {
                MessageBox.Show(this, "Запис не знайдено: можливо, його вже видалено.", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                return;
            }

            txtFrom.Text = p.From;
            txtTo.Text = p.To;
            txtContent.Text = p.Content;
            cmbDelivery.SelectedIndex = (int)p.DeliveryType;
            numWeight.Value = (decimal)p.Weight;
            numWidth.Value = p.Width;
            numHeight.Value = p.Height;
            numDepth.Value = p.Depth;
            txtValue.Text = p.Value?.ToString(CultureInfo.CurrentCulture) ?? "";
            numPrice.Value = (decimal)p.Price;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Не вдалося завантажити відправлення", MessageBoxButtons.OK, MessageBoxIcon.Error);
            DialogResult = DialogResult.Cancel;
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void Field_Validating(object? sender, CancelEventArgs e)
    {
        if (sender is Control c) ValidateField(c);
    }

    /// <summary>Перевіряє одне поле за правилами PostService і показує помилку через ErrorProvider.</summary>
    private bool ValidateField(Control c)
    {
        string error = "";
        var delivery = ((DeliveryItem)cmbDelivery.SelectedItem!).Type;

        if (c == txtFrom || c == txtTo)
        {
            var len = c.Text.Trim().Length;
            if (len == 0) error = "Поле обов'язкове.";
            else if (len < PostingRules.NameMinLength || len > PostingRules.NameMaxLength)
                error = $"Від {PostingRules.NameMinLength} до {PostingRules.NameMaxLength} символів.";
        }
        else if (c == txtContent)
        {
            if (txtContent.Text.Trim().Length == 0) error = "Вкажіть вміст відправлення.";
            else if (txtContent.Text.Length > PostingRules.ContentMaxLength)
                error = $"Не довше {PostingRules.ContentMaxLength} символів.";
        }
        else if (c == numWeight)
        {
            if (numWeight.Value <= 0) error = "Вага має бути більшою за 0.";
            else if (delivery == DeliveryType.Department && numWeight.Value > (decimal)PostingRules.MaxDepartmentWeight)
                error = $"До відділення — не більше {PostingRules.MaxDepartmentWeight} кг.";
        }
        else if (c == numWidth || c == numHeight || c == numDepth)
        {
            if (((NumericUpDown)c).Value <= 0) error = $"Від 1 до {PostingRules.MaxSize} см.";
        }
        else if (c == txtValue)
        {
            if (txtValue.Text.Trim().Length > 0 &&
                (!float.TryParse(txtValue.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out var v) || v < 0))
                error = "Введіть невід'ємне число або залиште поле порожнім.";
        }

        errorProvider.SetError(c, error);
        return error.Length == 0;
    }

    /// <summary>Перевіряє всі поля і надсилає дані на сервер (POST або PUT).</summary>
    private async void btnSave_Click(object? sender, EventArgs e)
    {
        var fields = new Control[] { txtFrom, txtTo, txtContent, numWeight, numWidth, numHeight, numDepth, txtValue };
        var invalid = fields.Where(f => !ValidateField(f)).ToList();
        if (invalid.Count > 0)
        {
            invalid[0].Focus();
            MessageBox.Show(this, "Виправте помилки у виділених полях.", "Некоректні дані",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var dto = new PostingPutDto
        {
            Id = _postingId ?? 0,
            From = txtFrom.Text.Trim(),
            To = txtTo.Text.Trim(),
            Content = txtContent.Text.Trim(),
            DeliveryType = ((DeliveryItem)cmbDelivery.SelectedItem!).Type,
            Weight = (float)numWeight.Value,
            Width = (int)numWidth.Value,
            Height = (int)numHeight.Value,
            Depth = (int)numDepth.Value,
            Value = txtValue.Text.Trim().Length == 0 ? null : float.Parse(txtValue.Text, CultureInfo.CurrentCulture),
            Price = (float)numPrice.Value
        };

        try
        {
            btnSave.Enabled = false;
            UseWaitCursor = true;
            var saved = _postingId == null ? await _api.CreateAsync(dto) : await _api.UpdateAsync(dto);
            SavedId = saved?.Id;
            MessageBox.Show(this, _postingId == null ? $"Відправлення №{SavedId} створено." : "Зміни збережено.",
                "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
        catch (ServerValidationException ex)
        {
            ShowServerErrors(ex.Errors);
            MessageBox.Show(this, "Сервер відхилив дані:\n" + ex.Message, "Помилка валідації",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Не вдалося зберегти відправлення.\n{ex.Message}", "Помилка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnSave.Enabled = true;
            UseWaitCursor = false;
        }
    }

    /// <summary>Показує помилки, які повернув сервер, біля відповідних полів.</summary>
    private void ShowServerErrors(Dictionary<string, string[]> errors)
    {
        var map = new Dictionary<string, Control>(StringComparer.OrdinalIgnoreCase)
        {
            ["From"] = txtFrom, ["To"] = txtTo, ["Content"] = txtContent, ["DeliveryType"] = cmbDelivery,
            ["Weight"] = numWeight, ["Width"] = numWidth, ["Height"] = numHeight, ["Depth"] = numDepth,
            ["Value"] = txtValue, ["Price"] = numPrice
        };
        foreach (var (field, messages) in errors)
            if (map.TryGetValue(field, out var control))
                errorProvider.SetError(control, string.Join(" ", messages));
    }

    private sealed record DeliveryItem(DeliveryType Type)
    {
        public override string ToString() => PostingRules.Title(Type);
    }
}
