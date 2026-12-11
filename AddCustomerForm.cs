using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WarehouseManagementSystem
{
    public class AddCustomerForm : Form
    {
        private TextBox txtName, txtPhone, txtAddress, txtBalance;
        private Button btnClear, btnSave, btnUpdate, btnDelete, btnPrint;
        private Panel topBar, bottomBar;
        private DataGridView dgvCustomers;
        private int? selectedCustomerId = null;

        public AddCustomerForm()
        {
            Text = "إدارة الزبائن - نظام إدارة المخازن";
            Size = new Size(920, 520);
            MinimumSize = new Size(820, 460);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(248, 246, 242);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Arial", 10);

            BuildUI();
            LoadCustomers();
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

            // مع RightToLeft.Yes يكون MiddleLeft هو بداية السطر (جهة اليمين)
            Label lblTitle = new Label
            {
                Text = "إدارة الزبائن",
                Font = new Font("Arial", 15, FontStyle.Bold),
                ForeColor = titleColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                RightToLeft = RightToLeft.Yes
            };
            root.Controls.Add(lblTitle, 0, 0);

            topBar = new Panel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes };
            txtName = CreateRightTextBox("اسم الزبون / المركز", new Size(205, 28), titleColor);
            txtPhone = CreateRightTextBox("رقم الهاتف", new Size(155, 28), titleColor);
            txtAddress = CreateRightTextBox("العنوان", new Size(195, 28), titleColor);
            txtBalance = CreateRightTextBox("الرصيد الافتتاحي", new Size(140, 28), titleColor);
            btnClear = CreateActionButton("تفريغ الحقول", new Size(115, 30), clearSkyBlue, Color.White, 10f);

            topBar.Controls.AddRange(new Control[] { txtName, txtPhone, txtAddress, txtBalance, btnClear });
            root.Controls.Add(topBar, 0, 1);

            dgvCustomers = new DataGridView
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

            // مع RightToLeft.Yes يكون MiddleLeft هو المحاذاة لليمين داخل الجدول
            dgvCustomers.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = softGrayHeader,
                ForeColor = titleColor,
                Font = new Font("Arial", 10.5f, FontStyle.Bold),
                SelectionBackColor = softGrayHeader,
                SelectionForeColor = titleColor,
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };

            dgvCustomers.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = titleColor,
                Font = new Font("Arial", 10.5f),
                SelectionBackColor = blueSelection,
                SelectionForeColor = Color.White,
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };

            dgvCustomers.RowTemplate.Height = 28;
            dgvCustomers.ColumnHeadersHeight = 34;

            root.Controls.Add(dgvCustomers, 0, 2);

            bottomBar = new Panel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes };
            btnSave = CreateActionButton("حفظ", new Size(115, 34), saveGreen, Color.White, 10.5f);
            btnUpdate = CreateActionButton("تعديل", new Size(115, 34), updateBlue, Color.White, 10.5f);
            btnDelete = CreateActionButton("حذف", new Size(115, 34), deleteRed, Color.White, 10.5f);
            btnPrint = CreateActionButton("طباعة", new Size(115, 34), printSlate, Color.White, 10.5f);

            btnClear.Click += (s, e) => ClearFields();
            dgvCustomers.SelectionChanged += (s, e) => PopulateFromSelectedRow();
            dgvCustomers.DataBindingComplete += (s, e) => FormatGridColumns();
            btnSave.Click += (s, e) => AddCustomer();
            btnUpdate.Click += (s, e) => UpdateSelectedCustomer();
            btnDelete.Click += (s, e) => DeleteSelectedCustomer();
            btnPrint.Click += (s, e) => PrintHelper.PrintGrid(dgvCustomers, "تقرير قائمة الزبائن");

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

        private void LayoutTopBarFromRight()
        {
            if (topBar == null) return;
            int rightEdge = topBar.ClientSize.Width;
            int gap = 8;
            int y = 6;

            foreach (Control c in new Control[] { txtName, txtPhone, txtAddress, txtBalance, btnClear })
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
            if (dgvCustomers.Columns["الرمز"] != null)
                dgvCustomers.Columns["الرمز"].Visible = false;

            if (dgvCustomers.Columns["التسلسل"] != null)
            {
                dgvCustomers.Columns["التسلسل"].DisplayIndex = 0;
                dgvCustomers.Columns["التسلسل"].FillWeight = 45;
            }

            foreach (DataGridViewColumn col in dgvCustomers.Columns)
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
            if (dgvCustomers.CurrentRow == null || dgvCustomers.CurrentRow.Cells["الرمز"].Value == null)
                return;

            selectedCustomerId = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["الرمز"].Value);
            txtName.Text = dgvCustomers.CurrentRow.Cells["اسم الزبون"].Value?.ToString() ?? "";
            txtPhone.Text = dgvCustomers.CurrentRow.Cells["رقم الهاتف"].Value?.ToString() ?? "";
            txtAddress.Text = dgvCustomers.CurrentRow.Cells["العنوان"].Value?.ToString() ?? "";
            txtBalance.Text = dgvCustomers.CurrentRow.Cells["الرصيد"].Value?.ToString() ?? "";
        }

        private void ClearFields()
        {
            selectedCustomerId = null;
            txtName.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            txtBalance.Clear();
            txtName.Focus();
        }

        private bool TryReadCustomerInputs(out string name, out string phone, out string address, out decimal balance)
        {
            name = txtName.Text.Trim();
            phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? "غير محدد" : txtPhone.Text.Trim();
            address = string.IsNullOrWhiteSpace(txtAddress.Text) ? "غير محدد" : txtAddress.Text.Trim();
            balance = 0;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("يرجى إدخال اسم الزبون.");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtBalance.Text) &&
                !decimal.TryParse(txtBalance.Text.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out balance) &&
                !decimal.TryParse(txtBalance.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out balance))
            {
                MessageBox.Show("يرجى إدخال رصيد صحيح.");
                return false;
            }

            return true;
        }

        private void LoadCustomers()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetDataTable(
                    "SELECT Id AS [الرمز], ROW_NUMBER() OVER (ORDER BY Id) AS [التسلسل], Name AS [اسم الزبون], Phone AS [رقم الهاتف], Address AS [العنوان], Balance AS [الرصيد] FROM Customers ORDER BY Id"
                );
                dgvCustomers.DataSource = dt;
                FormatGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء جلب الزبائن:\n" + ex.Message);
            }
        }

        private void AddCustomer()
        {
            if (!TryReadCustomerInputs(out string name, out string phone, out string address, out decimal balance))
                return;

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO Customers (Name, Phone, Address, Balance) VALUES (@Name, @Phone, @Address, @Balance)",
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Phone", phone),
                    new SqlParameter("@Address", address),
                    new SqlParameter("@Balance", balance)
                );

                ClearFields();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء إضافة الزبون:\n" + ex.Message);
            }
        }

        private void UpdateSelectedCustomer()
        {
            int? targetId = selectedCustomerId;
            if (targetId == null && dgvCustomers.CurrentRow != null && dgvCustomers.CurrentRow.Cells["الرمز"].Value != null)
                targetId = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["الرمز"].Value);

            if (targetId == null)
            {
                MessageBox.Show("يرجى اختيار زبون من الجدول لتعديله.");
                return;
            }

            if (!TryReadCustomerInputs(out string name, out string phone, out string address, out decimal balance))
                return;

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Customers SET Name = @Name, Phone = @Phone, Address = @Address, Balance = @Balance WHERE Id = @Id",
                    new SqlParameter("@Id", targetId.Value),
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Phone", phone),
                    new SqlParameter("@Address", address),
                    new SqlParameter("@Balance", balance)
                );

                ClearFields();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تعديل بيانات الزبون:\n" + ex.Message);
            }
        }

        private void DeleteSelectedCustomer()
        {
            int? targetId = selectedCustomerId;
            if (targetId == null && dgvCustomers.CurrentRow != null && dgvCustomers.CurrentRow.Cells["الرمز"].Value != null)
                targetId = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["الرمز"].Value);

            if (targetId == null) return;

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "DELETE FROM Customers WHERE Id = @Id",
                    new SqlParameter("@Id", targetId.Value)
                );
                ClearFields();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء حذف الزبون:\n" + ex.Message);
            }
        }
    }
}