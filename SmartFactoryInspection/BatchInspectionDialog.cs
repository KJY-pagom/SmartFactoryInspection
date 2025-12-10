/*using System;
using System.Drawing;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace SmartFactoryInspection
{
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

            btnOK.Click += (s, e) => { BatchCount = (int)numCount.Value; };

            this.Controls.AddRange(new Control[] { lblCount, numCount, btnOK, btnCancel });
            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }
    }
}
*/