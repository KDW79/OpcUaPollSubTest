namespace OpcUaPollSubTest;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    // Connection
    private GroupBox connectionGroupBox = null!;
    private Label endpointUrlLabel = null!;
    private TextBox endpointUrlTextBox = null!;
    private Label securityLabel = null!;
    private ComboBox securityComboBox = null!;
    private Button connectButton = null!;
    private Button disconnectButton = null!;

    // TabControl
    private TabControl mainTabControl = null!;
    private TabPage pollingTabPage = null!;
    private TabPage subscriptionTabPage = null!;

    // Polling tab
    private GroupBox pollNodeGroupBox = null!;
    private Label pollNodeIdLabel = null!;
    private TextBox pollNodeIdTextBox = null!;
    private Label pollIntervalLabel = null!;
    private NumericUpDown pollIntervalNumeric = null!;
    private Button addPollNodeButton = null!;
    private Button removePollNodeButton = null!;
    private Button startPollingButton = null!;
    private Button stopPollingButton = null!;
    private DataGridView pollDataGridView = null!;

    // Subscription tab
    private GroupBox subNodeGroupBox = null!;
    private Label subNodeIdLabel = null!;
    private TextBox subNodeIdTextBox = null!;
    private Label subIntervalLabel = null!;
    private NumericUpDown subIntervalNumeric = null!;
    private Button addSubNodeButton = null!;
    private Button removeSubNodeButton = null!;
    private DataGridView subDataGridView = null!;

    // Log & Status
    private GroupBox logGroupBox = null!;
    private RichTextBox logRichTextBox = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel statusLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        // ── Form ──────────────────────────────────────────────────────────
        Text = "OPC UA Poll & Subscription Tester";
        Size = new Size(960, 760);
        MinimumSize = new Size(820, 650);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9f);

        // ── Status Strip ──────────────────────────────────────────────────
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel("Ready") { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
        statusStrip.Items.Add(statusLabel);

        // ── Connection GroupBox ───────────────────────────────────────────
        connectionGroupBox = new GroupBox
        {
            Text = "Connection",
            Padding = new Padding(8, 4, 8, 4),
            Height = 88
        };

        endpointUrlLabel = new Label { Text = "Endpoint URL:", Location = new Point(10, 26), AutoSize = true };
        endpointUrlTextBox = new TextBox
        {
            Location = new Point(110, 23),
            Width = 500,
            Text = "opc.tcp://localhost:4840"
        };
        securityLabel = new Label { Text = "Security:", Location = new Point(10, 58), AutoSize = true };
        securityComboBox = new ComboBox
        {
            Location = new Point(110, 55),
            Width = 180,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        securityComboBox.Items.AddRange(["None", "Basic256Sha256"]);
        securityComboBox.SelectedIndex = 0;

        connectButton = new Button { Text = "Connect", Location = new Point(630, 22), Width = 90, Height = 28 };
        disconnectButton = new Button { Text = "Disconnect", Location = new Point(730, 22), Width = 90, Height = 28, Enabled = false };

        connectButton.Click += connectButton_Click;
        disconnectButton.Click += disconnectButton_Click;

        connectionGroupBox.Controls.AddRange([
            endpointUrlLabel, endpointUrlTextBox,
            securityLabel, securityComboBox,
            connectButton, disconnectButton
        ]);

        // ── Log GroupBox ──────────────────────────────────────────────────
        logGroupBox = new GroupBox { Text = "Log", Height = 160 };
        logRichTextBox = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BackColor = Color.FromArgb(25, 25, 25),
            ForeColor = Color.FromArgb(0, 220, 100),
            Font = new Font("Consolas", 8.5f),
            ScrollBars = RichTextBoxScrollBars.Vertical,
            BorderStyle = BorderStyle.None
        };
        logGroupBox.Controls.Add(logRichTextBox);

        // ── TabControl ────────────────────────────────────────────────────
        mainTabControl = new TabControl();
        pollingTabPage = new TabPage("  Polling  ");
        subscriptionTabPage = new TabPage("  Subscription  ");
        mainTabControl.TabPages.AddRange([pollingTabPage, subscriptionTabPage]);

        BuildPollingTab();
        BuildSubscriptionTab();

        // ── Main layout (TableLayoutPanel) ────────────────────────────────
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(4)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));     // connection
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));    // tabs
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 165));    // log

        connectionGroupBox.Dock = DockStyle.Fill;
        mainTabControl.Dock = DockStyle.Fill;
        logGroupBox.Dock = DockStyle.Fill;

        layout.Controls.Add(connectionGroupBox, 0, 0);
        layout.Controls.Add(mainTabControl, 0, 1);
        layout.Controls.Add(logGroupBox, 0, 2);

        Controls.Add(statusStrip);
        Controls.Add(layout);
    }

    private void BuildPollingTab()
    {
        // Node management group
        pollNodeGroupBox = new GroupBox { Text = "Node Management", Height = 76, Padding = new Padding(8, 4, 8, 4) };
        pollNodeIdLabel = new Label { Text = "Node ID:", Location = new Point(8, 26), AutoSize = true };
        pollNodeIdTextBox = new TextBox
        {
            Location = new Point(75, 23),
            Width = 330,
            PlaceholderText = "ns=2;s=MyNode  or  ns=2;i=1001"
        };
        pollIntervalLabel = new Label { Text = "Interval (ms):", Location = new Point(420, 26), AutoSize = true };
        pollIntervalNumeric = new NumericUpDown
        {
            Location = new Point(515, 23),
            Width = 80,
            Minimum = 100,
            Maximum = 60000,
            Value = 1000,
            Increment = 100
        };
        addPollNodeButton = new Button { Text = "Add", Location = new Point(610, 22), Width = 60, Height = 26 };
        removePollNodeButton = new Button { Text = "Remove", Location = new Point(680, 22), Width = 70, Height = 26 };

        addPollNodeButton.Click += addPollNodeButton_Click;
        removePollNodeButton.Click += removePollNodeButton_Click;

        pollNodeGroupBox.Controls.AddRange([
            pollNodeIdLabel, pollNodeIdTextBox,
            pollIntervalLabel, pollIntervalNumeric,
            addPollNodeButton, removePollNodeButton
        ]);

        // Polling control buttons
        var pollButtonPanel = new Panel { Height = 36 };
        startPollingButton = new Button { Text = "▶ Start Polling", Location = new Point(4, 4), Width = 120, Height = 28 };
        stopPollingButton = new Button { Text = "■ Stop Polling", Location = new Point(132, 4), Width = 120, Height = 28, Enabled = false };

        startPollingButton.Click += startPollingButton_Click;
        stopPollingButton.Click += stopPollingButton_Click;

        pollButtonPanel.Controls.AddRange([startPollingButton, stopPollingButton]);

        // DataGridView
        pollDataGridView = new DataGridView
        {
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoGenerateColumns = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            BackgroundColor = SystemColors.Window,
            AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(245, 248, 255) },
            ColumnHeadersDefaultCellStyle = { Font = new Font("Segoe UI", 9f, FontStyle.Bold) }
        };

        pollDataGridView.Columns.AddRange([
            new DataGridViewTextBoxColumn { Name = "colPollNodeId",   HeaderText = "Node ID",   DataPropertyName = "NodeId",      Width = 240, MinimumWidth = 100 },
            new DataGridViewTextBoxColumn { Name = "colPollValue",    HeaderText = "Value",     DataPropertyName = "Value",       Width = 160, MinimumWidth = 80 },
            new DataGridViewTextBoxColumn { Name = "colPollTs",       HeaderText = "Timestamp", DataPropertyName = "Timestamp",   Width = 110, MinimumWidth = 80 },
            new DataGridViewTextBoxColumn { Name = "colPollStatus",   HeaderText = "Status",    DataPropertyName = "Status",      Width = 70,  MinimumWidth = 50 },
            new DataGridViewTextBoxColumn { Name = "colPollCount",    HeaderText = "Count",     DataPropertyName = "UpdateCount", Width = 60,  MinimumWidth = 50 }
        ]);

        // Layout via TableLayoutPanel
        var tabLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        tabLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));    // node group
        tabLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));    // buttons
        tabLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));   // grid

        pollNodeGroupBox.Dock = DockStyle.Fill;
        pollButtonPanel.Dock = DockStyle.Fill;
        pollDataGridView.Dock = DockStyle.Fill;

        tabLayout.Controls.Add(pollNodeGroupBox, 0, 0);
        tabLayout.Controls.Add(pollButtonPanel, 0, 1);
        tabLayout.Controls.Add(pollDataGridView, 0, 2);

        pollingTabPage.Controls.Add(tabLayout);
    }

    private void BuildSubscriptionTab()
    {
        // Node management group
        subNodeGroupBox = new GroupBox { Text = "Node Management", Height = 76, Padding = new Padding(8, 4, 8, 4) };
        subNodeIdLabel = new Label { Text = "Node ID:", Location = new Point(8, 26), AutoSize = true };
        subNodeIdTextBox = new TextBox
        {
            Location = new Point(75, 23),
            Width = 330,
            PlaceholderText = "ns=2;s=MyNode  or  ns=2;i=1001"
        };
        subIntervalLabel = new Label { Text = "Pub. Interval (ms):", Location = new Point(420, 26), AutoSize = true };
        subIntervalNumeric = new NumericUpDown
        {
            Location = new Point(545, 23),
            Width = 80,
            Minimum = 100,
            Maximum = 60000,
            Value = 1000,
            Increment = 100
        };
        addSubNodeButton = new Button { Text = "Subscribe", Location = new Point(640, 22), Width = 85, Height = 26 };
        removeSubNodeButton = new Button { Text = "Remove", Location = new Point(734, 22), Width = 70, Height = 26 };

        addSubNodeButton.Click += addSubNodeButton_Click;
        removeSubNodeButton.Click += removeSubNodeButton_Click;

        subNodeGroupBox.Controls.AddRange([
            subNodeIdLabel, subNodeIdTextBox,
            subIntervalLabel, subIntervalNumeric,
            addSubNodeButton, removeSubNodeButton
        ]);

        // DataGridView
        subDataGridView = new DataGridView
        {
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoGenerateColumns = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            BackgroundColor = SystemColors.Window,
            AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(245, 255, 248) },
            ColumnHeadersDefaultCellStyle = { Font = new Font("Segoe UI", 9f, FontStyle.Bold) }
        };

        subDataGridView.Columns.AddRange([
            new DataGridViewTextBoxColumn { Name = "colSubNodeId",  HeaderText = "Node ID",   DataPropertyName = "NodeId",      Width = 240, MinimumWidth = 100 },
            new DataGridViewTextBoxColumn { Name = "colSubValue",   HeaderText = "Value",     DataPropertyName = "Value",       Width = 160, MinimumWidth = 80 },
            new DataGridViewTextBoxColumn { Name = "colSubTs",      HeaderText = "Timestamp", DataPropertyName = "Timestamp",   Width = 110, MinimumWidth = 80 },
            new DataGridViewTextBoxColumn { Name = "colSubStatus",  HeaderText = "Status",    DataPropertyName = "Status",      Width = 70,  MinimumWidth = 50 },
            new DataGridViewTextBoxColumn { Name = "colSubCount",   HeaderText = "Count",     DataPropertyName = "UpdateCount", Width = 60,  MinimumWidth = 50 }
        ]);

        var tabLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        tabLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        tabLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        subNodeGroupBox.Dock = DockStyle.Fill;
        subDataGridView.Dock = DockStyle.Fill;

        tabLayout.Controls.Add(subNodeGroupBox, 0, 0);
        tabLayout.Controls.Add(subDataGridView, 0, 1);

        subscriptionTabPage.Controls.Add(tabLayout);
    }
}
