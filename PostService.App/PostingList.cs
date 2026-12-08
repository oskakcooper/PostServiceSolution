using PostService.App.Services;
using PostService.CommonTypes;
using PostService.Dtos;

namespace PostService.App;

/// <summary>Головна форма: список поштових відправлень.</summary>
public partial class PostingList : Form
{
    private readonly PostingApiClient _api = new();

    public PostingList()
    {
        InitializeComponent();
    }

    private async void PostingList_Load(object? sender, EventArgs e) => await LoadPostingsAsync();

    private async void btnRefresh_Click(object? sender, EventArgs e) => await LoadPostingsAsync();

    /// <summary>Завантажує список із сервера (GET /postings) і показує його в таблиці.</summary>
    private async Task LoadPostingsAsync(int? selectId = null)
    {
        try
        {
            SetBusy(true, "Завантаження...");
            var list = await _api.GetListAsync();

            gridPostings.DataSource = list.Select(p => new PostingRow
            {
                Id = p.Id,
                Відправник = p.From,
                Отримувач = p.To,
                Вміст = p.Content,
                Доставка = PostingRules.Title(p.DeliveryType),
                Вага = p.Weight,
                Розміри = $"{p.Width}×{p.Height}×{p.Depth}",
                Цінність = p.Value,
                Вартість = p.Price,
                Створено = p.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy HH:mm")
            }).ToList();
            if (gridPostings.Columns["Id"] is { } idColumn) idColumn.FillWeight = 30;

            if (selectId != null)
            {
                foreach (DataGridViewRow row in gridPostings.Rows)
                    row.Selected = row.Cells["Id"].Value is int rowId && rowId == selectId;
            }
            lblStatus.Text = $"Відправлень: {list.Count}";
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Сервер недоступний";
            MessageBox.Show(this, $"Не вдалося отримати список відправлень.\n{ex.Message}\n\nПеревірте, що запущено PostService (http://localhost:5211).",
                "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void btnCreate_Click(object? sender, EventArgs e)
    {
        using var dialog = new PostingEditForm(_api, null);
        if (dialog.ShowDialog(this) == DialogResult.OK)
            await LoadPostingsAsync(dialog.SavedId);
    }

    private async void btnEdit_Click(object? sender, EventArgs e) => await EditSelectedAsync();

    private async void gridPostings_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) await EditSelectedAsync();
    }

    private async Task EditSelectedAsync()
    {
        var id = SelectedId();
        if (id == null) return;

        using var dialog = new PostingEditForm(_api, id);
        if (dialog.ShowDialog(this) == DialogResult.OK)
            await LoadPostingsAsync(id);
    }

    /// <summary>Видаляє вибране відправлення (DELETE /postings/{id}).</summary>
    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        var id = SelectedId();
        if (id == null) return;

        var answer = MessageBox.Show(this, $"Видалити відправлення №{id}?", "Підтвердження",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        try
        {
            SetBusy(true, "Видалення...");
            await _api.DeleteAsync(id.Value);
            await LoadPostingsAsync();
            lblStatus.Text = $"Відправлення №{id} видалено";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Помилка видалення", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private int? SelectedId()
    {
        if (gridPostings.CurrentRow?.DataBoundItem is PostingRow row) return row.Id;

        MessageBox.Show(this, "Спочатку виберіть відправлення в таблиці.", "Немає вибору",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        return null;
    }

    private void SetBusy(bool busy, string? status = null)
    {
        UseWaitCursor = busy;
        panelButtons.Enabled = !busy;
        if (status != null) lblStatus.Text = status;
    }

    /// <summary>Рядок таблиці (назви властивостей = заголовки колонок).</summary>
    private class PostingRow
    {
        public int Id { get; set; }
        public string Відправник { get; set; } = "";
        public string Отримувач { get; set; } = "";
        public string Вміст { get; set; } = "";
        public string Доставка { get; set; } = "";
        public float Вага { get; set; }
        public string Розміри { get; set; } = "";
        public float? Цінність { get; set; }
        public float Вартість { get; set; }
        public string Створено { get; set; } = "";
    }
}
