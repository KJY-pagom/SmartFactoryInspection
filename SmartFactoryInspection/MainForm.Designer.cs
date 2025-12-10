namespace SmartFactoryInspection
{
    partial class MainForm
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabInspection = new System.Windows.Forms.TabPage();
            this.grpResult = new System.Windows.Forms.GroupBox();
            this.txtResult = new System.Windows.Forms.RichTextBox();
            this.grpCriteria = new System.Windows.Forms.GroupBox();
            this.txtCriteria = new System.Windows.Forms.RichTextBox();
            this.grpPartInfo = new System.Windows.Forms.GroupBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnBatchInspect = new System.Windows.Forms.Button();
            this.btnInspect = new System.Windows.Forms.Button();
            this.txtWeight = new System.Windows.Forms.TextBox();
            this.lblWeight = new System.Windows.Forms.Label();
            this.txtHeight = new System.Windows.Forms.TextBox();
            this.lblHeight = new System.Windows.Forms.Label();
            this.txtWidth = new System.Windows.Forms.TextBox();
            this.lblWidth = new System.Windows.Forms.Label();
            this.cmbPartType = new System.Windows.Forms.ComboBox();
            this.lblPartType = new System.Windows.Forms.Label();
            this.txtPartName = new System.Windows.Forms.TextBox();
            this.lblPartName = new System.Windows.Forms.Label();
            this.txtPartID = new System.Windows.Forms.TextBox();
            this.lblPartID = new System.Windows.Forms.Label();
            this.tabStatistics = new System.Windows.Forms.TabPage();
            this.grpChart = new System.Windows.Forms.GroupBox();
            this.panelChart = new System.Windows.Forms.Panel();
            this.grpStats = new System.Windows.Forms.GroupBox();
            this.btnRefreshStats = new System.Windows.Forms.Button();
            this.progressPassRate = new System.Windows.Forms.ProgressBar();
            this.lblPassRate = new System.Windows.Forms.Label();
            this.lblFailed = new System.Windows.Forms.Label();
            this.lblPassed = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.tabHistory = new System.Windows.Forms.TabPage();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.colPartID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPartName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPartType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWidth = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colResult = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFailReason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInspectionTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnExport = new System.Windows.Forms.Button();
            this.lblHistoryCount = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabInspection.SuspendLayout();
            this.grpResult.SuspendLayout();
            this.grpCriteria.SuspendLayout();
            this.grpPartInfo.SuspendLayout();
            this.tabStatistics.SuspendLayout();
            this.grpChart.SuspendLayout();
            this.grpStats.SuspendLayout();
            this.tabHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1184, 60);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1184, 60);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🏭 스마트 팩토리 부품 검수 시스템";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabInspection);
            this.tabControl.Controls.Add(this.tabStatistics);
            this.tabControl.Controls.Add(this.tabHistory);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.tabControl.Location = new System.Drawing.Point(0, 60);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1184, 621);
            this.tabControl.TabIndex = 1;
            // 
            // tabInspection
            // 
            this.tabInspection.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabInspection.Controls.Add(this.grpResult);
            this.tabInspection.Controls.Add(this.grpCriteria);
            this.tabInspection.Controls.Add(this.grpPartInfo);
            this.tabInspection.Location = new System.Drawing.Point(4, 32);
            this.tabInspection.Name = "tabInspection";
            this.tabInspection.Padding = new System.Windows.Forms.Padding(3);
            this.tabInspection.Size = new System.Drawing.Size(1176, 585);
            this.tabInspection.TabIndex = 0;
            this.tabInspection.Text = "부품 검수";
            // 
            // grpResult
            // 
            this.grpResult.Controls.Add(this.txtResult);
            this.grpResult.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.grpResult.Location = new System.Drawing.Point(390, 20);
            this.grpResult.Name = "grpResult";
            this.grpResult.Size = new System.Drawing.Size(760, 550);
            this.grpResult.TabIndex = 2;
            this.grpResult.TabStop = false;
            this.grpResult.Text = "검수 결과";
            // 
            // txtResult
            // 
            this.txtResult.BackColor = System.Drawing.Color.White;
            this.txtResult.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtResult.Location = new System.Drawing.Point(10, 25);
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new System.Drawing.Size(740, 515);
            this.txtResult.TabIndex = 0;
            this.txtResult.Text = "";
            // 
            // grpCriteria
            // 
            this.grpCriteria.Controls.Add(this.txtCriteria);
            this.grpCriteria.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.grpCriteria.Location = new System.Drawing.Point(20, 350);
            this.grpCriteria.Name = "grpCriteria";
            this.grpCriteria.Size = new System.Drawing.Size(350, 220);
            this.grpCriteria.TabIndex = 1;
            this.grpCriteria.TabStop = false;
            this.grpCriteria.Text = "검수 기준";
            // 
            // txtCriteria
            // 
            this.txtCriteria.BackColor = System.Drawing.Color.White;
            this.txtCriteria.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.txtCriteria.Location = new System.Drawing.Point(10, 25);
            this.txtCriteria.Name = "txtCriteria";
            this.txtCriteria.ReadOnly = true;
            this.txtCriteria.Size = new System.Drawing.Size(330, 180);
            this.txtCriteria.TabIndex = 0;
            this.txtCriteria.Text = "";
            // 
            // grpPartInfo
            // 
            this.grpPartInfo.Controls.Add(this.btnClear);
            this.grpPartInfo.Controls.Add(this.btnBatchInspect);
            this.grpPartInfo.Controls.Add(this.btnInspect);
            this.grpPartInfo.Controls.Add(this.txtWeight);
            this.grpPartInfo.Controls.Add(this.lblWeight);
            this.grpPartInfo.Controls.Add(this.txtHeight);
            this.grpPartInfo.Controls.Add(this.lblHeight);
            this.grpPartInfo.Controls.Add(this.txtWidth);
            this.grpPartInfo.Controls.Add(this.lblWidth);
            this.grpPartInfo.Controls.Add(this.cmbPartType);
            this.grpPartInfo.Controls.Add(this.lblPartType);
            this.grpPartInfo.Controls.Add(this.txtPartName);
            this.grpPartInfo.Controls.Add(this.lblPartName);
            this.grpPartInfo.Controls.Add(this.txtPartID);
            this.grpPartInfo.Controls.Add(this.lblPartID);
            this.grpPartInfo.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.grpPartInfo.Location = new System.Drawing.Point(20, 20);
            this.grpPartInfo.Name = "grpPartInfo";
            this.grpPartInfo.Size = new System.Drawing.Size(350, 320);
            this.grpPartInfo.TabIndex = 0;
            this.grpPartInfo.TabStop = false;
            this.grpPartInfo.Text = "부품 정보 입력";
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(240, 270);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(80, 35);
            this.btnClear.TabIndex = 14;
            this.btnClear.Text = "초기화";
            this.btnClear.UseVisualStyleBackColor = false;
            
            // 
            // btnBatchInspect
            // 
            this.btnBatchInspect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnBatchInspect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBatchInspect.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.btnBatchInspect.ForeColor = System.Drawing.Color.White;
            this.btnBatchInspect.Location = new System.Drawing.Point(130, 270);
            this.btnBatchInspect.Name = "btnBatchInspect";
            this.btnBatchInspect.Size = new System.Drawing.Size(100, 35);
            this.btnBatchInspect.TabIndex = 13;
            this.btnBatchInspect.Text = "배치 검수";
            this.btnBatchInspect.UseVisualStyleBackColor = false;
            this.btnBatchInspect.Click += new System.EventHandler(this.btnBatchInspect_Click);
            // 
            // btnInspect
            // 
            this.btnInspect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnInspect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInspect.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.btnInspect.ForeColor = System.Drawing.Color.White;
            this.btnInspect.Location = new System.Drawing.Point(20, 270);
            this.btnInspect.Name = "btnInspect";
            this.btnInspect.Size = new System.Drawing.Size(100, 35);
            this.btnInspect.TabIndex = 12;
            this.btnInspect.Text = "검수 시작";
            this.btnInspect.UseVisualStyleBackColor = false;
            this.btnInspect.Click += new System.EventHandler(this.btnInspect_Click);
            // 
            // txtWeight
            // 
            this.txtWeight.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.txtWeight.Location = new System.Drawing.Point(120, 228);
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(200, 27);
            this.txtWeight.TabIndex = 11;
            // 
            // lblWeight
            // 
            this.lblWeight.AutoSize = true;
            this.lblWeight.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblWeight.Location = new System.Drawing.Point(20, 232);
            this.lblWeight.Name = "lblWeight";
            this.lblWeight.Size = new System.Drawing.Size(70, 20);
            this.lblWeight.TabIndex = 10;
            this.lblWeight.Text = "중량 (g):";
            // 
            // txtHeight
            // 
            this.txtHeight.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.txtHeight.Location = new System.Drawing.Point(120, 188);
            this.txtHeight.Name = "txtHeight";
            this.txtHeight.Size = new System.Drawing.Size(200, 27);
            this.txtHeight.TabIndex = 9;
            // 
            // lblHeight
            // 
            this.lblHeight.AutoSize = true;
            this.lblHeight.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblHeight.Location = new System.Drawing.Point(20, 192);
            this.lblHeight.Name = "lblHeight";
            this.lblHeight.Size = new System.Drawing.Size(93, 20);
            this.lblHeight.TabIndex = 8;
            this.lblHeight.Text = "높이 (mm):";
            // 
            // txtWidth
            // 
            this.txtWidth.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.txtWidth.Location = new System.Drawing.Point(120, 148);
            this.txtWidth.Name = "txtWidth";
            this.txtWidth.Size = new System.Drawing.Size(200, 27);
            this.txtWidth.TabIndex = 7;
            // 
            // lblWidth
            // 
            this.lblWidth.AutoSize = true;
            this.lblWidth.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblWidth.Location = new System.Drawing.Point(20, 152);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.Size = new System.Drawing.Size(77, 20);
            this.lblWidth.TabIndex = 6;
            this.lblWidth.Text = "폭 (mm):";
            // 
            // cmbPartType
            // 
            this.cmbPartType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPartType.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.cmbPartType.FormattingEnabled = true;
            this.cmbPartType.Items.AddRange(new object[] {
            "브레이크패드",
            "타이어밸브",
            "오일필터"});
            this.cmbPartType.Location = new System.Drawing.Point(120, 108);
            this.cmbPartType.Name = "cmbPartType";
            this.cmbPartType.Size = new System.Drawing.Size(200, 28);
            this.cmbPartType.TabIndex = 5;
            this.cmbPartType.SelectedIndexChanged += new System.EventHandler(this.cmbPartType_SelectedIndexChanged);
            // 
            // lblPartType
            // 
            this.lblPartType.AutoSize = true;
            this.lblPartType.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblPartType.Location = new System.Drawing.Point(20, 112);
            this.lblPartType.Name = "lblPartType";
            this.lblPartType.Size = new System.Drawing.Size(84, 20);
            this.lblPartType.TabIndex = 4;
            this.lblPartType.Text = "부품 타입:";
            // 
            // txtPartName
            // 
            this.txtPartName.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.txtPartName.Location = new System.Drawing.Point(120, 68);
            this.txtPartName.Name = "txtPartName";
            this.txtPartName.Size = new System.Drawing.Size(200, 27);
            this.txtPartName.TabIndex = 3;
            // 
            // lblPartName
            // 
            this.lblPartName.AutoSize = true;
            this.lblPartName.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblPartName.Location = new System.Drawing.Point(20, 72);
            this.lblPartName.Name = "lblPartName";
            this.lblPartName.Size = new System.Drawing.Size(84, 20);
            this.lblPartName.TabIndex = 2;
            this.lblPartName.Text = "부품 이름:";
            // 
            // txtPartID
            // 
            this.txtPartID.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.txtPartID.Location = new System.Drawing.Point(120, 28);
            this.txtPartID.Name = "txtPartID";
            this.txtPartID.ReadOnly = true;
            this.txtPartID.Size = new System.Drawing.Size(200, 27);
            this.txtPartID.TabIndex = 1;
            // 
            // lblPartID
            // 
            this.lblPartID.AutoSize = true;
            this.lblPartID.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblPartID.Location = new System.Drawing.Point(20, 32);
            this.lblPartID.Name = "lblPartID";
            this.lblPartID.Size = new System.Drawing.Size(68, 20);
            this.lblPartID.TabIndex = 0;
            this.lblPartID.Text = "부품 ID:";
            // 
            // tabStatistics
            // 
            this.tabStatistics.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabStatistics.Controls.Add(this.grpChart);
            this.tabStatistics.Controls.Add(this.grpStats);
            this.tabStatistics.Location = new System.Drawing.Point(4, 32);
            this.tabStatistics.Name = "tabStatistics";
            this.tabStatistics.Padding = new System.Windows.Forms.Padding(3);
            this.tabStatistics.Size = new System.Drawing.Size(1176, 585);
            this.tabStatistics.TabIndex = 1;
            this.tabStatistics.Text = "통계";
            // 
            // grpChart
            // 
            this.grpChart.Controls.Add(this.panelChart);
            this.grpChart.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.grpChart.Location = new System.Drawing.Point(440, 20);
            this.grpChart.Name = "grpChart";
            this.grpChart.Size = new System.Drawing.Size(710, 280);
            this.grpChart.TabIndex = 1;
            this.grpChart.TabStop = false;
            this.grpChart.Text = "부품 타입별 합격률";
            // 
            // panelChart
            // 
            this.panelChart.BackColor = System.Drawing.Color.White;
            this.panelChart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelChart.Location = new System.Drawing.Point(10, 25);
            this.panelChart.Name = "panelChart";
            this.panelChart.Size = new System.Drawing.Size(690, 245);
            this.panelChart.TabIndex = 0;
            this.panelChart.Paint += new System.Windows.Forms.PaintEventHandler(this.panelChart_Paint);
            // 
            // grpStats
            // 
            this.grpStats.Controls.Add(this.btnRefreshStats);
            this.grpStats.Controls.Add(this.progressPassRate);
            this.grpStats.Controls.Add(this.lblPassRate);
            this.grpStats.Controls.Add(this.lblFailed);
            this.grpStats.Controls.Add(this.lblPassed);
            this.grpStats.Controls.Add(this.lblTotal);
            this.grpStats.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.grpStats.Location = new System.Drawing.Point(20, 20);
            this.grpStats.Name = "grpStats";
            this.grpStats.Size = new System.Drawing.Size(400, 280);
            this.grpStats.TabIndex = 0;
            this.grpStats.TabStop = false;
            this.grpStats.Text = "검수 통계";
            // 
            // btnRefreshStats
            // 
            this.btnRefreshStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnRefreshStats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshStats.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefreshStats.ForeColor = System.Drawing.Color.White;
            this.btnRefreshStats.Location = new System.Drawing.Point(130, 225);
            this.btnRefreshStats.Name = "btnRefreshStats";
            this.btnRefreshStats.Size = new System.Drawing.Size(140, 35);
            this.btnRefreshStats.TabIndex = 5;
            this.btnRefreshStats.Text = "통계 새로고침";
            this.btnRefreshStats.UseVisualStyleBackColor = false;
            this.btnRefreshStats.Click += new System.EventHandler(this.btnRefreshStats_Click);
            // 
            // progressPassRate
            // 
            this.progressPassRate.Location = new System.Drawing.Point(30, 190);
            this.progressPassRate.Name = "progressPassRate";
            this.progressPassRate.Size = new System.Drawing.Size(340, 25);
            this.progressPassRate.TabIndex = 4;
            // 
            // lblPassRate
            // 
            this.lblPassRate.AutoSize = true;
            this.lblPassRate.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblPassRate.Location = new System.Drawing.Point(30, 155);
            this.lblPassRate.Name = "lblPassRate";
            this.lblPassRate.Size = new System.Drawing.Size(128, 28);
            this.lblPassRate.TabIndex = 3;
            this.lblPassRate.Text = "합격률: 0%";
            // 
            // lblFailed
            // 
            this.lblFailed.AutoSize = true;
            this.lblFailed.Font = new System.Drawing.Font("맑은 고딕", 12F);
            this.lblFailed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.lblFailed.Location = new System.Drawing.Point(30, 115);
            this.lblFailed.Name = "lblFailed";
            this.lblFailed.Size = new System.Drawing.Size(104, 28);
            this.lblFailed.TabIndex = 2;
            this.lblFailed.Text = "불합격: 0";
            // 
            // lblPassed
            // 
            this.lblPassed.AutoSize = true;
            this.lblPassed.Font = new System.Drawing.Font("맑은 고딕", 12F);
            this.lblPassed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.lblPassed.Location = new System.Drawing.Point(30, 75);
            this.lblPassed.Name = "lblPassed";
            this.lblPassed.Size = new System.Drawing.Size(83, 28);
            this.lblPassed.TabIndex = 1;
            this.lblPassed.Text = "합격: 0";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("맑은 고딕", 12F);
            this.lblTotal.Location = new System.Drawing.Point(30, 35);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(158, 28);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "총 검수 수량: 0";
            // 
            // tabHistory
            // 
            this.tabHistory.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabHistory.Controls.Add(this.dgvHistory);
            this.tabHistory.Controls.Add(this.btnExport);
            this.tabHistory.Controls.Add(this.lblHistoryCount);
            this.tabHistory.Location = new System.Drawing.Point(4, 32);
            this.tabHistory.Name = "tabHistory";
            this.tabHistory.Size = new System.Drawing.Size(1176, 585);
            this.tabHistory.TabIndex = 2;
            this.tabHistory.Text = "검수 이력";
            // 
            // dgvHistory
            // 
            this.dgvHistory.AllowUserToAddRows = false;
            this.dgvHistory.AllowUserToDeleteRows = false;
            this.dgvHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPartID,
            this.colPartName,
            this.colPartType,
            this.colWidth,
            this.colHeight,
            this.colWeight,
            this.colResult,
            this.colFailReason,
            this.colInspectionTime});
            this.dgvHistory.Location = new System.Drawing.Point(20, 55);
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.RowHeadersWidth = 51;
            this.dgvHistory.RowTemplate.Height = 27;
            this.dgvHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistory.Size = new System.Drawing.Size(1130, 500);
            this.dgvHistory.TabIndex = 2;
            // 
            // colPartID
            // 
            this.colPartID.HeaderText = "부품 ID";
            this.colPartID.MinimumWidth = 6;
            this.colPartID.Name = "colPartID";
            this.colPartID.ReadOnly = true;
            // 
            // colPartName
            // 
            this.colPartName.HeaderText = "부품 이름";
            this.colPartName.MinimumWidth = 6;
            this.colPartName.Name = "colPartName";
            this.colPartName.ReadOnly = true;
            // 
            // colPartType
            // 
            this.colPartType.HeaderText = "타입";
            this.colPartType.MinimumWidth = 6;
            this.colPartType.Name = "colPartType";
            this.colPartType.ReadOnly = true;
            // 
            // colWidth
            // 
            this.colWidth.HeaderText = "폭(mm)";
            this.colWidth.MinimumWidth = 6;
            this.colWidth.Name = "colWidth";
            this.colWidth.ReadOnly = true;
            // 
            // colHeight
            // 
            this.colHeight.HeaderText = "높이(mm)";
            this.colHeight.MinimumWidth = 6;
            this.colHeight.Name = "colHeight";
            this.colHeight.ReadOnly = true;
            // 
            // colWeight
            // 
            this.colWeight.HeaderText = "중량(g)";
            this.colWeight.MinimumWidth = 6;
            this.colWeight.Name = "colWeight";
            this.colWeight.ReadOnly = true;
            // 
            // colResult
            // 
            this.colResult.HeaderText = "결과";
            this.colResult.MinimumWidth = 6;
            this.colResult.Name = "colResult";
            this.colResult.ReadOnly = true;
            // 
            // colFailReason
            // 
            this.colFailReason.HeaderText = "불량 사유";
            this.colFailReason.MinimumWidth = 6;
            this.colFailReason.Name = "colFailReason";
            this.colFailReason.ReadOnly = true;
            // 
            // colInspectionTime
            // 
            this.colInspectionTime.HeaderText = "검수 시간";
            this.colInspectionTime.MinimumWidth = 6;
            this.colInspectionTime.Name = "colInspectionTime";
            this.colInspectionTime.ReadOnly = true;
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(1010, 10);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(140, 35);
            this.btnExport.TabIndex = 1;
            this.btnExport.Text = "Excel 내보내기";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // lblHistoryCount
            // 
            this.lblHistoryCount.AutoSize = true;
            this.lblHistoryCount.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lblHistoryCount.Location = new System.Drawing.Point(20, 18);
            this.lblHistoryCount.Name = "lblHistoryCount";
            this.lblHistoryCount.Size = new System.Drawing.Size(144, 23);
            this.lblHistoryCount.TabIndex = 0;
            this.lblHistoryCount.Text = "총 검수 이력: 0건";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1184, 681);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "스마트 팩토리 부품 검수 시스템";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panelHeader.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabInspection.ResumeLayout(false);
            this.grpResult.ResumeLayout(false);
            this.grpCriteria.ResumeLayout(false);
            this.grpPartInfo.ResumeLayout(false);
            this.grpPartInfo.PerformLayout();
            this.tabStatistics.ResumeLayout(false);
            this.grpChart.ResumeLayout(false);
            this.grpStats.ResumeLayout(false);
            this.grpStats.PerformLayout();
            this.tabHistory.ResumeLayout(false);
            this.tabHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabInspection;
        private System.Windows.Forms.TabPage tabStatistics;
        private System.Windows.Forms.TabPage tabHistory;
        private System.Windows.Forms.GroupBox grpPartInfo;
        private System.Windows.Forms.Label lblPartID;
        private System.Windows.Forms.TextBox txtPartID;
        private System.Windows.Forms.Label lblPartName;
        private System.Windows.Forms.TextBox txtPartName;
        private System.Windows.Forms.Label lblPartType;
        private System.Windows.Forms.ComboBox cmbPartType;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.TextBox txtWidth;
        private System.Windows.Forms.Label lblHeight;
        private System.Windows.Forms.TextBox txtHeight;
        private System.Windows.Forms.Label lblWeight;
        private System.Windows.Forms.TextBox txtWeight;
        private System.Windows.Forms.Button btnInspect;
        private System.Windows.Forms.Button btnBatchInspect;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.GroupBox grpCriteria;
        private System.Windows.Forms.RichTextBox txtCriteria;
        private System.Windows.Forms.GroupBox grpResult;
        private System.Windows.Forms.RichTextBox txtResult;
        private System.Windows.Forms.GroupBox grpStats;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblPassed;
        private System.Windows.Forms.Label lblFailed;
        private System.Windows.Forms.Label lblPassRate;
        private System.Windows.Forms.ProgressBar progressPassRate;
        private System.Windows.Forms.Button btnRefreshStats;
        private System.Windows.Forms.GroupBox grpChart;
        private System.Windows.Forms.Panel panelChart;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPartID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPartName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPartType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWidth;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn colResult;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFailReason;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInspectionTime;
        private System.Windows.Forms.Label lblHistoryCount;
        private System.Windows.Forms.Button btnExport;
    }
}