using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartFactoryInspection
{
    public partial class MainForm : Form
    {
        private InspectionSystem inspectionSystem;

        public MainForm()
        {
            InitializeComponent();
            inspectionSystem = new InspectionSystem();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // 초기 설정
            cmbPartType.SelectedIndex = 0;
            GenerateAutoPartID();
            UpdateCriteriaDisplay();

            AppendResultText("시스템이 준비되었습니다.\n", Color.Blue, true);
            AppendResultText("부품 정보를 입력하고 검수를 시작하세요.\n", Color.Gray);
        }

        private void GenerateAutoPartID()
        {
            txtPartID.Text = $"P{DateTime.Now:yyyyMMddHHmmss}";
        }

        private void cmbPartType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateCriteriaDisplay();
        }

        private void UpdateCriteriaDisplay()
        {
            string partType = cmbPartType.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(partType)) return;

            var criteria = inspectionSystem.GetCriteria(partType);
            if (criteria != null)
            {
                txtCriteria.Clear();
                txtCriteria.SelectionFont = new Font("맑은 고딕", 11, FontStyle.Bold);
                txtCriteria.SelectionColor = Color.FromArgb(41, 128, 185);
                txtCriteria.AppendText($"■ {criteria.PartType} 검수 기준\n\n");

                txtCriteria.SelectionFont = new Font("맑은 고딕", 10);
                txtCriteria.SelectionColor = Color.Black;
                txtCriteria.AppendText($"폭(Width)\n");
                txtCriteria.AppendText($"  최소: {criteria.MinWidth} mm\n");
                txtCriteria.AppendText($"  최대: {criteria.MaxWidth} mm\n\n");

                txtCriteria.AppendText($"높이(Height)\n");
                txtCriteria.AppendText($"  최소: {criteria.MinHeight} mm\n");
                txtCriteria.AppendText($"  최대: {criteria.MaxHeight} mm\n\n");

                txtCriteria.AppendText($"중량(Weight)\n");
                txtCriteria.AppendText($"  최소: {criteria.MinWeight} g\n");
                txtCriteria.AppendText($"  최대: {criteria.MaxWeight} g\n");
            }
        }

        private async void btnInspect_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPartID.Text) ||
                    string.IsNullOrWhiteSpace(txtPartName.Text) ||
                    string.IsNullOrWhiteSpace(txtWidth.Text) ||
                    string.IsNullOrWhiteSpace(txtHeight.Text) ||
                    string.IsNullOrWhiteSpace(txtWeight.Text))
                {
                    MessageBox.Show("모든 필드를 입력해주세요.", "입력 오류",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double width = double.Parse(txtWidth.Text);
                double height = double.Parse(txtHeight.Text);
                double weight = double.Parse(txtWeight.Text);

                var part = new CarPart
                {
                    PartID = txtPartID.Text,
                    PartName = txtPartName.Text,
                    PartType = cmbPartType.SelectedItem.ToString(),
                    Width = width,
                    Height = height,
                    Weight = weight
                };

                btnInspect.Enabled = false;
                btnInspect.Text = "검수 중...";

                AppendResultText($"\n{'=',60}\n", Color.Gray);
                AppendResultText($"검수 시작: {part.PartID} - {part.PartName}\n", Color.Blue, true);
                AppendResultText($"{'=',60}\n", Color.Gray);
                AppendResultText($"부품 타입: {part.PartType}\n");
                AppendResultText($"측정 데이터: 폭={width}mm, 높이={height}mm, 중량={weight}g\n");
                AppendResultText("센서 측정 중", Color.DarkCyan);

                for (int i = 0; i < 3; i++)
                {
                    await Task.Delay(300);
                    AppendResultText(".", Color.DarkCyan);
                }
                AppendResultText(" 완료!\n\n", Color.DarkCyan);

                bool result = await inspectionSystem.InspectPart(part);

                var criteria = inspectionSystem.GetCriteria(part.PartType);
                AppendResultText("검수 항목별 결과:\n", Color.Black, true);

                bool widthOk = part.Width >= criteria.MinWidth && part.Width <= criteria.MaxWidth;
                bool heightOk = part.Height >= criteria.MinHeight && part.Height <= criteria.MaxHeight;
                bool weightOk = part.Weight >= criteria.MinWeight && part.Weight <= criteria.MaxWeight;

                AppendResultText($"  폭: {(widthOk ? "?" : "?")} {part.Width}mm (기준: {criteria.MinWidth}~{criteria.MaxWidth}mm)\n",
                    widthOk ? Color.Green : Color.Red);
                AppendResultText($"  높이: {(heightOk ? "?" : "?")} {part.Height}mm (기준: {criteria.MinHeight}~{criteria.MaxHeight}mm)\n",
                    heightOk ? Color.Green : Color.Red);
                AppendResultText($"  중량: {(weightOk ? "?" : "?")} {part.Weight}g (기준: {criteria.MinWeight}~{criteria.MaxWeight}g)\n",
                    weightOk ? Color.Green : Color.Red);

                AppendResultText("\n최종 결과: ", Color.Black, true);
                if (result)
                {
                    AppendResultText("? 합격\n", Color.Green, true);
                    MessageBox.Show("검수 합격!", "검수 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    AppendResultText("? 불합격\n", Color.Red, true);
                    AppendResultText($"불량 사유: {string.Join(", ", part.FailReasons)}\n", Color.Red);
                    MessageBox.Show($"검수 불합격\n\n불량 사유:\n{string.Join("\n", part.FailReasons)}",
                        "검수 완료", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                UpdateHistoryGrid();
                GenerateAutoPartID();
            }
            catch (FormatException)
            {
                MessageBox.Show("폭, 높이, 중량은 숫자로 입력해주세요.", "입력 오류",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"오류 발생: {ex.Message}", "오류",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnInspect.Enabled = true;
                btnInspect.Text = "검수 시작";
            }
        }

        private async void btnBatchInspect_Click(object sender, EventArgs e)
        {
            using (var dialog = new BatchInspectionDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    int count = dialog.BatchCount;
                    btnBatchInspect.Enabled = false;
                    btnBatchInspect.Text = "배치 검수 중...";

                    AppendResultText($"\n{'=',60}\n", Color.Gray);
                    AppendResultText($"배치 검수 시작: {count}개 부품\n", Color.Blue, true);
                    AppendResultText($"{'=',60}\n\n", Color.Gray);

                    Random rand = new Random();
                    string[] partTypes = { "브레이크패드", "타이어밸브", "오일필터" };

                    for (int i = 0; i < count; i++)
                    {
                        string partType = partTypes[rand.Next(partTypes.Length)];
                        var part = GenerateRandomPart(partType, i + 1);

                        AppendResultText($"[{i + 1}/{count}] {part.PartID} 검수 중... ", Color.DarkCyan);
                        bool result = await inspectionSystem.InspectPart(part);
                        AppendResultText(result ? "합격 ?\n" : "불합격 ?\n",
                            result ? Color.Green : Color.Red);

                        Application.DoEvents();
                    }

                    AppendResultText("\n배치 검수 완료!\n", Color.Blue, true);
                    UpdateHistoryGrid();
                    MessageBox.Show($"{count}개 부품 배치 검수가 완료되었습니다.",
                        "배치 검수 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    btnBatchInspect.Enabled = true;
                    btnBatchInspect.Text = "배치 검수";
                }
            }
        }

        private CarPart GenerateRandomPart(string partType, int index)
        {
            Random rand = new Random(Guid.NewGuid().GetHashCode());
            var baseValues = partType switch
            {
                "브레이크패드" => (width: 100.0, height: 50.0, weight: 200.0),
                "타이어밸브" => (width: 20.0, height: 40.0, weight: 20.0),
                "오일필터" => (width: 70.0, height: 90.0, weight: 300.0),
                _ => (width: 100.0, height: 50.0, weight: 200.0)
            };

            bool makeDefect = rand.NextDouble() < 0.15;
            double variance = makeDefect ? 10.0 : 2.0;

            return new CarPart
            {
                PartID = $"P{DateTime.Now:yyyyMMdd}-{index:D4}",
                PartName = partType,
                PartType = partType,
                Width = baseValues.width + (rand.NextDouble() - 0.5) * variance,
                Height = baseValues.height + (rand.NextDouble() - 0.5) * variance,
                Weight = baseValues.weight + (rand.NextDouble() - 0.5) * variance
            };
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPartName.Clear();
            txtWidth.Clear();
            txtHeight.Clear();
            txtWeight.Clear();
            cmbPartType.SelectedIndex = 0;
            GenerateAutoPartID();
            txtPartName.Focus();
        }

        private void btnRefreshStats_Click(object sender, EventArgs e)
        {
            UpdateStatistics();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (inspectionSystem.InspectedParts.Count == 0)
            {
                MessageBox.Show("내보낼 데이터가 없습니다.", "알림",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV 파일|*.csv|모든 파일|*.*";
                sfd.FileName = $"검수이력_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var csv = new System.Text.StringBuilder();
                        csv.AppendLine("부품ID,부품이름,타입,폭(mm),높이(mm),중량(g),결과,불량사유,검수시간");

                        foreach (var part in inspectionSystem.InspectedParts)
                        {
                            csv.AppendLine($"{part.PartID},{part.PartName},{part.PartType}," +
                                $"{part.Width:F2},{part.Height:F2},{part.Weight:F2}," +
                                $"{(part.IsPass ? "합격" : "불합격")}," +
                                $"\"{string.Join("; ", part.FailReasons)}\"," +
                                $"{part.InspectionTime:yyyy-MM-dd HH:mm:ss}");
                        }

                        File.WriteAllText(sfd.FileName, csv.ToString(),
                            System.Text.Encoding.UTF8);
                        MessageBox.Show("검수 이력을 성공적으로 내보냈습니다.", "완료",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"파일 저장 실패: {ex.Message}", "오류",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void AppendResultText(string text, Color color = default, bool bold = false)
        {
            if (color == default) color = Color.Black;

            txtResult.SelectionStart = txtResult.TextLength;
            txtResult.SelectionLength = 0;
            txtResult.SelectionColor = color;
            txtResult.SelectionFont = new Font("Consolas", 10,
                bold ? FontStyle.Bold : FontStyle.Regular);
            txtResult.AppendText(text);
            txtResult.SelectionColor = txtResult.ForeColor;
            txtResult.ScrollToCaret();
        }

        private void UpdateHistoryGrid()
        {
            dgvHistory.Rows.Clear();

            foreach (var part in inspectionSystem.InspectedParts)
            {
                int rowIndex = dgvHistory.Rows.Add(
                    part.PartID,
                    part.PartName,
                    part.PartType,
                    part.Width.ToString("F2"),
                    part.Height.ToString("F2"),
                    part.Weight.ToString("F2"),
                    part.IsPass ? "합격" : "불합격",
                    string.Join(", ", part.FailReasons),
                    part.InspectionTime.ToString("yyyy-MM-dd HH:mm:ss")
                );

                if (part.IsPass)
                {
                    dgvHistory.Rows[rowIndex].DefaultCellStyle.BackColor =
                        Color.FromArgb(230, 255, 230);
                    dgvHistory.Rows[rowIndex].Cells["colResult"].Style.ForeColor =
                        Color.FromArgb(46, 204, 113);
                }
                else
                {
                    dgvHistory.Rows[rowIndex].DefaultCellStyle.BackColor =
                        Color.FromArgb(255, 230, 230);
                    dgvHistory.Rows[rowIndex].Cells["colResult"].Style.ForeColor =
                        Color.FromArgb(231, 76, 60);
                }
            }

            lblHistoryCount.Text = $"총 검수 이력: {inspectionSystem.InspectedParts.Count}건";
            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            var stats = inspectionSystem.GetStatistics();

            lblTotal.Text = $"총 검수 수량: {stats.total}개";
            lblPassed.Text = $"합격: {stats.passed}개";
            lblFailed.Text = $"불합격: {stats.failed}개";
            lblPassRate.Text = $"합격률: {stats.passRate:F2}%";

            progressPassRate.Value = (int)Math.Min(stats.passRate, 100);

            panelChart.Invalidate();
        }

        private void panelChart_Paint(object sender, PaintEventArgs e)
        {
            if (inspectionSystem.InspectedParts.Count == 0)
                return;

            Graphics g = e.Graphics;
            g.Clear(Color.White);

            var partTypeStats = inspectionSystem.InspectedParts
                .GroupBy(p => p.PartType)
                .Select(group => new
                {
                    PartType = group.Key,
                    Total = group.Count(),
                    Passed = group.Count(p => p.IsPass),
                    PassRate = (double)group.Count(p => p.IsPass) / group.Count() * 100
                })
                .ToList();

            if (partTypeStats.Count == 0) return;

            int barWidth = 80;
            int barSpacing = 120;
            int startX = 50;
            int maxHeight = panelChart.Height - 100;
            int baseY = panelChart.Height - 50;

            Font font = new Font("맑은 고딕", 9);
            Font boldFont = new Font("맑은 고딕", 10, FontStyle.Bold);

            for (int i = 0; i < partTypeStats.Count; i++)
            {
                var stat = partTypeStats[i];
                int x = startX + (i * barSpacing);
                int barHeight = (int)(stat.PassRate / 100.0 * maxHeight);

                Color barColor = stat.PassRate >= 90 ? Color.FromArgb(46, 204, 113) :
                                stat.PassRate >= 70 ? Color.FromArgb(241, 196, 15) :
                                Color.FromArgb(231, 76, 60);

                g.FillRectangle(new SolidBrush(barColor), x, baseY - barHeight, barWidth, barHeight);
                g.DrawRectangle(Pens.DarkGray, x, baseY - barHeight, barWidth, barHeight);

                string percentage = $"{stat.PassRate:F1}%";
                SizeF textSize = g.MeasureString(percentage, boldFont);
                g.DrawString(percentage, boldFont, Brushes.Black,
                    x + (barWidth - textSize.Width) / 2, baseY - barHeight - 25);

                SizeF typeSize = g.MeasureString(stat.PartType, font);
                g.DrawString(stat.PartType, font, Brushes.Black,
                    x + (barWidth - typeSize.Width) / 2, baseY + 10);

                string countText = $"{stat.Passed}/{stat.Total}";
                SizeF countSize = g.MeasureString(countText, font);
                g.DrawString(countText, font, Brushes.DarkGray,
                    x + (barWidth - countSize.Width) / 2, baseY + 30);
            }

            g.DrawLine(Pens.Gray, 20, baseY, panelChart.Width - 20, baseY);
        }
    }

    // 부품 클래스
    public class CarPart
    {
        public string PartID { get; set; }
        public string PartName { get; set; }
        public string PartType { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public double Weight { get; set; }
        public DateTime InspectionTime { get; set; }
        public bool IsPass { get; set; }
        public List<string> FailReasons { get; set; } = new List<string>();
    }

    // 검수 기준 클래스
    public class InspectionCriteria
    {
        public string PartType { get; set; }
        public double MinWidth { get; set; }
        public double MaxWidth { get; set; }
        public double MinHeight { get; set; }
        public double MaxHeight { get; set; }
        public double MinWeight { get; set; }
        public double MaxWeight { get; set; }
    }

    // 검수 시스템 클래스
    public class InspectionSystem
    {
        private Dictionary<string, InspectionCriteria> criteriaDatabase;
        public List<CarPart> InspectedParts { get; private set; } = new List<CarPart>();

        public InspectionSystem()
        {
            InitializeCriteriaDatabase();
        }

        private void InitializeCriteriaDatabase()
        {
            criteriaDatabase = new Dictionary<string, InspectionCriteria>
            {
                ["브레이크패드"] = new InspectionCriteria
                {
                    PartType = "브레이크패드",
                    MinWidth = 95.0,
                    MaxWidth = 105.0,
                    MinHeight = 45.0,
                    MaxHeight = 55.0,
                    MinWeight = 180.0,
                    MaxWeight = 220.0
                },
                ["타이어밸브"] = new InspectionCriteria
                {
                    PartType = "타이어밸브",
                    MinWidth = 18.0,
                    MaxWidth = 22.0,
                    MinHeight = 38.0,
                    MaxHeight = 42.0,
                    MinWeight = 15.0,
                    MaxWeight = 25.0
                },
                ["오일필터"] = new InspectionCriteria
                {
                    PartType = "오일필터",
                    MinWidth = 68.0,
                    MaxWidth = 72.0,
                    MinHeight = 88.0,
                    MaxHeight = 92.0,
                    MinWeight = 290.0,
                    MaxWeight = 310.0
                }
            };
        }

        public InspectionCriteria GetCriteria(string partType)
        {
            return criteriaDatabase.ContainsKey(partType) ? criteriaDatabase[partType] : null;
        }

        public async Task<bool> InspectPart(CarPart part)
        {
            if (!criteriaDatabase.ContainsKey(part.PartType))
                return false;

            var criteria = criteriaDatabase[part.PartType];
            await Task.Delay(500);

            bool widthOk = part.Width >= criteria.MinWidth && part.Width <= criteria.MaxWidth;
            bool heightOk = part.Height >= criteria.MinHeight && part.Height <= criteria.MaxHeight;
            bool weightOk = part.Weight >= criteria.MinWeight && part.Weight <= criteria.MaxWeight;

            if (!widthOk)
                part.FailReasons.Add($"폭 불량 ({part.Width}mm)");
            if (!heightOk)
                part.FailReasons.Add($"높이 불량 ({part.Height}mm)");
            if (!weightOk)
                part.FailReasons.Add($"중량 불량 ({part.Weight}g)");

            part.IsPass = widthOk && heightOk && weightOk;
            part.InspectionTime = DateTime.Now;
            InspectedParts.Add(part);

            return part.IsPass;
        }

        public (int total, int passed, int failed, double passRate) GetStatistics()
        {
            int total = InspectedParts.Count;
            int passed = InspectedParts.Count(p => p.IsPass);
            int failed = total - passed;
            double passRate = total > 0 ? (double)passed / total * 100 : 0;
            return (total, passed, failed, passRate);
        }
    }


    // 배치 검수 다이얼로그

    public class BatchInspectionDialog : Form
    {
        private Label lblCount;
        private NumericUpDown numCount;
        private Button btnOK;
        private Button btnCancel;

        public int BatchCount { get; private set; }

        public BatchInspectionDialog()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "배치 검수";
            this.Size = new Size(350, 180);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            lblCount = new Label
            {
                Text = "검수할 부품 수량:",
                Location = new Point(30, 30),
                Size = new Size(150, 25),
                Font = new Font("맑은 고딕", 10)
            };

            numCount = new NumericUpDown
            {
                Location = new Point(180, 28),
                Size = new Size(120, 25),
                Minimum = 1,
                Maximum = 1000,
                Value = 10,
                Font = new Font("맑은 고딕", 10)
            };

            btnOK = new Button
            {
                Text = "시작",
                Location = new Point(90, 80),
                Size = new Size(100, 35),
                DialogResult = DialogResult.OK,
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("맑은 고딕", 10, FontStyle.Bold)
            };

            btnCancel = new Button
            {
                Text = "취소",
                Location = new Point(200, 80),
                Size = new Size(100, 35),
                DialogResult = DialogResult.Cancel,
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("맑은 고딕", 10, FontStyle.Bold)
            };

            // btnOK.Click += (s, e) => { BatchCount = (int)numCount.Value; };

            this.Controls.AddRange(new Control[] { lblCount, numCount, btnOK, btnCancel });
            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }
    }
}
