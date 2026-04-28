using System;
using System.Drawing;
using System.Windows.Forms;

public class Form1 : Form
{
    private TextBox txtInput;
    private DataGridView dgvResults;
    private Button btnScan;
    private Button btnClear;
    private Label lblTitle;

    public Form1()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        // Form settings
        this.Text = "Syntax Parser";
        this.Size = new Size(600, 450);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.WhiteSmoke;

        // Title Label
        lblTitle = new Label();
        lblTitle.Text = "Recursive Descent Parser";
        lblTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        lblTitle.Location = new Point(20, 15);
        lblTitle.AutoSize = true;
        this.Controls.Add(lblTitle);

        // Input TextBox
        txtInput = new TextBox();
        txtInput.Location = new Point(20, 50);
        txtInput.Size = new Size(540, 100);
        txtInput.Multiline = true;
        txtInput.ScrollBars = ScrollBars.Vertical;
        txtInput.Font = new Font("Consolas", 10);
        try
        {
            // PlaceholderText exists in newer WinForms; wrap in try in case target framework doesn't support it
            txtInput.PlaceholderText = "اكتب التعبير هنا... مثال: id + id * id";
        }
        catch { }
        this.Controls.Add(txtInput);

        // DataGridView
        dgvResults = new DataGridView();
        dgvResults.Location = new Point(20, 165);
        dgvResults.Size = new Size(540, 200);
        dgvResults.AllowUserToAddRows = false;
        dgvResults.ReadOnly = true;
        dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvResults.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        dgvResults.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
        dgvResults.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvResults.EnableHeadersVisualStyles = false;
        dgvResults.BackgroundColor = Color.White;
        dgvResults.BorderStyle = BorderStyle.Fixed3D;

        // Columns
        dgvResults.Columns.Add("Expression", "Expression");
        dgvResults.Columns.Add("Result", "Result");

        this.Controls.Add(dgvResults);

        // Scan Button
        btnScan = new Button();
        btnScan.Text = "Scan";
        btnScan.Location = new Point(20, 380);
        btnScan.Size = new Size(100, 35);
        btnScan.BackColor = Color.SteelBlue;
        btnScan.ForeColor = Color.White;
        btnScan.FlatStyle = FlatStyle.Flat;
        btnScan.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        btnScan.Click += new EventHandler(btnScan_Click);
        this.Controls.Add(btnScan);

        // Clear Button
        btnClear = new Button();
        btnClear.Text = "Clear";
        btnClear.Location = new Point(140, 380);
        btnClear.Size = new Size(100, 35);
        btnClear.BackColor = Color.IndianRed;
        btnClear.ForeColor = Color.White;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        btnClear.Click += new EventHandler(btnClear_Click);
        this.Controls.Add(btnClear);
    }

    private void btnScan_Click(object sender, EventArgs e)
    {
        dgvResults.Rows.Clear();

        string[] lines = txtInput.Text.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (string line in lines)
        {
            string expr = line.Trim();
            if (string.IsNullOrEmpty(expr)) continue;

            string result = Parser.Parse(expr);

            int rowIndex = dgvResults.Rows.Add(expr, result);

            // لون السطر حسب النتيجة
            if (result == "Valid Expression")
                dgvResults.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
            else
                dgvResults.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightCoral;
        }
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        txtInput.Clear();
        dgvResults.Rows.Clear();
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Form1());
    }
}
