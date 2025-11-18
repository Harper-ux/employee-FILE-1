using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace employee_FILE_
{
    internal partial class Form1 : Form
    {
        private const string DELIM = "|";
        private string activeFilePath = "";

        // Controls (declared here so InitializeComponent can reference them)
        private Label lblActiveFile;
        private Button btnSelectFile;
        private Button btnExit;
        private GroupBox grpAddEmployee;
        private TextBox txtName;
        private RadioButton rbSalary;
        private RadioButton rbHourly;
        private RadioButton rbCommission;
        private TextBox txtWeeklySalary;
        private TextBox txtRate;
        private TextBox txtHours;
        private TextBox txtBaseSales;
        private TextBox txtCommPct;
        private Button btnAddEmployee;
        private Button btnClearForm;
        private ListBox lstPayroll;
        private Button btnReadPayroll;
        private Label lblTotalPay;
        private Label lblStatus;

        private void InitializeCustomComponent()
        {
            this.Text = "PayrollManager - Weekly Payroll";
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblActiveFile = new Label() { Left = 12, Top = 10, Width = 720, Text = "Active File: (none)" };

            btnSelectFile = new Button() { Left = 740, Top = 6, Width = 110, Text = "Select/Create File" };
            btnSelectFile.Click += BtnSelectFile_Click;

            btnExit = new Button() { Left = 860, Top = 6, Width = 110, Text = "Exit" };
            btnExit.Click += (s, e) => Application.Exit();

            // Left panel - Add Employee
            grpAddEmployee = new GroupBox() { Left = 12, Top = 40, Width = 420, Height = 460, Text = "Add Employee" };

            var lblName = new Label() { Left = 12, Top = 28, Text = "Name:", AutoSize = true };
            txtName = new TextBox() { Left = 90, Top = 24, Width = 300 };

            var lblPayType = new Label() { Left = 12, Top = 60, Text = "Pay Type:", AutoSize = true };
            // create radios and subscribe
            rbSalary = new RadioButton() { Left = 90, Top = 58, Text = "Salary", AutoSize = true };
            rbHourly = new RadioButton() { Left = 170, Top = 58, Text = "Hourly", AutoSize = true };
            rbCommission = new RadioButton() { Left = 250, Top = 58, Text = "Commission", AutoSize = true };

            rbSalary.CheckedChanged += (s, e) => UpdateControlsForPayType();
            rbHourly.CheckedChanged += (s, e) => UpdateControlsForPayType();
            rbCommission.CheckedChanged += (s, e) => UpdateControlsForPayType();

            // Inputs
            var lblWeeklySalary = new Label() { Left = 12, Top = 100, Text = "Weekly Salary:", AutoSize = true };
            txtWeeklySalary = new TextBox() { Left = 120, Top = 96, Width = 150 };

            var lblRate = new Label() { Left = 12, Top = 140, Text = "Rate:", AutoSize = true };
            txtRate = new TextBox() { Left = 120, Top = 136, Width = 150 };

            var lblHours = new Label() { Left = 12, Top = 180, Text = "Hours:", AutoSize = true };
            txtHours = new TextBox() { Left = 120, Top = 176, Width = 150 };

            var lblBaseSales = new Label() { Left = 12, Top = 220, Text = "Base Sales:", AutoSize = true };
            txtBaseSales = new TextBox() { Left = 120, Top = 216, Width = 150 };

            var lblCommPct = new Label() { Left = 12, Top = 260, Text = "Comm % (0.12):", AutoSize = true };
            txtCommPct = new TextBox() { Left = 120, Top = 256, Width = 150 };

            btnAddEmployee = new Button() { Left = 18, Top = 310, Width = 140, Text = "Add Employee" };
            btnAddEmployee.Click += BtnAddEmployee_Click;

            btnClearForm = new Button() { Left = 170, Top = 310, Width = 140, Text = "Clear" };
            btnClearForm.Click += (s, e) => ClearForm();

            // Add controls to group
            grpAddEmployee.Controls.Add(lblName);
            grpAddEmployee.Controls.Add(txtName);
            grpAddEmployee.Controls.Add(lblPayType);
            grpAddEmployee.Controls.Add(rbSalary);
            grpAddEmployee.Controls.Add(rbHourly);
            grpAddEmployee.Controls.Add(rbCommission);
            grpAddEmployee.Controls.Add(lblWeeklySalary);
            grpAddEmployee.Controls.Add(txtWeeklySalary);
            grpAddEmployee.Controls.Add(lblRate);
            grpAddEmployee.Controls.Add(txtRate);
            grpAddEmployee.Controls.Add(lblHours);
            grpAddEmployee.Controls.Add(txtHours);
            grpAddEmployee.Controls.Add(lblBaseSales);
            grpAddEmployee.Controls.Add(txtBaseSales);
            grpAddEmployee.Controls.Add(lblCommPct);
            grpAddEmployee.Controls.Add(txtCommPct);
            grpAddEmployee.Controls.Add(btnAddEmployee);
            grpAddEmployee.Controls.Add(btnClearForm);

            // Right panel - Payroll viewer
            lstPayroll = new ListBox() { Left = 450, Top = 40, Width = 520, Height = 440 };
            btnReadPayroll = new Button() { Left = 450, Top = 496, Width = 140, Text = "Open Payroll File" };
            btnReadPayroll.Click += BtnReadPayroll_Click;
            lblTotalPay = new Label() { Left = 600, Top = 500, Width = 370, Text = "Total Outgoing Pay: $0.00", AutoSize = false };

            lblStatus = new Label() { Left = 12, Top = 540, Width = 960, Height = 40, Text = "Status: Ready.", BorderStyle = BorderStyle.FixedSingle, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };

            this.Controls.Add(lblActiveFile);
            this.Controls.Add(btnSelectFile);
            this.Controls.Add(btnExit);
            this.Controls.Add(grpAddEmployee);
            this.Controls.Add(lstPayroll);
            this.Controls.Add(btnReadPayroll);
            this.Controls.Add(lblTotalPay);
            this.Controls.Add(lblStatus);
        }

        public Form1()
        {
            InitializeCustomComponent();
            UpdateControlsForPayType();
            btnAddEmployee.Enabled = false; // require selecting active file first
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }

        private void BtnSelectFile_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "Payroll Files (*.txt)|*.txt|All Files (*.*)|*.*";
                dlg.Title = "Select or create weekly payroll file";
                dlg.FileName = $"weekly_payroll_{DateTime.Now:yyyy-MM-dd}.txt";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        activeFilePath = dlg.FileName;
                        if (!File.Exists(activeFilePath))
                        {
                            // create empty file safely
                            using (var fs = File.Create(activeFilePath)) { }
                        }

                        lblActiveFile.Text = "Active File: " + activeFilePath;
                        lblStatus.Text = $"Status: Active file set to {activeFilePath}";
                        btnAddEmployee.Enabled = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to select/create file: " + ex.Message, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        lblStatus.Text = "Status: Failed to set active file.";
                    }
                }
            }
        }

        private void UpdateControlsForPayType()
        {
            txtWeeklySalary.Enabled = rbSalary.Checked;
            txtRate.Enabled = rbHourly.Checked;
            txtHours.Enabled = rbHourly.Checked;
            txtBaseSales.Enabled = rbCommission.Checked;
            txtCommPct.Enabled = rbCommission.Checked;
        }

        private void BtnAddEmployee_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(activeFilePath))
            {
                MessageBox.Show("Please select or create an active payroll file first.", "No Active File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Validate and construct employee
                var emp = ValidateAndCreateEmployee();
                if (emp == null) return; // validation already reported

                // Append to file safely
                string line = emp.ToFileString(DELIM);
                File.AppendAllText(activeFilePath, line + Environment.NewLine, Encoding.UTF8);

                lblStatus.Text = $"Status: Employee '{emp.Name}' written to file.";
                MessageBox.Show("Employee record saved successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving employee:\n" + ex.Message, "Write Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Status: Write error - " + ex.Message;
            }
        }

        private Employee ValidateAndCreateEmployee()
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            if (name.Length > 100)
            {
                MessageBox.Show("Name too long (max 100 chars).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            if (rbSalary.Checked)
            {
                if (!double.TryParse(txtWeeklySalary.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double sal))
                {
                    MessageBox.Show("Weekly salary must be a number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
                if (sal <= 0 || sal > 1000000)
                {
                    MessageBox.Show("Weekly salary must be > 0 and reasonable.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
                return new SalaryEmployee() { Name = name, WeeklySalary = sal };
            }

            if (rbHourly.Checked)
            {
                if (!double.TryParse(txtRate.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double rate))
                {
                    MessageBox.Show("Hourly rate must be a number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
                if (!double.TryParse(txtHours.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double hours))
                {
                    MessageBox.Show("Hours must be a number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
                if (rate <= 0 || rate > 1000)
                {
                    MessageBox.Show("Hourly rate out of range.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
                if (hours < 0 || hours > 168)
                {
                    MessageBox.Show("Hours must be between 0 and 168.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
                return new HourlyEmployee() { Name = name, Rate = rate, Hours = hours };
            }

            if (rbCommission.Checked)
            {
                if (!double.TryParse(txtBaseSales.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double baseSales))
                {
                    MessageBox.Show("Base sales must be a number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
                if (!double.TryParse(txtCommPct.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double pct))
                {
                    MessageBox.Show("Commission percent must be a number (e.g. 0.12 for 12%).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
                if (baseSales < 0 || baseSales > 10_000_000)
                {
                    MessageBox.Show("Base sales out of range.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
                if (pct < 0 || pct > 1)
                {
                    MessageBox.Show("Commission percent must be between 0 and 1.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
                return new CommissionEmployee() { Name = name, BaseSales = baseSales, CommissionPct = pct };
            }

            MessageBox.Show("Unknown pay type selected.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }

        private void ClearForm()
        {
            txtName.Text = "";
            txtWeeklySalary.Text = "";
            txtRate.Text = "";
            txtHours.Text = "";
            txtBaseSales.Text = "";
            txtCommPct.Text = "";
            rbSalary.Checked = true;
            txtName.Focus();
        }

        private void BtnReadPayroll_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Payroll Files (*.txt)|*.txt|All Files (*.*)|*.*";
                dlg.Title = "Open weekly payroll file";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    ReadPayrollFile(dlg.FileName);
                }
            }
        }

        private void ReadPayrollFile(string filePath)
        {
            lstPayroll.Items.Clear();
            double totalPay = 0;
            int lineNo = 0;
            var skippedLines = new StringBuilder();

            try
            {
                foreach (var raw in File.ReadLines(filePath))
                {
                    lineNo++;
                    string line = raw?.Trim();
                    if (string.IsNullOrEmpty(line)) continue;

                    string[] parts = line.Split(new[] { DELIM }, StringSplitOptions.None).Select(t => t.Trim()).ToArray();

                    try
                    {
                        if (parts.Length < 3)
                            throw new Exception("Not enough fields.");

                        string name = parts[0];
                        string type = parts[1];

                        double pay = 0;

                        if (type.Equals("Salary", StringComparison.OrdinalIgnoreCase))
                        {
                            if (parts.Length < 3) throw new Exception("Salary entry missing salary.");
                            if (!double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double s)) throw new Exception("Invalid salary value.");
                            pay = s;
                        }
                        else if (type.Equals("Hourly", StringComparison.OrdinalIgnoreCase))
                        {
                            if (parts.Length < 4) throw new Exception("Hourly entry missing rate/hours.");
                            if (!double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double rate)) throw new Exception("Invalid rate.");
                            if (!double.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double hours)) throw new Exception("Invalid hours.");
                            pay = rate * hours;
                        }
                        else if (type.Equals("Commission", StringComparison.OrdinalIgnoreCase))
                        {
                            if (parts.Length < 4) throw new Exception("Commission entry missing base/percent.");
                            if (!double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double baseSales)) throw new Exception("Invalid base sales.");
                            if (!double.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double pct)) throw new Exception("Invalid commission percent.");
                            pay = baseSales * pct;
                        }
                        else
                        {
                            throw new Exception($"Unknown pay type '{type}'.");
                        }

                        totalPay += pay;
                        lstPayroll.Items.Add($"{name} - {type} - ${pay:F2}");
                    }
                    catch (Exception inner)
                    {
                        skippedLines.AppendLine($"Line {lineNo} skipped: {inner.Message}");
                    }
                }

                lblTotalPay.Text = $"Total Outgoing Pay: ${totalPay:F2}";
                lblStatus.Text = $"Status: Loaded {filePath}. {lstPayroll.Items.Count} records. {(skippedLines.Length > 0 ? "Some lines skipped." : "")}";
                if (skippedLines.Length > 0)
                {
                    // Show details but keep the UI responsive
                    MessageBox.Show(skippedLines.ToString(), "Some lines were skipped during parsing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error reading payroll file:\n" + ex.Message, "Read Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Status: Read error - " + ex.Message;
            }
        }
    }
}

