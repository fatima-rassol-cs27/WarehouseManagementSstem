using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WarehouseManagementSystem
{
    public class ResourcesForm : Form
    {
        private TextBox txtName, txtUnit, txtPrice, txtMinQty, txtStock;
        private Button btnClear, btnSave, btnUpdate, btnDelete, btnPrint;
        private Panel topBar, bottomBar;
        private DataGridView dgvResources;
        private int? selectedResourceId = null;

        public ResourcesForm()
        {
            Text = "إدارة الموارد والمنتجات - نظام إدارة المخازن";
            Size = new Size(980, 540);
            MinimumSize = new Size(860, 460);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(248, 246, 242);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Arial", 10);

            BuildUI();
            LoadResources();
        }

        private void BuildUI()
        {
            Color titleColor = Color.FromArgb(30, 41, 59);
            Color softGrayHeader = Color.FromArgb(230, 232, 236);
            Color blueSelection = Color.FromArgb(0, 120, 215);

            Color clearSkyBlue = Color.FromArgb(59, 130, 246);
            Color saveGreen = Color.FromArgb(34, 139, 87);
            Color updateBlue = Color.FromArgb(37, 99, 235);
            Color deleteRed = Color.FromArgb(185, 45, 55);
            Color printSlate = Color.FromArgb(71, 85, 105);

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25, 15, 25, 20),
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Color.FromArgb(248, 246, 242)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));

            Label lblTitle = new Label
            {
                Text = "إدارة الموارد والمنتجات",
                Font = new Font("Arial", 15, FontStyle.Bold),
                ForeColor = titleColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                RightToLeft = RightToLeft.Yes
            };
            root.Controls.Add(lblTitle, 0, 0);

            topBar = new Panel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes };
            txtName = CreateRightTextBox("اسم المادة", new Size(205, 28), titleColor);
            txtUnit = CreateRightTextBox("الوحدة", new Size(115, 28), titleColor);
            txtPrice = CreateRightTextBox("السعر", new Size(125, 28), titleColor);
            txtMinQty = CreateRightTextBox("الحد الأدنى", new Size(125, 28), titleColor);
            txtStock = CreateRightTextBox("الرصيد", new Size(125, 28), titleColor);
            btnClear = CreateActionButton("تفريغ الحقول", new Size(150, 30), clearSkyBlue, Color.White, 10f);

            topBar.Controls.AddRange(new Control[] { txtName, txtUnit, txtPrice, txtMinQty, txtStock, btnClear });
            root.Controls.Add(topBar, 0, 1);

            dgvResources = CreateRightAlignedGrid(titleColor, softGrayHeader, blueSelection);
            root.Controls.Add(dgvResources, 0, 2);

            bottomBar = new Panel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes };
            btnSave = CreateActionButton("حفظ", new Size(115, 34), saveGreen, Color.White, 10.5f);
            btnUpdate = CreateActionButton("تعديل", new Size(115, 34), updateBlue, Color.White, 10.5f);
            btnDelete = CreateActionButton("حذف", new Size(115, 34), deleteRed, Color.White, 10.5f);
            btnPrint = CreateActionButton("طباعة", new Size(115, 34), printSlate, Color.White, 10.5f);

            btnClear.Click += (s, e) => ClearFields();
            dgvResources.SelectionChanged += (s, e) => PopulateFromSelectedRow();
            dgvResources.DataBindingComplete += (s, e) => FormatGridColumns();
            btnSave.Click += (s, e) => AddResource();
            btnUpdate.Click += (s, e) => UpdateSelectedResource();
            btnDelete.Click += (s, e) => DeleteSelectedResource();
            btnPrint.Click += (s, e) => PrintHelper.PrintGrid(dgvResources, "تقرير الموارد والمنتجات");

            bottomBar.Controls.AddRange(new Control[] { btnSave, btnUpdate, btnDelete, btnPrint });
            root.Controls.Add(bottomBar, 0, 3);

            Controls.Add(root);

            topBar.Resize += (s, e) => LayoutTopBarFromRight();
            bottomBar.Resize += (s, e) => LayoutBottomBarFromRight();
            LayoutTopBarFromRight();
            LayoutBottomBarFromRight();
        }

        private TextBox CreateRightTextBox(string placeholder, Size size, Color foreColor)
        {
            return new TextBox
            {
                Size = size,
                PlaceholderText = placeholder,
                BackColor = Color.White,
                ForeColor = foreColor,
                RightToLeft = RightToLeft.Yes,
                TextAlign = HorizontalAlignment.Left
            };
        }

        private DataGridView CreateRightAlignedGrid(Color titleColor, Color softGrayHeader, Color blueSelection)
        {
            DataGridView grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false,
                RightToLeft = RightToLeft.Yes,
                RowHeadersVisible = false
            };
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = softGrayHeader,
                ForeColor = titleColor,
                Font = new Font("Arial", 10.5f, FontStyle.Bold),
                SelectionBackColor = softGrayHeader,
                SelectionForeColor = titleColor,
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };
            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = titleColor,
                Font = new Font("Arial", 10.5f),
                SelectionBackColor = blueSelection,
                SelectionForeColor = Color.White,
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };
            grid.RowTemplate.Height = 28;
            grid.ColumnHeadersHeight = 34;
            return grid;
        }

        private void LayoutTopBarFromRight()
        {
            if (topBar == null) return;
            int rightEdge = topBar.ClientSize.Width;
            int gap = 8;
            int y = 6;

            foreach (Control c in new Control[] { txtName, txtUnit, txtPrice, txtMinQty, txtStock, btnClear })
            {
                if (c == null) continue;
                rightEdge -= c.Width;
                c.Location = new Point(Math.Max(0, rightEdge), y);
                rightEdge -= gap;
            }
        }

        private void LayoutBottomBarFromRight()
        {
            if (bottomBar == null) return;
            int rightEdge = bottomBar.ClientSize.Width;
            int gap = 10;
            int y = 8;

            foreach (Button btn in new[] { btnSave, btnUpdate, btnDelete, btnPrint })
            {
                if (btn == null) continue;
                rightEdge -= btn.Width;
                btn.Location = new Point(Math.Max(0, rightEdge), y);
                rightEdge -= gap;
            }
        }

        private void FormatGridColumns()
        {
            if (dgvResources.Columns["الرمز"] != null)
                dgvResources.Columns["الرمز"].Visible = false;

            if (dgvResources.Columns["التسلسل"] != null)
            {
                dgvResources.Columns["التسلسل"].DisplayIndex = 0;
                dgvResources.Columns["التسلسل"].FillWeight = 45;
            }

            foreach (DataGridViewColumn col in dgvResources.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }
        }

        private Button CreateActionButton(string text, Size size, Color backColor, Color foreColor, float fontSize)
        {
            Button btn = new Button
            {
                Text = text,
                Size = size,
                BackColor = backColor,
                ForeColor = foreColor,
                Font = new Font("Arial", fontSize, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                RightToLeft = RightToLeft.Yes
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void PopulateFromSelectedRow()
        {
            if (dgvResources.CurrentRow == null || dgvResources.CurrentRow.Cells["الرمز"].Value == null)
                return;

            selectedResourceId = Convert.ToInt32(dgvResources.CurrentRow.Cells["الرمز"].Value);
            txtName.Text = dgvResources.CurrentRow.Cells["اسم المادة"].Value?.ToString() ?? "";
            txtUnit.Text = dgvResources.CurrentRow.Cells["الوحدة"].Value?.ToString() ?? "";
            txtPrice.Text = dgvResources.CurrentRow.Cells["السعر"].Value?.ToString() ?? "";
            txtMinQty.Text = dgvResources.CurrentRow.Cells["الحد الأدنى"].Value?.ToString() ?? "";
            txtStock.Text = dgvResources.CurrentRow.Cells["الرصيد"].Value?.ToString() ?? "";
        }

        private void ClearFields()
        {
            selectedResourceId = null;
            txtName.Clear();
            txtUnit.Clear();
            txtPrice.Clear();
            txtMinQty.Clear();
            txtStock.Clear();
            txtName.Focus();
        }

        private static string GetStockStatus(decimal stock, decimal minQty)
        {
            if (stock <= 0) return "منتهي";
            if (stock <= minQty) return "قليل";
            return "جيد";
        }

        private void LoadResources()
        {
            try
            {
                DataTable rawDt = DatabaseHelper.GetDataTable("SELECT Id, Name, Unit, Price, MinQty, Stock FROM Resources ORDER BY Id");

                DataTable displayDt = new DataTable();
                displayDt.Columns.Add("الرمز", typeof(int));
                displayDt.Columns.Add("التسلسل", typeof(int));
                displayDt.Columns.Add("اسم المادة", typeof(string));
                displayDt.Columns.Add("الوحدة", typeof(string));
                displayDt.Columns.Add("السعر", typeof(decimal));
                displayDt.Columns.Add("الحد الأدنى", typeof(decimal));
                displayDt.Columns.Add("الرصيد", typeof(decimal));
                displayDt.Columns.Add("الحالة", typeof(string));

                int seq = 1;
                foreach (DataRow row in rawDt.Rows)
                {
                    int id = Convert.ToInt32(row["Id"]);
                    string name = row["Name"].ToString() ?? "";
                    string unit = row["Unit"].ToString() ?? "قطعة";
                    decimal price = Convert.ToDecimal(row["Price"]);
                    decimal minQty = Convert.ToDecimal(row["MinQty"]);
                    decimal stock = Convert.ToDecimal(row["Stock"]);
                    displayDt.Rows.Add(id, seq++, name, unit, price, minQty, stock, GetStockStatus(stock, minQty));
                }

                dgvResources.DataSource = displayDt;
                FormatGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء جلب المواد:\n" + ex.Message);
            }
        }

        private static bool TryParseDecimal(string text, out decimal value)
        {
            string trimmed = text.Trim();
            return decimal.TryParse(trimmed, NumberStyles.Any, CultureInfo.CurrentCulture, out value) ||
                   decimal.TryParse(trimmed, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }

        private bool TryReadResourceInputs(out string name, out string unit, out decimal price, out decimal minQty, out decimal stock)
        {
            name = txtName.Text.Trim();
            unit = string.IsNullOrWhiteSpace(txtUnit.Text) ? "قطعة" : txtUnit.Text.Trim();
            price = 0; minQty = 0; stock = 0;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("يرجى إدخال اسم المادة.");
                return false;
            }

            if (!TryParseDecimal(txtPrice.Text, out price) || price < 0 ||
                !TryParseDecimal(txtMinQty.Text, out minQty) || minQty < 0 ||
                !TryParseDecimal(txtStock.Text, out stock) || stock < 0)
            {
                MessageBox.Show("يرجى إدخال أرقام صحيحة (0 أو أكثر) للسعر والحد الأدنى والرصيد.");
                return false;
            }

            return true;
        }

        private void AddResource()
        {
            if (!TryReadResourceInputs(out string name, out string unit, out decimal price, out decimal minQty, out decimal stock))
                return;

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO Resources (Name, Unit, Price, MinQty, Stock) VALUES (@Name, @Unit, @Price, @MinQty, @Stock)",
                    new SqlParameter("@Name", name), new SqlParameter("@Unit", unit),
                    new SqlParameter("@Price", price), new SqlParameter("@MinQty", minQty), new SqlParameter("@Stock", stock)
                );
                ClearFields();
                LoadResources();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء إضافة المادة:\n" + ex.Message);
            }
        }

        private void UpdateSelectedResource()
        {
            int? targetId = selectedResourceId;
            if (targetId == null && dgvResources.CurrentRow != null && dgvResources.CurrentRow.Cells["الرمز"].Value != null)
                targetId = Convert.ToInt32(dgvResources.CurrentRow.Cells["الرمز"].Value);

            if (targetId == null)
            {
                MessageBox.Show("يرجى اختيار مادة من الجدول لتعديلها.");
                return;
            }

            if (!TryReadResourceInputs(out string name, out string unit, out decimal price, out decimal minQty, out decimal stock))
                return;

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Resources SET Name = @Name, Unit = @Unit, Price = @Price, MinQty = @MinQty, Stock = @Stock WHERE Id = @Id",
                    new SqlParameter("@Id", targetId.Value), new SqlParameter("@Name", name), new SqlParameter("@Unit", unit),
                    new SqlParameter("@Price", price), new SqlParameter("@MinQty", minQty), new SqlParameter("@Stock", stock)
                );
                ClearFields();
                LoadResources();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تعديل المادة:\n" + ex.Message);
            }
        }

        private void DeleteSelectedResource()
        {
            int? targetId = selectedResourceId;
            if (targetId == null && dgvResources.CurrentRow != null && dgvResources.CurrentRow.Cells["الرمز"].Value != null)
                targetId = Convert.ToInt32(dgvResources.CurrentRow.Cells["الرمز"].Value);

            if (targetId == null) return;

            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Resources WHERE Id = @Id", new SqlParameter("@Id", targetId.Value));
                ClearFields();
                LoadResources();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء حذف المادة:\n" + ex.Message);
            }
        }
    }
}