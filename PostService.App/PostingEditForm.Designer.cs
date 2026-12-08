namespace PostService.App;

partial class PostingEditForm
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
        table = new TableLayoutPanel();
        txtFrom = new TextBox();
        txtTo = new TextBox();
        txtContent = new TextBox();
        cmbDelivery = new ComboBox();
        numWeight = new NumericUpDown();
        numWidth = new NumericUpDown();
        numHeight = new NumericUpDown();
        numDepth = new NumericUpDown();
        txtValue = new TextBox();
        numPrice = new NumericUpDown();
        panelButtons = new FlowLayoutPanel();
        btnSave = new Button();
        btnCancel = new Button();
        errorProvider = new ErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)numWeight).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numWidth).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numHeight).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numDepth).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        table.SuspendLayout();
        panelButtons.SuspendLayout();
        SuspendLayout();
        //
        // table
        //
        table.ColumnCount = 2;
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        table.Dock = DockStyle.Fill;
        table.Padding = new Padding(12, 12, 28, 6);
        table.RowCount = 10;
        table.Controls.Add(new Label { Text = "Відправник *", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        table.Controls.Add(txtFrom, 1, 0);
        table.Controls.Add(new Label { Text = "Отримувач *", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        table.Controls.Add(txtTo, 1, 1);
        table.Controls.Add(new Label { Text = "Вміст *", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
        table.Controls.Add(txtContent, 1, 2);
        table.Controls.Add(new Label { Text = "Спосіб доставки *", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 3);
        table.Controls.Add(cmbDelivery, 1, 3);
        table.Controls.Add(new Label { Text = "Вага, кг *", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 4);
        table.Controls.Add(numWeight, 1, 4);
        table.Controls.Add(new Label { Text = "Ширина, см *", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 5);
        table.Controls.Add(numWidth, 1, 5);
        table.Controls.Add(new Label { Text = "Висота, см *", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 6);
        table.Controls.Add(numHeight, 1, 6);
        table.Controls.Add(new Label { Text = "Довжина, см *", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 7);
        table.Controls.Add(numDepth, 1, 7);
        table.Controls.Add(new Label { Text = "Оголошена цінність, грн", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 8);
        table.Controls.Add(txtValue, 1, 8);
        table.Controls.Add(new Label { Text = "Вартість пересилання, грн *", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 9);
        table.Controls.Add(numPrice, 1, 9);
        //
        // inputs
        //
        foreach (Control c in new Control[] { txtFrom, txtTo, txtContent, cmbDelivery, numWeight, numWidth, numHeight, numDepth, txtValue, numPrice })
        {
            c.Dock = DockStyle.Fill;
            c.Margin = new Padding(3, 5, 3, 5);
        }
        cmbDelivery.DropDownStyle = ComboBoxStyle.DropDownList;
        numWeight.DecimalPlaces = 2;
        numWeight.Increment = 0.1M;
        numWeight.Maximum = 1000M;
        numWidth.Maximum = 300M;
        numHeight.Maximum = 300M;
        numDepth.Maximum = 300M;
        numPrice.DecimalPlaces = 2;
        numPrice.Maximum = 100000M;
        txtFrom.Validating += Field_Validating;
        txtTo.Validating += Field_Validating;
        txtContent.Validating += Field_Validating;
        cmbDelivery.SelectedIndexChanged += (_, _) => ValidateField(numWeight);
        numWeight.Validating += Field_Validating;
        numWidth.Validating += Field_Validating;
        numHeight.Validating += Field_Validating;
        numDepth.Validating += Field_Validating;
        txtValue.Validating += Field_Validating;
        //
        // panelButtons
        //
        panelButtons.Controls.Add(btnCancel);
        panelButtons.Controls.Add(btnSave);
        panelButtons.Dock = DockStyle.Bottom;
        panelButtons.FlowDirection = FlowDirection.RightToLeft;
        panelButtons.Height = 50;
        panelButtons.Padding = new Padding(8);
        btnSave.Text = "Зберегти";
        btnSave.Width = 110;
        btnSave.Height = 30;
        btnSave.Click += btnSave_Click;
        btnCancel.Text = "Скасувати";
        btnCancel.Width = 110;
        btnCancel.Height = 30;
        btnCancel.CausesValidation = false;
        btnCancel.DialogResult = DialogResult.Cancel;
        //
        // errorProvider
        //
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        //
        // PostingEditForm
        //
        AcceptButton = btnSave;
        CancelButton = btnCancel;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        AutoValidate = AutoValidate.EnableAllowFocusChange;
        ClientSize = new Size(560, 470);
        Controls.Add(table);
        Controls.Add(panelButtons);
        Font = new Font("Segoe UI", 9.75F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Load += PostingEditForm_Load;
        ((System.ComponentModel.ISupportInitialize)numWeight).EndInit();
        ((System.ComponentModel.ISupportInitialize)numWidth).EndInit();
        ((System.ComponentModel.ISupportInitialize)numHeight).EndInit();
        ((System.ComponentModel.ISupportInitialize)numDepth).EndInit();
        ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        table.ResumeLayout(false);
        table.PerformLayout();
        panelButtons.ResumeLayout(false);
        ResumeLayout(false);
    }

    private TableLayoutPanel table;
    private TextBox txtFrom;
    private TextBox txtTo;
    private TextBox txtContent;
    private ComboBox cmbDelivery;
    private NumericUpDown numWeight;
    private NumericUpDown numWidth;
    private NumericUpDown numHeight;
    private NumericUpDown numDepth;
    private TextBox txtValue;
    private NumericUpDown numPrice;
    private FlowLayoutPanel panelButtons;
    private Button btnSave;
    private Button btnCancel;
    private ErrorProvider errorProvider;
}
