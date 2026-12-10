namespace OpcUaPollSubTest
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.connectionGroupBox = new System.Windows.Forms.GroupBox();
            this.endpointUrlLabel = new System.Windows.Forms.Label();
            this.endpointUrlTextBox = new System.Windows.Forms.TextBox();
            this.securityLabel = new System.Windows.Forms.Label();
            this.securityComboBox = new System.Windows.Forms.ComboBox();
            this.connectButton = new System.Windows.Forms.Button();
            this.disconnectButton = new System.Windows.Forms.Button();
            this.viewTrendButton = new System.Windows.Forms.Button();
            this.mainTabControl = new System.Windows.Forms.TabControl();
            this.pollingTabPage = new System.Windows.Forms.TabPage();
            this.pollTabLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pollNodeGroupBox = new System.Windows.Forms.GroupBox();
            this.pollSessionLabel = new System.Windows.Forms.Label();
            this.pollSessionTextBox = new System.Windows.Forms.TextBox();
            this.setPollSessionButton = new System.Windows.Forms.Button();
            this.pollNodeIdLabel = new System.Windows.Forms.Label();
            this.pollNodeIdTextBox = new System.Windows.Forms.TextBox();
            this.pollIntervalLabel = new System.Windows.Forms.Label();
            this.pollIntervalNumeric = new System.Windows.Forms.NumericUpDown();
            this.addPollNodeButton = new System.Windows.Forms.Button();
            this.removePollNodeButton = new System.Windows.Forms.Button();
            this.pollButtonPanel = new System.Windows.Forms.Panel();
            this.startPollingButton = new System.Windows.Forms.Button();
            this.stopPollingButton = new System.Windows.Forms.Button();
            this.pollDataGridView = new System.Windows.Forms.DataGridView();
            this.colPollPlot = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colPollNodeId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPollValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPollTs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPollStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPollCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.subscriptionTabPage = new System.Windows.Forms.TabPage();
            this.subTabLayout = new System.Windows.Forms.TableLayoutPanel();
            this.subNodeGroupBox = new System.Windows.Forms.GroupBox();
            this.subSessionLabel = new System.Windows.Forms.Label();
            this.subSessionTextBox = new System.Windows.Forms.TextBox();
            this.setSubSessionButton = new System.Windows.Forms.Button();
            this.subNodeIdLabel = new System.Windows.Forms.Label();
            this.subNodeIdTextBox = new System.Windows.Forms.TextBox();
            this.subIntervalLabel = new System.Windows.Forms.Label();
            this.subIntervalNumeric = new System.Windows.Forms.NumericUpDown();
            this.addSubNodeButton = new System.Windows.Forms.Button();
            this.unsubscribeSubNodeButton = new System.Windows.Forms.Button();
            this.removeSubNodeButton = new System.Windows.Forms.Button();
            this.subDataGridView = new System.Windows.Forms.DataGridView();
            this.colSubPlot = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colSubNodeId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubTs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.logGroupBox = new System.Windows.Forms.GroupBox();
            this.logRichTextBox = new System.Windows.Forms.RichTextBox();
            this.statusStrip.SuspendLayout();
            this.mainLayout.SuspendLayout();
            this.connectionGroupBox.SuspendLayout();
            this.mainTabControl.SuspendLayout();
            this.pollingTabPage.SuspendLayout();
            this.pollTabLayout.SuspendLayout();
            this.pollNodeGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pollIntervalNumeric)).BeginInit();
            this.pollButtonPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pollDataGridView)).BeginInit();
            this.subscriptionTabPage.SuspendLayout();
            this.subTabLayout.SuspendLayout();
            this.subNodeGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.subIntervalNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.subDataGridView)).BeginInit();
            this.logGroupBox.SuspendLayout();
            this.SuspendLayout();
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 733);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(944, 22);
            this.statusStrip.TabIndex = 1;
            //
            // statusLabel
            //
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(929, 17);
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Ready";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // mainLayout
            //
            this.mainLayout.ColumnCount = 1;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Controls.Add(this.connectionGroupBox, 0, 0);
            this.mainLayout.Controls.Add(this.mainTabControl, 0, 1);
            this.mainLayout.Controls.Add(this.logGroupBox, 0, 2);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Location = new System.Drawing.Point(0, 0);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.Padding = new System.Windows.Forms.Padding(4);
            this.mainLayout.RowCount = 3;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 126F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 165F));
            this.mainLayout.Size = new System.Drawing.Size(944, 733);
            this.mainLayout.TabIndex = 0;
            //
            // connectionGroupBox
            //
            this.connectionGroupBox.Controls.Add(this.endpointUrlLabel);
            this.connectionGroupBox.Controls.Add(this.endpointUrlTextBox);
            this.connectionGroupBox.Controls.Add(this.securityLabel);
            this.connectionGroupBox.Controls.Add(this.securityComboBox);
            this.connectionGroupBox.Controls.Add(this.connectButton);
            this.connectionGroupBox.Controls.Add(this.disconnectButton);
            this.connectionGroupBox.Controls.Add(this.viewTrendButton);
            this.connectionGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.connectionGroupBox.Location = new System.Drawing.Point(7, 7);
            this.connectionGroupBox.Name = "connectionGroupBox";
            this.connectionGroupBox.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.connectionGroupBox.Size = new System.Drawing.Size(930, 120);
            this.connectionGroupBox.TabIndex = 0;
            this.connectionGroupBox.TabStop = false;
            this.connectionGroupBox.Text = "Connection";
            //
            // endpointUrlLabel
            //
            this.endpointUrlLabel.AutoSize = true;
            this.endpointUrlLabel.Location = new System.Drawing.Point(10, 26);
            this.endpointUrlLabel.Name = "endpointUrlLabel";
            this.endpointUrlLabel.Size = new System.Drawing.Size(81, 15);
            this.endpointUrlLabel.TabIndex = 0;
            this.endpointUrlLabel.Text = "Endpoint URL:";
            //
            // endpointUrlTextBox
            //
            this.endpointUrlTextBox.Location = new System.Drawing.Point(110, 23);
            this.endpointUrlTextBox.Name = "endpointUrlTextBox";
            this.endpointUrlTextBox.Size = new System.Drawing.Size(500, 23);
            this.endpointUrlTextBox.TabIndex = 1;
            this.endpointUrlTextBox.Text = "opc.tcp://localhost:4840";
            //
            // securityLabel
            //
            this.securityLabel.AutoSize = true;
            this.securityLabel.Location = new System.Drawing.Point(10, 58);
            this.securityLabel.Name = "securityLabel";
            this.securityLabel.Size = new System.Drawing.Size(54, 15);
            this.securityLabel.TabIndex = 2;
            this.securityLabel.Text = "Security:";
            //
            // securityComboBox
            //
            this.securityComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.securityComboBox.FormattingEnabled = true;
            this.securityComboBox.Items.AddRange(new object[] {
            "None",
            "Basic256Sha256"});
            this.securityComboBox.Location = new System.Drawing.Point(110, 55);
            this.securityComboBox.Name = "securityComboBox";
            this.securityComboBox.SelectedIndex = 0;
            this.securityComboBox.Size = new System.Drawing.Size(180, 23);
            this.securityComboBox.TabIndex = 3;
            //
            // connectButton
            //
            this.connectButton.Location = new System.Drawing.Point(630, 22);
            this.connectButton.Name = "connectButton";
            this.connectButton.Size = new System.Drawing.Size(90, 28);
            this.connectButton.TabIndex = 4;
            this.connectButton.Text = "Connect";
            this.connectButton.UseVisualStyleBackColor = true;
            this.connectButton.Click += new System.EventHandler(this.connectButton_Click);
            //
            // disconnectButton
            //
            this.disconnectButton.Enabled = false;
            this.disconnectButton.Location = new System.Drawing.Point(730, 22);
            this.disconnectButton.Name = "disconnectButton";
            this.disconnectButton.Size = new System.Drawing.Size(90, 28);
            this.disconnectButton.TabIndex = 5;
            this.disconnectButton.Text = "Disconnect";
            this.disconnectButton.UseVisualStyleBackColor = true;
            this.disconnectButton.Click += new System.EventHandler(this.disconnectButton_Click);
            //
            // viewTrendButton
            //
            this.viewTrendButton.Location = new System.Drawing.Point(110, 88);
            this.viewTrendButton.Name = "viewTrendButton";
            this.viewTrendButton.Size = new System.Drawing.Size(180, 28);
            this.viewTrendButton.TabIndex = 6;
            this.viewTrendButton.Text = "Trend 보기";
            this.viewTrendButton.UseVisualStyleBackColor = true;
            this.viewTrendButton.Click += new System.EventHandler(this.viewTrendButton_Click);
            //
            // mainTabControl
            //
            this.mainTabControl.Controls.Add(this.pollingTabPage);
            this.mainTabControl.Controls.Add(this.subscriptionTabPage);
            this.mainTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainTabControl.Location = new System.Drawing.Point(7, 133);
            this.mainTabControl.Name = "mainTabControl";
            this.mainTabControl.SelectedIndex = 0;
            this.mainTabControl.Size = new System.Drawing.Size(930, 404);
            this.mainTabControl.TabIndex = 1;
            //
            // pollingTabPage
            //
            this.pollingTabPage.Controls.Add(this.pollTabLayout);
            this.pollingTabPage.Location = new System.Drawing.Point(4, 24);
            this.pollingTabPage.Name = "pollingTabPage";
            this.pollingTabPage.Size = new System.Drawing.Size(922, 376);
            this.pollingTabPage.TabIndex = 0;
            this.pollingTabPage.Text = "  Polling  ";
            this.pollingTabPage.UseVisualStyleBackColor = true;
            //
            // pollTabLayout
            //
            this.pollTabLayout.ColumnCount = 1;
            this.pollTabLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pollTabLayout.Controls.Add(this.pollNodeGroupBox, 0, 0);
            this.pollTabLayout.Controls.Add(this.pollButtonPanel, 0, 1);
            this.pollTabLayout.Controls.Add(this.pollDataGridView, 0, 2);
            this.pollTabLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pollTabLayout.Location = new System.Drawing.Point(0, 0);
            this.pollTabLayout.Name = "pollTabLayout";
            this.pollTabLayout.RowCount = 3;
            this.pollTabLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 114F));
            this.pollTabLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.pollTabLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pollTabLayout.Size = new System.Drawing.Size(922, 376);
            this.pollTabLayout.TabIndex = 0;
            //
            // pollNodeGroupBox
            //
            this.pollNodeGroupBox.Controls.Add(this.pollSessionLabel);
            this.pollNodeGroupBox.Controls.Add(this.pollSessionTextBox);
            this.pollNodeGroupBox.Controls.Add(this.setPollSessionButton);
            this.pollNodeGroupBox.Controls.Add(this.pollNodeIdLabel);
            this.pollNodeGroupBox.Controls.Add(this.pollNodeIdTextBox);
            this.pollNodeGroupBox.Controls.Add(this.pollIntervalLabel);
            this.pollNodeGroupBox.Controls.Add(this.pollIntervalNumeric);
            this.pollNodeGroupBox.Controls.Add(this.addPollNodeButton);
            this.pollNodeGroupBox.Controls.Add(this.removePollNodeButton);
            this.pollNodeGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pollNodeGroupBox.Location = new System.Drawing.Point(3, 3);
            this.pollNodeGroupBox.Name = "pollNodeGroupBox";
            this.pollNodeGroupBox.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.pollNodeGroupBox.Size = new System.Drawing.Size(916, 108);
            this.pollNodeGroupBox.TabIndex = 0;
            this.pollNodeGroupBox.TabStop = false;
            this.pollNodeGroupBox.Text = "Node Management";
            //
            // pollSessionLabel
            //
            this.pollSessionLabel.AutoSize = true;
            this.pollSessionLabel.Location = new System.Drawing.Point(8, 26);
            this.pollSessionLabel.Name = "pollSessionLabel";
            this.pollSessionLabel.Size = new System.Drawing.Size(52, 15);
            this.pollSessionLabel.TabIndex = 0;
            this.pollSessionLabel.Text = "Session:";
            //
            // pollSessionTextBox
            //
            this.pollSessionTextBox.Location = new System.Drawing.Point(75, 23);
            this.pollSessionTextBox.MaxLength = 128;
            this.pollSessionTextBox.Name = "pollSessionTextBox";
            this.pollSessionTextBox.PlaceholderText = "Polling session name";
            this.pollSessionTextBox.Size = new System.Drawing.Size(330, 23);
            this.pollSessionTextBox.TabIndex = 1;
            //
            // setPollSessionButton
            //
            this.setPollSessionButton.Location = new System.Drawing.Point(415, 22);
            this.setPollSessionButton.Name = "setPollSessionButton";
            this.setPollSessionButton.Size = new System.Drawing.Size(60, 26);
            this.setPollSessionButton.TabIndex = 2;
            this.setPollSessionButton.Text = "설정";
            this.setPollSessionButton.UseVisualStyleBackColor = true;
            this.setPollSessionButton.Click += new System.EventHandler(this.setPollSessionButton_Click);
            //
            // pollNodeIdLabel
            //
            this.pollNodeIdLabel.AutoSize = true;
            this.pollNodeIdLabel.Location = new System.Drawing.Point(8, 58);
            this.pollNodeIdLabel.Name = "pollNodeIdLabel";
            this.pollNodeIdLabel.Size = new System.Drawing.Size(54, 15);
            this.pollNodeIdLabel.TabIndex = 3;
            this.pollNodeIdLabel.Text = "Node ID:";
            //
            // pollNodeIdTextBox
            //
            this.pollNodeIdTextBox.Location = new System.Drawing.Point(75, 55);
            this.pollNodeIdTextBox.Name = "pollNodeIdTextBox";
            this.pollNodeIdTextBox.PlaceholderText = "ns=2;s=MyNode  or  ns=2;i=1001";
            this.pollNodeIdTextBox.Size = new System.Drawing.Size(330, 23);
            this.pollNodeIdTextBox.TabIndex = 4;
            //
            // pollIntervalLabel
            //
            this.pollIntervalLabel.AutoSize = true;
            this.pollIntervalLabel.Location = new System.Drawing.Point(420, 58);
            this.pollIntervalLabel.Name = "pollIntervalLabel";
            this.pollIntervalLabel.Size = new System.Drawing.Size(77, 15);
            this.pollIntervalLabel.TabIndex = 5;
            this.pollIntervalLabel.Text = "Interval (ms):";
            //
            // pollIntervalNumeric
            //
            this.pollIntervalNumeric.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.pollIntervalNumeric.Location = new System.Drawing.Point(515, 55);
            this.pollIntervalNumeric.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.pollIntervalNumeric.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.pollIntervalNumeric.Name = "pollIntervalNumeric";
            this.pollIntervalNumeric.Size = new System.Drawing.Size(80, 23);
            this.pollIntervalNumeric.TabIndex = 6;
            this.pollIntervalNumeric.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            //
            // addPollNodeButton
            //
            this.addPollNodeButton.Location = new System.Drawing.Point(610, 54);
            this.addPollNodeButton.Name = "addPollNodeButton";
            this.addPollNodeButton.Size = new System.Drawing.Size(60, 26);
            this.addPollNodeButton.TabIndex = 7;
            this.addPollNodeButton.Text = "Add";
            this.addPollNodeButton.UseVisualStyleBackColor = true;
            this.addPollNodeButton.Click += new System.EventHandler(this.addPollNodeButton_Click);
            //
            // removePollNodeButton
            //
            this.removePollNodeButton.Location = new System.Drawing.Point(680, 54);
            this.removePollNodeButton.Name = "removePollNodeButton";
            this.removePollNodeButton.Size = new System.Drawing.Size(70, 26);
            this.removePollNodeButton.TabIndex = 8;
            this.removePollNodeButton.Text = "Remove";
            this.removePollNodeButton.UseVisualStyleBackColor = true;
            this.removePollNodeButton.Click += new System.EventHandler(this.removePollNodeButton_Click);
            //
            // pollButtonPanel
            //
            this.pollButtonPanel.Controls.Add(this.startPollingButton);
            this.pollButtonPanel.Controls.Add(this.stopPollingButton);
            this.pollButtonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pollButtonPanel.Location = new System.Drawing.Point(3, 117);
            this.pollButtonPanel.Name = "pollButtonPanel";
            this.pollButtonPanel.Size = new System.Drawing.Size(916, 32);
            this.pollButtonPanel.TabIndex = 1;
            //
            // startPollingButton
            //
            this.startPollingButton.Location = new System.Drawing.Point(4, 4);
            this.startPollingButton.Name = "startPollingButton";
            this.startPollingButton.Size = new System.Drawing.Size(120, 28);
            this.startPollingButton.TabIndex = 0;
            this.startPollingButton.Text = "▶ Start Polling";
            this.startPollingButton.UseVisualStyleBackColor = true;
            this.startPollingButton.Click += new System.EventHandler(this.startPollingButton_Click);
            //
            // stopPollingButton
            //
            this.stopPollingButton.Enabled = false;
            this.stopPollingButton.Location = new System.Drawing.Point(132, 4);
            this.stopPollingButton.Name = "stopPollingButton";
            this.stopPollingButton.Size = new System.Drawing.Size(120, 28);
            this.stopPollingButton.TabIndex = 1;
            this.stopPollingButton.Text = "■ Stop Polling";
            this.stopPollingButton.UseVisualStyleBackColor = true;
            this.stopPollingButton.Click += new System.EventHandler(this.stopPollingButton_Click);
            //
            // pollDataGridView
            //
            this.pollDataGridView.AllowUserToAddRows = false;
            this.pollDataGridView.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.pollDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.pollDataGridView.AutoGenerateColumns = false;
            this.pollDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pollDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.pollDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.pollDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPollPlot,
            this.colPollNodeId,
            this.colPollValue,
            this.colPollTs,
            this.colPollStatus,
            this.colPollCount});
            this.pollDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pollDataGridView.Location = new System.Drawing.Point(3, 155);
            this.pollDataGridView.Name = "pollDataGridView";
            this.pollDataGridView.RowHeadersVisible = false;
            this.pollDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.pollDataGridView.Size = new System.Drawing.Size(916, 218);
            this.pollDataGridView.TabIndex = 2;
            //
            // colPollPlot
            //
            this.colPollPlot.DataPropertyName = "Plot";
            this.colPollPlot.HeaderText = "Trend";
            this.colPollPlot.MinimumWidth = 45;
            this.colPollPlot.Name = "colPollPlot";
            this.colPollPlot.Width = 50;
            //
            // colPollNodeId
            //
            this.colPollNodeId.DataPropertyName = "DisplayText";
            this.colPollNodeId.HeaderText = "Node ID";
            this.colPollNodeId.MinimumWidth = 100;
            this.colPollNodeId.Name = "colPollNodeId";
            this.colPollNodeId.ReadOnly = true;
            this.colPollNodeId.Width = 240;
            //
            // colPollValue
            //
            this.colPollValue.DataPropertyName = "Value";
            this.colPollValue.HeaderText = "Value";
            this.colPollValue.MinimumWidth = 80;
            this.colPollValue.Name = "colPollValue";
            this.colPollValue.ReadOnly = true;
            this.colPollValue.Width = 160;
            //
            // colPollTs
            //
            this.colPollTs.DataPropertyName = "Timestamp";
            this.colPollTs.HeaderText = "Timestamp";
            this.colPollTs.MinimumWidth = 80;
            this.colPollTs.Name = "colPollTs";
            this.colPollTs.ReadOnly = true;
            this.colPollTs.Width = 110;
            //
            // colPollStatus
            //
            this.colPollStatus.DataPropertyName = "Status";
            this.colPollStatus.HeaderText = "Status";
            this.colPollStatus.MinimumWidth = 50;
            this.colPollStatus.Name = "colPollStatus";
            this.colPollStatus.ReadOnly = true;
            this.colPollStatus.Width = 70;
            //
            // colPollCount
            //
            this.colPollCount.DataPropertyName = "UpdateCount";
            this.colPollCount.HeaderText = "Count";
            this.colPollCount.MinimumWidth = 50;
            this.colPollCount.Name = "colPollCount";
            this.colPollCount.ReadOnly = true;
            this.colPollCount.Width = 60;
            //
            // subscriptionTabPage
            //
            this.subscriptionTabPage.Controls.Add(this.subTabLayout);
            this.subscriptionTabPage.Location = new System.Drawing.Point(4, 24);
            this.subscriptionTabPage.Name = "subscriptionTabPage";
            this.subscriptionTabPage.Size = new System.Drawing.Size(922, 376);
            this.subscriptionTabPage.TabIndex = 1;
            this.subscriptionTabPage.Text = "  Subscription  ";
            this.subscriptionTabPage.UseVisualStyleBackColor = true;
            //
            // subTabLayout
            //
            this.subTabLayout.ColumnCount = 1;
            this.subTabLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.subTabLayout.Controls.Add(this.subNodeGroupBox, 0, 0);
            this.subTabLayout.Controls.Add(this.subDataGridView, 0, 1);
            this.subTabLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.subTabLayout.Location = new System.Drawing.Point(0, 0);
            this.subTabLayout.Name = "subTabLayout";
            this.subTabLayout.RowCount = 2;
            this.subTabLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 114F));
            this.subTabLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.subTabLayout.Size = new System.Drawing.Size(922, 376);
            this.subTabLayout.TabIndex = 0;
            //
            // subNodeGroupBox
            //
            this.subNodeGroupBox.Controls.Add(this.subSessionLabel);
            this.subNodeGroupBox.Controls.Add(this.subSessionTextBox);
            this.subNodeGroupBox.Controls.Add(this.setSubSessionButton);
            this.subNodeGroupBox.Controls.Add(this.subNodeIdLabel);
            this.subNodeGroupBox.Controls.Add(this.subNodeIdTextBox);
            this.subNodeGroupBox.Controls.Add(this.subIntervalLabel);
            this.subNodeGroupBox.Controls.Add(this.subIntervalNumeric);
            this.subNodeGroupBox.Controls.Add(this.addSubNodeButton);
            this.subNodeGroupBox.Controls.Add(this.unsubscribeSubNodeButton);
            this.subNodeGroupBox.Controls.Add(this.removeSubNodeButton);
            this.subNodeGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.subNodeGroupBox.Location = new System.Drawing.Point(3, 3);
            this.subNodeGroupBox.Name = "subNodeGroupBox";
            this.subNodeGroupBox.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.subNodeGroupBox.Size = new System.Drawing.Size(916, 108);
            this.subNodeGroupBox.TabIndex = 0;
            this.subNodeGroupBox.TabStop = false;
            this.subNodeGroupBox.Text = "Node Management";
            //
            // subSessionLabel
            //
            this.subSessionLabel.AutoSize = true;
            this.subSessionLabel.Location = new System.Drawing.Point(8, 26);
            this.subSessionLabel.Name = "subSessionLabel";
            this.subSessionLabel.Size = new System.Drawing.Size(52, 15);
            this.subSessionLabel.TabIndex = 0;
            this.subSessionLabel.Text = "Session:";
            //
            // subSessionTextBox
            //
            this.subSessionTextBox.Location = new System.Drawing.Point(75, 23);
            this.subSessionTextBox.MaxLength = 128;
            this.subSessionTextBox.Name = "subSessionTextBox";
            this.subSessionTextBox.PlaceholderText = "Subscription session name";
            this.subSessionTextBox.Size = new System.Drawing.Size(330, 23);
            this.subSessionTextBox.TabIndex = 1;
            //
            // setSubSessionButton
            //
            this.setSubSessionButton.Location = new System.Drawing.Point(415, 22);
            this.setSubSessionButton.Name = "setSubSessionButton";
            this.setSubSessionButton.Size = new System.Drawing.Size(60, 26);
            this.setSubSessionButton.TabIndex = 2;
            this.setSubSessionButton.Text = "설정";
            this.setSubSessionButton.UseVisualStyleBackColor = true;
            this.setSubSessionButton.Click += new System.EventHandler(this.setSubSessionButton_Click);
            //
            // subNodeIdLabel
            //
            this.subNodeIdLabel.AutoSize = true;
            this.subNodeIdLabel.Location = new System.Drawing.Point(8, 58);
            this.subNodeIdLabel.Name = "subNodeIdLabel";
            this.subNodeIdLabel.Size = new System.Drawing.Size(54, 15);
            this.subNodeIdLabel.TabIndex = 3;
            this.subNodeIdLabel.Text = "Node ID:";
            //
            // subNodeIdTextBox
            //
            this.subNodeIdTextBox.Location = new System.Drawing.Point(75, 55);
            this.subNodeIdTextBox.Name = "subNodeIdTextBox";
            this.subNodeIdTextBox.PlaceholderText = "ns=2;s=MyNode  or  ns=2;i=1001";
            this.subNodeIdTextBox.Size = new System.Drawing.Size(330, 23);
            this.subNodeIdTextBox.TabIndex = 4;
            //
            // subIntervalLabel
            //
            this.subIntervalLabel.AutoSize = true;
            this.subIntervalLabel.Location = new System.Drawing.Point(420, 58);
            this.subIntervalLabel.Name = "subIntervalLabel";
            this.subIntervalLabel.Size = new System.Drawing.Size(109, 15);
            this.subIntervalLabel.TabIndex = 5;
            this.subIntervalLabel.Text = "Pub. Interval (ms):";
            //
            // subIntervalNumeric
            //
            this.subIntervalNumeric.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.subIntervalNumeric.Location = new System.Drawing.Point(545, 55);
            this.subIntervalNumeric.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.subIntervalNumeric.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.subIntervalNumeric.Name = "subIntervalNumeric";
            this.subIntervalNumeric.Size = new System.Drawing.Size(80, 23);
            this.subIntervalNumeric.TabIndex = 6;
            this.subIntervalNumeric.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            //
            // addSubNodeButton
            //
            this.addSubNodeButton.Location = new System.Drawing.Point(640, 54);
            this.addSubNodeButton.Name = "addSubNodeButton";
            this.addSubNodeButton.Size = new System.Drawing.Size(80, 26);
            this.addSubNodeButton.TabIndex = 7;
            this.addSubNodeButton.Text = "Subscribe";
            this.addSubNodeButton.UseVisualStyleBackColor = true;
            this.addSubNodeButton.Click += new System.EventHandler(this.addSubNodeButton_Click);
            //
            // unsubscribeSubNodeButton
            //
            this.unsubscribeSubNodeButton.Location = new System.Drawing.Point(726, 54);
            this.unsubscribeSubNodeButton.Name = "unsubscribeSubNodeButton";
            this.unsubscribeSubNodeButton.Size = new System.Drawing.Size(80, 26);
            this.unsubscribeSubNodeButton.TabIndex = 8;
            this.unsubscribeSubNodeButton.Text = "구독 해지";
            this.unsubscribeSubNodeButton.UseVisualStyleBackColor = true;
            this.unsubscribeSubNodeButton.Click += new System.EventHandler(this.unsubscribeSubNodeButton_Click);
            //
            // removeSubNodeButton
            //
            this.removeSubNodeButton.Location = new System.Drawing.Point(812, 54);
            this.removeSubNodeButton.Name = "removeSubNodeButton";
            this.removeSubNodeButton.Size = new System.Drawing.Size(70, 26);
            this.removeSubNodeButton.TabIndex = 9;
            this.removeSubNodeButton.Text = "Remove";
            this.removeSubNodeButton.UseVisualStyleBackColor = true;
            this.removeSubNodeButton.Click += new System.EventHandler(this.removeSubNodeButton_Click);
            //
            // subDataGridView
            //
            this.subDataGridView.AllowUserToAddRows = false;
            this.subDataGridView.AllowUserToDeleteRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(255)))), ((int)(((byte)(248)))));
            this.subDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.subDataGridView.AutoGenerateColumns = false;
            this.subDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.subDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.subDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSubPlot,
            this.colSubNodeId,
            this.colSubValue,
            this.colSubTs,
            this.colSubStatus,
            this.colSubCount});
            this.subDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.subDataGridView.Location = new System.Drawing.Point(3, 117);
            this.subDataGridView.Name = "subDataGridView";
            this.subDataGridView.RowHeadersVisible = false;
            this.subDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.subDataGridView.Size = new System.Drawing.Size(916, 256);
            this.subDataGridView.TabIndex = 1;
            //
            // colSubPlot
            //
            this.colSubPlot.DataPropertyName = "Plot";
            this.colSubPlot.HeaderText = "Trend";
            this.colSubPlot.MinimumWidth = 45;
            this.colSubPlot.Name = "colSubPlot";
            this.colSubPlot.Width = 50;
            //
            // colSubNodeId
            //
            this.colSubNodeId.DataPropertyName = "DisplayText";
            this.colSubNodeId.HeaderText = "Node ID";
            this.colSubNodeId.MinimumWidth = 100;
            this.colSubNodeId.Name = "colSubNodeId";
            this.colSubNodeId.ReadOnly = true;
            this.colSubNodeId.Width = 240;
            //
            // colSubValue
            //
            this.colSubValue.DataPropertyName = "Value";
            this.colSubValue.HeaderText = "Value";
            this.colSubValue.MinimumWidth = 80;
            this.colSubValue.Name = "colSubValue";
            this.colSubValue.ReadOnly = true;
            this.colSubValue.Width = 160;
            //
            // colSubTs
            //
            this.colSubTs.DataPropertyName = "Timestamp";
            this.colSubTs.HeaderText = "Timestamp";
            this.colSubTs.MinimumWidth = 80;
            this.colSubTs.Name = "colSubTs";
            this.colSubTs.ReadOnly = true;
            this.colSubTs.Width = 110;
            //
            // colSubStatus
            //
            this.colSubStatus.DataPropertyName = "Status";
            this.colSubStatus.HeaderText = "Status";
            this.colSubStatus.MinimumWidth = 50;
            this.colSubStatus.Name = "colSubStatus";
            this.colSubStatus.ReadOnly = true;
            this.colSubStatus.Width = 70;
            //
            // colSubCount
            //
            this.colSubCount.DataPropertyName = "UpdateCount";
            this.colSubCount.HeaderText = "Count";
            this.colSubCount.MinimumWidth = 50;
            this.colSubCount.Name = "colSubCount";
            this.colSubCount.ReadOnly = true;
            this.colSubCount.Width = 60;
            //
            // logGroupBox
            //
            this.logGroupBox.Controls.Add(this.logRichTextBox);
            this.logGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logGroupBox.Location = new System.Drawing.Point(7, 543);
            this.logGroupBox.Name = "logGroupBox";
            this.logGroupBox.Size = new System.Drawing.Size(930, 159);
            this.logGroupBox.TabIndex = 2;
            this.logGroupBox.TabStop = false;
            this.logGroupBox.Text = "Log";
            //
            // logRichTextBox
            //
            this.logRichTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.logRichTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.logRichTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logRichTextBox.Font = new System.Drawing.Font("Consolas", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logRichTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(220)))), ((int)(((byte)(100)))));
            this.logRichTextBox.Location = new System.Drawing.Point(3, 19);
            this.logRichTextBox.Name = "logRichTextBox";
            this.logRichTextBox.ReadOnly = true;
            this.logRichTextBox.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.logRichTextBox.Size = new System.Drawing.Size(924, 137);
            this.logRichTextBox.TabIndex = 0;
            this.logRichTextBox.Text = "";
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 755);
            this.Controls.Add(this.mainLayout);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(920, 734);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OPC UA Poll & Subscription Tester";
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.mainLayout.ResumeLayout(false);
            this.connectionGroupBox.ResumeLayout(false);
            this.connectionGroupBox.PerformLayout();
            this.mainTabControl.ResumeLayout(false);
            this.pollingTabPage.ResumeLayout(false);
            this.pollTabLayout.ResumeLayout(false);
            this.pollNodeGroupBox.ResumeLayout(false);
            this.pollNodeGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pollIntervalNumeric)).EndInit();
            this.pollButtonPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pollDataGridView)).EndInit();
            this.subscriptionTabPage.ResumeLayout(false);
            this.subTabLayout.ResumeLayout(false);
            this.subNodeGroupBox.ResumeLayout(false);
            this.subNodeGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.subIntervalNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.subDataGridView)).EndInit();
            this.logGroupBox.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.TableLayoutPanel mainLayout;

        // Connection
        private System.Windows.Forms.GroupBox connectionGroupBox;
        private System.Windows.Forms.Label endpointUrlLabel;
        private System.Windows.Forms.TextBox endpointUrlTextBox;
        private System.Windows.Forms.Label securityLabel;
        private System.Windows.Forms.ComboBox securityComboBox;
        private System.Windows.Forms.Button connectButton;
        private System.Windows.Forms.Button disconnectButton;
        private System.Windows.Forms.Button viewTrendButton;

        // TabControl
        private System.Windows.Forms.TabControl mainTabControl;
        private System.Windows.Forms.TabPage pollingTabPage;
        private System.Windows.Forms.TabPage subscriptionTabPage;

        // Polling tab
        private System.Windows.Forms.TableLayoutPanel pollTabLayout;
        private System.Windows.Forms.GroupBox pollNodeGroupBox;
        private System.Windows.Forms.Label pollSessionLabel;
        private System.Windows.Forms.TextBox pollSessionTextBox;
        private System.Windows.Forms.Button setPollSessionButton;
        private System.Windows.Forms.Label pollNodeIdLabel;
        private System.Windows.Forms.TextBox pollNodeIdTextBox;
        private System.Windows.Forms.Label pollIntervalLabel;
        private System.Windows.Forms.NumericUpDown pollIntervalNumeric;
        private System.Windows.Forms.Button addPollNodeButton;
        private System.Windows.Forms.Button removePollNodeButton;
        private System.Windows.Forms.Panel pollButtonPanel;
        private System.Windows.Forms.Button startPollingButton;
        private System.Windows.Forms.Button stopPollingButton;
        private System.Windows.Forms.DataGridView pollDataGridView;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colPollPlot;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPollNodeId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPollValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPollTs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPollStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPollCount;

        // Subscription tab
        private System.Windows.Forms.TableLayoutPanel subTabLayout;
        private System.Windows.Forms.GroupBox subNodeGroupBox;
        private System.Windows.Forms.Label subSessionLabel;
        private System.Windows.Forms.TextBox subSessionTextBox;
        private System.Windows.Forms.Button setSubSessionButton;
        private System.Windows.Forms.Label subNodeIdLabel;
        private System.Windows.Forms.TextBox subNodeIdTextBox;
        private System.Windows.Forms.Label subIntervalLabel;
        private System.Windows.Forms.NumericUpDown subIntervalNumeric;
        private System.Windows.Forms.Button addSubNodeButton;
        private System.Windows.Forms.Button unsubscribeSubNodeButton;
        private System.Windows.Forms.Button removeSubNodeButton;
        private System.Windows.Forms.DataGridView subDataGridView;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSubPlot;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubNodeId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubTs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubCount;

        // Log
        private System.Windows.Forms.GroupBox logGroupBox;
        private System.Windows.Forms.RichTextBox logRichTextBox;
    }
}
