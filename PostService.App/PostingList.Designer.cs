namespace PostService.App;

partial class PostingList
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        gridPostings = new DataGridView();
        panelButtons = new FlowLayoutPanel();
        btnCreate = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        btnRefresh = new Button();
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        ((System.ComponentModel.ISupportInitialize)gridPostings).BeginInit();
        panelButtons.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // panelButtons
        //
        panelButtons.Controls.Add(btnCreate);
        panelButtons.Controls.Add(btnEdit);
        panelButtons.Controls.Add(btnDelete);
        panelButtons.Controls.Add(btnRefresh);
        panelButtons.Dock = DockStyle.Top;
        panelButtons.Height = 48;
        panelButtons.Padding = new Padding(8);
        //
        // buttons
        //
        btnCreate.Text = "➕ Створити";
        btnCreate.AutoSize = true;
        btnCreate.Click += btnCreate_Click;
        btnEdit.Text = "✏️ Редагувати";
        btnEdit.AutoSize = true;
        btnEdit.Click += btnEdit_Click;
        btnDelete.Text = "🗑 Видалити";
        btnDelete.AutoSize = true;
        btnDelete.Click += btnDelete_Click;
        btnRefresh.Text = "🔄 Оновити";
        btnRefresh.AutoSize = true;
        btnRefresh.Click += btnRefresh_Click;
        //
        // gridPostings
        //
        gridPostings.Dock = DockStyle.Fill;
        gridPostings.ReadOnly = true;
        gridPostings.AllowUserToAddRows = false;
        gridPostings.AllowUserToDeleteRows = false;
        gridPostings.MultiSelect = false;
        gridPostings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridPostings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridPostings.RowHeadersVisible = false;
        gridPostings.BackgroundColor = SystemColors.Window;
        gridPostings.CellDoubleClick += gridPostings_CellDoubleClick;
        //
        // statusStrip
        //
        statusStrip.Items.Add(lblStatus);
        lblStatus.Text = "Готово";
        //
        // PostingList
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 520);
        Controls.Add(gridPostings);
        Controls.Add(panelButtons);
        Controls.Add(statusStrip);
        Font = new Font("Segoe UI", 9.75F);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Облік поштових відправлень";
        Load += PostingList_Load;
        ((System.ComponentModel.ISupportInitialize)gridPostings).EndInit();
        panelButtons.ResumeLayout(false);
        panelButtons.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private DataGridView gridPostings;
    private FlowLayoutPanel panelButtons;
    private Button btnCreate;
    private Button btnEdit;
    private Button btnDelete;
    private Button btnRefresh;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatus;
}
