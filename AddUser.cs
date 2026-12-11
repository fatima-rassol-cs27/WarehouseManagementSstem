using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WarehouseManagementSystem
{
    public class AddUser : Form
    {
        private TextBox txtFullName, txtUsername, txtPassword;
        private ComboBox cmbRole, cmbStatus;
        private Button btnClear, btnSave, btnUpdate, btnDelete, btnPrint;
        private Panel topBar, bottomBar;
        private DataGridView dgvUsers;
        private int? selectedUserId = null;

        public AddUser()
        {
            Text = "إدارة المستخدمين - نظام إدارة المخازن";
            Size = new Size(980, 520);
            MinimumSize = new Size(860, 460);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(248, 246, 242);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Arial", 10);

            BuildUI();
            LoadUsers();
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
                Text = "إدارة المستخدمين",
                Font = new Font("Arial", 15, FontStyle.Bold),
                ForeColor = titleColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                RightToLeft = RightToLeft.Yes
            };
            root.Controls.Add(lblTitle, 0, 0);

            topBar = new Panel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes };
            txtFullName = CreateRightTextBox("الاسم الكامل", new Size(185, 28), titleColor);
            txtUsername = CreateRightTextBox("اسم المستخدم", new Size(145, 28), titleColor);
            txtPassword = CreateRightTextBox("كلمة المرور", new Size(145, 28), titleColor);
            txtPassword.UseSystemPasswordChar = true;

            cmbRole = new ComboBox { Size = new Size(135, 28), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.White, ForeColor = titleColor, RightToLeft = RightToLeft.Yes };
            cmbRole.Items.AddRange(new object[] { "مدير النظام", "أمين مخزن", "محاسب" });
            cmbRole.SelectedIndex = 0;

            cmbStatus = new ComboBox { Size = new Size(110, 28), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.White, ForeColor = titleColor, RightToLeft = RightToLeft.Yes };
            cmbStatus.Items.AddRange(new object[] { "نشط", "متوقف" });
            cmbStatus.SelectedIndex = 0;

            btnClear = CreateActionButton("تفريغ الحقول", new Size(135, 30), clearSkyBlue, Color.White, 10f);

            topBar.Controls.AddRange(new Control[] { txtFullName, txtUsername, txtPassword, cmbRole, cmbStatus, btnClear });
            root.Controls.Add(topBar, 0, 1);

            dgvUsers = CreateRightAlignedGrid(titleColor, softGrayHeader, blueSelection);
            root.Controls.Add(dgvUsers, 0, 2);

            bottomBar = new Panel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes };
            btnSave = CreateActionButton("حفظ", new Size(115, 34), saveGreen, Color.White, 10.5f);
            btnUpdate = CreateActionButton("تعديل", new Size(115, 34), updateBlue, Color.White, 10.5f);
            btnDelete = CreateActionButton("حذف", new Size(115, 34), deleteRed, Color.White, 10.5f);
            btnPrint = CreateActionButton("طباعة", new Size(115, 34), printSlate, Color.White, 10.5f);

            btnClear.Click += (s, e) => ClearFields();
            dgvUsers.SelectionChanged += (s, e) => PopulateFromSelectedRow();
            dgvUsers.DataBindingComplete += (s, e) => FormatGridColumns();
            btnSave.Click += (s, e) => AddNewUser();
            btnUpdate.Click += (s, e) => UpdateSelectedUser();
            btnDelete.Click += (s, e) => DeleteSelectedUser();
            btnPrint.Click += (s, e) => PrintHelper.PrintGrid(dgvUsers, "تقرير مستخدمي النظام");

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

            foreach (Control c in new Control[] { txtFullName, txtUsername, txtPassword, cmbRole, cmbStatus, btnClear })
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
            if (dgvUsers.Columns["الرمز"] != null)
                dgvUsers.Columns["الرمز"].Visible = false;

            if (dgvUsers.Columns["التسلسل"] != null)
            {
                dgvUsers.Columns["التسلسل"].DisplayIndex = 0;
                dgvUsers.Columns["التسلسل"].FillWeight = 45;
            }

            foreach (DataGridViewColumn col in dgvUsers.Columns)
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
            if (dgvUsers.CurrentRow == null || dgvUsers.CurrentRow.Cells["الرمز"].Value == null)
                return;

            selectedUserId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["الرمز"].Value);
            txtFullName.Text = dgvUsers.CurrentRow.Cells["الاسم الكامل"].Value?.ToString() ?? "";
            txtUsername.Text = dgvUsers.CurrentRow.Cells["اسم المستخدم"].Value?.ToString() ?? "";
            txtPassword.Text = dgvUsers.CurrentRow.Cells["كلمة المرور"].Value?.ToString() ?? "";

            string role = dgvUsers.CurrentRow.Cells["الصلاحية"].Value?.ToString() ?? "";
            if (!string.IsNullOrEmpty(role) && cmbRole.Items.Contains(role))
                cmbRole.SelectedItem = role;

            string status = dgvUsers.CurrentRow.Cells["الحالة"].Value?.ToString() ?? "";
            if (!string.IsNullOrEmpty(status) && cmbStatus.Items.Contains(status))
                cmbStatus.SelectedItem = status;
        }

        private void ClearFields()
        {
            selectedUserId = null;
            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            txtFullName.Focus();
        }

        private void LoadUsers()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetDataTable(
                    "SELECT Id AS [الرمز], ROW_NUMBER() OVER (ORDER BY Id) AS [التسلسل], FullName AS [الاسم الكامل], Username AS [اسم المستخدم], Password AS [كلمة المرور], Role AS [الصلاحية], Status AS [الحالة] FROM Users ORDER BY Id"
                );
                dgvUsers.DataSource = dt;
                FormatGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء جلب المستخدمين:\n" + ex.Message);
            }
        }

        private void AddNewUser()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("يرجى إدخال الاسم الكامل واسم المستخدم وكلمة المرور.");
                return;
            }

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO Users (FullName, Username, Password, Role, Status) VALUES (@FullName, @Username, @Password, @Role, @Status)",
                    new SqlParameter("@FullName", txtFullName.Text.Trim()),
                    new SqlParameter("@Username", txtUsername.Text.Trim()),
                    new SqlParameter("@Password", txtPassword.Text),
                    new SqlParameter("@Role", cmbRole.SelectedItem?.ToString() ?? "أمين مخزن"),
                    new SqlParameter("@Status", cmbStatus.SelectedItem?.ToString() ?? "نشط")
                );

                ClearFields();
                LoadUsers();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("اسم المستخدم هذا مستخدم مسبقاً، يرجى اختيار اسم آخر.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء إضافة المستخدم:\n" + ex.Message);
            }
        }

        private void UpdateSelectedUser()
        {
            int? targetId = selectedUserId;
            if (targetId == null && dgvUsers.CurrentRow != null && dgvUsers.CurrentRow.Cells["الرمز"].Value != null)
                targetId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["الرمز"].Value);

            if (targetId == null)
            {
                MessageBox.Show("يرجى اختيار مستخدم من الجدول لتعديله.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("يرجى إدخال الاسم الكامل واسم المستخدم وكلمة المرور.");
                return;
            }

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Users SET FullName = @FullName, Username = @Username, Password = @Password, Role = @Role, Status = @Status WHERE Id = @Id",
                    new SqlParameter("@Id", targetId.Value),
                    new SqlParameter("@FullName", txtFullName.Text.Trim()),
                    new SqlParameter("@Username", txtUsername.Text.Trim()),
                    new SqlParameter("@Password", txtPassword.Text),
                    new SqlParameter("@Role", cmbRole.SelectedItem?.ToString() ?? "أمين مخزن"),
                    new SqlParameter("@Status", cmbStatus.SelectedItem?.ToString() ?? "نشط")
                );

                ClearFields();
                LoadUsers();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("اسم المستخدم هذا مستخدم مسبقاً، يرجى اختيار اسم آخر.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تعديل بيانات المستخدم:\n" + ex.Message);
            }
        }

        private void DeleteSelectedUser()
        {
            int? targetId = selectedUserId;
            if (targetId == null && dgvUsers.CurrentRow != null && dgvUsers.CurrentRow.Cells["الرمز"].Value != null)
                targetId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["الرمز"].Value);

            if (targetId == null) return;

            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Users WHERE Id = @Id", new SqlParameter("@Id", targetId.Value));
                ClearFields();
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء حذف المستخدم:\n" + ex.Message);
            }
        }
    }
}