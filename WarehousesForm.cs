using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WarehouseManagementSystem
{
    public class WarehousesForm : Form
    {
        private TextBox txtName, txtLocation, txtManager;
        private ComboBox cmbStatus;
        private Button btnClear, btnSave, btnUpdate, btnDelete, btnPrint;
        private Panel topBar, bottomBar;
        private DataGridView dgvWarehouses;
        private int? selectedWarehouseId = null;

        public WarehousesForm()
        {
            Text = "إدارة المخازن الرئيسية - نظام إدارة المخازن";
            Size = new Size(920, 520);
            MinimumSize = new Size(820, 460);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(248, 246, 242);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Arial", 10);

            BuildUI();
            LoadWarehouses();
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
                Text = "إدارة المخازن الرئيسية",
                Font = new Font("Arial", 15, FontStyle.Bold),
                ForeColor = titleColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                RightToLeft = RightToLeft.Yes
            };
            root.Controls.Add(lblTitle, 0, 0);

            topBar = new Panel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes };
            txtName = CreateRightTextBox("اسم المخزن", new Size(205, 28), titleColor);
            txtLocation = CreateRightTextBox("الموقع / العنوان", new Size(195, 28), titleColor);
            txtManager = CreateRightTextBox("مسؤول المخزن", new Size(175, 28), titleColor);

            cmbStatus = new ComboBox { Size = new Size(110, 28), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.White, ForeColor = titleColor, RightToLeft = RightToLeft.Yes };
            cmbStatus.Items.AddRange(new object[] { "نشط", "متوقف" });
            cmbStatus.SelectedIndex = 0;

            btnClear = CreateActionButton("تفريغ الحقول", new Size(122, 30), clearSkyBlue, Color.White, 10f);

            topBar.Controls.AddRange(new Control[] { txtName, txtLocation, txtManager, cmbStatus, btnClear });
            root.Controls.Add(topBar, 0, 1);

            dgvWarehouses = CreateRightAlignedGrid(titleColor, softGrayHeader, blueSelection);
            root.Controls.Add(dgvWarehouses, 0, 2);

            bottomBar = new Panel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes };
            btnSave = CreateActionButton("حفظ", new Size(115, 34), saveGreen, Color.White, 10.5f);
            btnUpdate = CreateActionButton("تعديل", new Size(115, 34), updateBlue, Color.White, 10.5f);
            btnDelete = CreateActionButton("حذف", new Size(115, 34), deleteRed, Color.White, 10.5f);
            btnPrint = CreateActionButton("طباعة", new Size(115, 34), printSlate, Color.White, 10.5f);

            btnClear.Click += (s, e) => ClearFields();
            dgvWarehouses.SelectionChanged += (s, e) => PopulateFromSelectedRow();
            dgvWarehouses.DataBindingComplete += (s, e) => FormatGridColumns();
            btnSave.Click += (s, e) => AddWarehouse();
            btnUpdate.Click += (s, e) => UpdateSelectedWarehouse();
            btnDelete.Click += (s, e) => DeleteSelectedWarehouse();
            btnPrint.Click += (s, e) => PrintHelper.PrintGrid(dgvWarehouses, "تقرير المخازن الرئيسية");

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

            foreach (Control c in new Control[] { txtName, txtLocation, txtManager, cmbStatus, btnClear })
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
            if (dgvWarehouses.Columns["الرمز"] != null)
                dgvWarehouses.Columns["الرمز"].Visible = false;

            if (dgvWarehouses.Columns["التسلسل"] != null)
            {
                dgvWarehouses.Columns["التسلسل"].DisplayIndex = 0;
                dgvWarehouses.Columns["التسلسل"].FillWeight = 45;
            }

            foreach (DataGridViewColumn col in dgvWarehouses.Columns)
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
            if (dgvWarehouses.CurrentRow == null || dgvWarehouses.CurrentRow.Cells["الرمز"].Value == null)
                return;

            selectedWarehouseId = Convert.ToInt32(dgvWarehouses.CurrentRow.Cells["الرمز"].Value);
            txtName.Text = dgvWarehouses.CurrentRow.Cells["اسم المخزن"].Value?.ToString() ?? "";
            txtLocation.Text = dgvWarehouses.CurrentRow.Cells["الموقع"].Value?.ToString() ?? "";
            txtManager.Text = dgvWarehouses.CurrentRow.Cells["المسؤول"].Value?.ToString() ?? "";

            string status = dgvWarehouses.CurrentRow.Cells["الحالة"].Value?.ToString() ?? "";
            if (!string.IsNullOrEmpty(status) && cmbStatus.Items.Contains(status))
                cmbStatus.SelectedItem = status;
        }

        private void ClearFields()
        {
            selectedWarehouseId = null;
            txtName.Clear();
            txtLocation.Clear();
            txtManager.Clear();
            cmbStatus.SelectedIndex = 0;
            txtName.Focus();
        }

        private void LoadWarehouses()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetDataTable(
                    "SELECT Id AS [الرمز], ROW_NUMBER() OVER (ORDER BY Id) AS [التسلسل], Name AS [اسم المخزن], Location AS [الموقع], Manager AS [المسؤول], Status AS [الحالة] FROM Warehouses ORDER BY Id"
                );
                dgvWarehouses.DataSource = dt;
                FormatGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء جلب المخازن:\n" + ex.Message);
            }
        }

        private void AddWarehouse()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم المخزن.");
                return;
            }

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO Warehouses (Name, Location, Manager, Status) VALUES (@Name, @Location, @Manager, @Status)",
                    new SqlParameter("@Name", txtName.Text.Trim()),
                    new SqlParameter("@Location", string.IsNullOrWhiteSpace(txtLocation.Text) ? "غير محدد" : txtLocation.Text.Trim()),
                    new SqlParameter("@Manager", string.IsNullOrWhiteSpace(txtManager.Text) ? "غير محدد" : txtManager.Text.Trim()),
                    new SqlParameter("@Status", cmbStatus.SelectedItem?.ToString() ?? "نشط")
                );
                ClearFields();
                LoadWarehouses();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء إضافة المخزن:\n" + ex.Message);
            }
        }

        private void UpdateSelectedWarehouse()
        {
            int? targetId = selectedWarehouseId;
            if (targetId == null && dgvWarehouses.CurrentRow != null && dgvWarehouses.CurrentRow.Cells["الرمز"].Value != null)
                targetId = Convert.ToInt32(dgvWarehouses.CurrentRow.Cells["الرمز"].Value);

            if (targetId == null)
            {
                MessageBox.Show("يرجى اختيار مخزن من الجدول لتعديله.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم المخزن.");
                return;
            }

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Warehouses SET Name = @Name, Location = @Location, Manager = @Manager, Status = @Status WHERE Id = @Id",
                    new SqlParameter("@Id", targetId.Value),
                    new SqlParameter("@Name", txtName.Text.Trim()),
                    new SqlParameter("@Location", string.IsNullOrWhiteSpace(txtLocation.Text) ? "غير محدد" : txtLocation.Text.Trim()),
                    new SqlParameter("@Manager", string.IsNullOrWhiteSpace(txtManager.Text) ? "غير محدد" : txtManager.Text.Trim()),
                    new SqlParameter("@Status", cmbStatus.SelectedItem?.ToString() ?? "نشط")
                );
                ClearFields();
                LoadWarehouses();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تعديل بيانات المخزن:\n" + ex.Message);
            }
        }

        private void DeleteSelectedWarehouse()
        {
            int? targetId = selectedWarehouseId;
            if (targetId == null && dgvWarehouses.CurrentRow != null && dgvWarehouses.CurrentRow.Cells["الرمز"].Value != null)
                targetId = Convert.ToInt32(dgvWarehouses.CurrentRow.Cells["الرمز"].Value);

            if (targetId == null) return;

            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Warehouses WHERE Id = @Id", new SqlParameter("@Id", targetId.Value));
                ClearFields();
                LoadWarehouses();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء حذف المخزن:\n" + ex.Message);
            }
        }
    }
}