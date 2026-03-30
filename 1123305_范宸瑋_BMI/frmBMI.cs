using System;
using System.Drawing;
using System.Windows.Forms;

namespace BMI計算機
{
    public class frmBMI : Form
    {
        private Panel pnlTitle;
        private Label lblTitle;
        private Label lblSubtitle;

        private GroupBox grpInput;
        private GroupBox grpOutput;

        private Label lblHeight;
        private Label lblWeight;
        private Label lblBMI;
        private Label lblAdvice;
        private Label lblResult;

        private TextBox txtHeight;
        private TextBox txtWeight;

        private Button btnRun;
        private Button btnClear;

        public frmBMI()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Form
            this.Name = "frmBMI";
            this.Text = "BMI計算機";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(520, 420);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 248, 252);
            this.Font = new Font("微軟正黑體", 10F, FontStyle.Regular, GraphicsUnit.Point, 136);

            // ===== Title Panel =====
            pnlTitle = new Panel();
            pnlTitle.Location = new Point(0, 0);
            pnlTitle.Size = new Size(520, 80);
            pnlTitle.BackColor = Color.FromArgb(52, 120, 246);

            lblTitle = new Label();
            lblTitle.Text = "BMI 計算機";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("微軟正黑體", 20F, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 12);

            lblSubtitle = new Label();
            lblSubtitle.Text = "輸入身高與體重，快速查看 BMI 與健康建議";
            lblSubtitle.ForeColor = Color.WhiteSmoke;
            lblSubtitle.Font = new Font("微軟正黑體", 9F);
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(22, 50);

            pnlTitle.Controls.Add(lblTitle);
            pnlTitle.Controls.Add(lblSubtitle);

            // ===== Input Group =====
            grpInput = new GroupBox();
            grpInput.Name = "grpInput";
            grpInput.Text = "輸入資料";
            grpInput.Location = new Point(20, 95);
            grpInput.Size = new Size(480, 140);
            grpInput.ForeColor = Color.FromArgb(40, 40, 40);

            lblHeight = new Label();
            lblHeight.Name = "lblHeight";
            lblHeight.Text = "身高 (cm)";
            lblHeight.AutoSize = true;
            lblHeight.Location = new Point(30, 38);

            txtHeight = new TextBox();
            txtHeight.Name = "txtHeight";
            txtHeight.Location = new Point(120, 34);
            txtHeight.Size = new Size(130, 25);
            txtHeight.BorderStyle = BorderStyle.FixedSingle;
            txtHeight.TextChanged += Input_TextChanged;
            txtHeight.KeyPress += NumericTextBox_KeyPress;

            lblWeight = new Label();
            lblWeight.Name = "lblWeight";
            lblWeight.Text = "體重 (kg)";
            lblWeight.AutoSize = true;
            lblWeight.Location = new Point(30, 82);

            txtWeight = new TextBox();
            txtWeight.Name = "txtWeight";
            txtWeight.Location = new Point(120, 78);
            txtWeight.Size = new Size(130, 25);
            txtWeight.BorderStyle = BorderStyle.FixedSingle;
            txtWeight.TextChanged += Input_TextChanged;
            txtWeight.KeyPress += NumericTextBox_KeyPress;

            btnRun = new Button();
            btnRun.Name = "btnRun";
            btnRun.Text = "計算 BMI";
            btnRun.Location = new Point(310, 30);
            btnRun.Size = new Size(120, 32);
            btnRun.FlatStyle = FlatStyle.Flat;
            btnRun.FlatAppearance.BorderSize = 0;
            btnRun.BackColor = Color.FromArgb(52, 120, 246);
            btnRun.ForeColor = Color.White;
            btnRun.Font = new Font("微軟正黑體", 10F, FontStyle.Bold);
            btnRun.Click += btnRun_Click;

            btnClear = new Button();
            btnClear.Name = "btnClear";
            btnClear.Text = "清除";
            btnClear.Location = new Point(310, 74);
            btnClear.Size = new Size(120, 32);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.BackColor = Color.FromArgb(220, 220, 220);
            btnClear.ForeColor = Color.Black;
            btnClear.Font = new Font("微軟正黑體", 10F, FontStyle.Bold);
            btnClear.Click += btnClear_Click;

            grpInput.Controls.Add(lblHeight);
            grpInput.Controls.Add(txtHeight);
            grpInput.Controls.Add(lblWeight);
            grpInput.Controls.Add(txtWeight);
            grpInput.Controls.Add(btnRun);
            grpInput.Controls.Add(btnClear);

            // ===== Output Group =====
            grpOutput = new GroupBox();
            grpOutput.Name = "grpOutput";
            grpOutput.Text = "計算結果";
            grpOutput.Location = new Point(20, 250);
            grpOutput.Size = new Size(480, 145);

            lblBMI = new Label();
            lblBMI.Name = "lblBMI";
            lblBMI.Text = "BMI 結果";
            lblBMI.AutoSize = true;
            lblBMI.Location = new Point(30, 35);

            lblResult = new Label();
            lblResult.Name = "lblResult";
            lblResult.Text = "---";
            lblResult.Location = new Point(120, 28);
            lblResult.Size = new Size(310, 35);
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            lblResult.BackColor = Color.White;
            lblResult.Font = new Font("微軟正黑體", 11F, FontStyle.Bold);

            lblAdvice = new Label();
            lblAdvice.Name = "lblAdvice";
            lblAdvice.Text = "請輸入身高與體重";
            lblAdvice.Location = new Point(30, 80);
            lblAdvice.Size = new Size(400, 40);
            lblAdvice.ForeColor = Color.FromArgb(80, 80, 80);
            lblAdvice.Font = new Font("微軟正黑體", 10F);

            grpOutput.Controls.Add(lblBMI);
            grpOutput.Controls.Add(lblResult);
            grpOutput.Controls.Add(lblAdvice);

            // Add Controls
            this.Controls.Add(pnlTitle);
            this.Controls.Add(grpInput);
            this.Controls.Add(grpOutput);

            // Enter 直接計算
            this.AcceptButton = btnRun;
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            CalculateBMI(true);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtHeight.Text = "";
            txtWeight.Text = "";
            lblResult.Text = "---";
            lblResult.BackColor = Color.White;
            lblResult.ForeColor = Color.Black;
            lblAdvice.Text = "請輸入身高與體重";
            txtHeight.Focus();
        }

        private void Input_TextChanged(object sender, EventArgs e)
        {
            // 即時計算：只有兩欄都有值才算
            if (!string.IsNullOrWhiteSpace(txtHeight.Text) &&
                !string.IsNullOrWhiteSpace(txtWeight.Text))
            {
                CalculateBMI(false);
            }
            else
            {
                lblResult.Text = "---";
                lblResult.BackColor = Color.White;
                lblResult.ForeColor = Color.Black;
                lblAdvice.Text = "請輸入身高與體重";
            }
        }

        private void NumericTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            // 只允許數字、控制鍵、以及一個小數點
            TextBox txt = sender as TextBox;

            if (char.IsControl(e.KeyChar))
                return;

            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '.' && !txt.Text.Contains("."))
                return;

            e.Handled = true;
        }

        private void CalculateBMI(bool showMessage)
        {
            bool isHeightValid = double.TryParse(txtHeight.Text, out double height);
            bool isWeightValid = double.TryParse(txtWeight.Text, out double weight);

            if (!isHeightValid)
            {
                if (showMessage)
                {
                    MessageBox.Show("請輸入有效的身高數值。", "身高值錯誤",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtHeight.Focus();
                    txtHeight.SelectAll();
                }
                return;
            }

            if (height <= 0)
            {
                if (showMessage)
                {
                    MessageBox.Show("身高必須大於零。", "身高值錯誤",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtHeight.Focus();
                    txtHeight.SelectAll();
                }
                return;
            }

            if (!isWeightValid)
            {
                if (showMessage)
                {
                    MessageBox.Show("請輸入有效的體重數值。", "體重值錯誤",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtWeight.Focus();
                    txtWeight.SelectAll();
                }
                return;
            }

            if (weight <= 0)
            {
                if (showMessage)
                {
                    MessageBox.Show("體重必須大於零。", "體重值錯誤",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtWeight.Focus();
                    txtWeight.SelectAll();
                }
                return;
            }

            // cm -> m
            height /= 100.0;

            // BMI 公式
            double bmi = weight / (height * height);

            string category;
            string advice;
            Color backColor;
            Color foreColor = Color.Black;

            if (bmi < 18.5)
            {
                category = "體重過輕";
                advice = "建議均衡飲食，適度增加營養攝取。";
                backColor = Color.FromArgb(209, 235, 255);
            }
            else if (bmi < 24)
            {
                category = "健康體位";
                advice = "目前體位正常，請繼續保持良好生活習慣。";
                backColor = Color.FromArgb(214, 245, 220);
            }
            else if (bmi < 27)
            {
                category = "體位過重";
                advice = "建議增加運動，並注意飲食控制。";
                backColor = Color.FromArgb(255, 243, 205);
            }
            else if (bmi < 30)
            {
                category = "輕度肥胖";
                advice = "建議規律運動與調整熱量攝取。";
                backColor = Color.FromArgb(255, 224, 178);
            }
            else if (bmi < 35)
            {
                category = "中度肥胖";
                advice = "建議盡快進行體重管理，必要時尋求專業協助。";
                backColor = Color.FromArgb(255, 183, 77);
            }
            else
            {
                category = "重度肥胖";
                advice = "建議儘速與醫療或營養專業人員討論健康管理。";
                backColor = Color.FromArgb(239, 154, 154);
            }

            lblResult.Text = $"{bmi:F2}  /  {category}";
            lblResult.BackColor = backColor;
            lblResult.ForeColor = foreColor;
            lblAdvice.Text = advice;
        }
    }
}