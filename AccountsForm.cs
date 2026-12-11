using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WarehouseManagementSystem
{
    public class AccountsForm : Form
    {
        private ComboBox cmbEntryType;
        private TextBox txtParty, txtAmount, txtNotes;
        private DateTimePicker dtpDate;
        private Button btnClear, btnSave, btnUpdate, btnDelete, btnPrint;
        private Panel topBar, bottomBar;
        private DataGridView dgvAccounts;
        private int? selectedRealId = null;

        public AccountsForm()
        {
            Text = "الحسابات والمالية - نظام إدارة المخازن";
            Size = new Size(980, 540);
            MinimumSize = new Size(860, 460);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(248, 246, 242);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Arial", 10);

            BuildUI();
            LoadAccounts();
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
                Text = "الحسابات والمالية",
                Font = new Font("Arial", 15, FontStyle.Bold),
                ForeColor = titleColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                RightToLeft = RightToLeft.Yes
            };
            root.Controls.Add(lblTitle, 0, 0);

            topBar = new Panel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes };
            cmbEntryType = new ComboBox { Size = new Size(110, 28), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.White, ForeColor = titleColor, RightToLeft = RightToLeft.Yes };
            cmbEntryType.Items.AddRange(new object[] { "قبض", "صرف" });
            cmbEntryType.SelectedIndex = 0;

            txtParty = CreateRightTextBox("الجهة / الزبون", new Size(175, 28), titleColor);
            txtAmount = CreateRightTextBox("المبلغ", new Size(125, 28), titleColor);
            dtpDate = new DateTimePicker { Size = new Size(135, 28), Format = DateTimePickerFormat.Short, RightToLeft = RightToLeft.Yes };
            txtNotes = CreateRightTextBox("ملاحظات", new Size(185, 28), titleColor);
            btnClear = CreateActionButton("تفريغ الحقول", new Size(125, 30), clearSkyBlue, Color.White, 10f);

            topBar.Controls.AddRange(new Control[] { cmbEntryType, txtParty, txtAmount, dtpDate, txtNotes, btnClear });
            root.Controls.Add(topBar, 0, 1);

            dgvAccounts = CreateRightAlignedGrid(titleColor, softGrayHeader, blueSelection);
            root.Controls.Add(dgvAccounts, 0, 2);

            bottomBar = new Panel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes };
            btnSave = CreateActionButton("حفظ", new Size(115, 34), saveGreen, Color.White, 10.5f);
            btnUpdate = CreateActionButton("تعديل", new Size(115, 34), updateBlue, Color.White, 10.5f);
            btnDelete = CreateActionButton("حذف", new Size(115, 34), deleteRed, Color.White, 10.5f);
            btnPrint = CreateActionButton("طباعة", new Size(115, 34), printSlate, Color.White, 10.5f);

            btnClear.Click += (s, e) => ClearInputs();
            dgvAccounts.SelectionChanged += (s, e) => FillFieldsFromSelectedRow();
            dgvAccounts.DataBindingComplete += (s, e) => FormatGridColumns();
            btnSave.Click += (s, e) => AddAccountEntry();
            btnUpdate.Click += (s, e) => UpdateSelectedEntry();
            btnDelete.Click += (s, e) => DeleteSelectedEntry();
            btnPrint.Click += (s, e) => PrintHelper.PrintGrid(dgvAccounts, "تقرير القيود المالية والحسابات");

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

            foreach (Control c in new Control[] { cmbEntryType, txtParty, txtAmount, dtpDate, txtNotes, btnClear })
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
            if (dgvAccounts.Columns["RealId"] != null)
                dgvAccounts.Columns["RealId"].Visible = false;

            if (dgvAccounts.Columns["التسلسل"] != null)
            {
                dgvAccounts.Columns["التسلسل"].DisplayIndex = 0;
                dgvAccounts.Columns["التسلسل"].FillWeight = 45;
            }

            foreach (DataGridViewColumn col in dgvAccounts.Columns)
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

        private void FillFieldsFromSelectedRow()
        {
            if (dgvAccounts.CurrentRow == null || dgvAccounts.CurrentRow.Cells["RealId"].Value == null)
                return;

            var row = dgvAccounts.CurrentRow;
            selectedRealId = Convert.ToInt32(row.Cells["RealId"].Value);
            cmbEntryType.SelectedItem = row.Cells["النوع"].Value?.ToString() ?? "قبض";
            txtParty.Text = row.Cells["الجهة"].Value?.ToString() ?? "";
            txtAmount.Text = row.Cells["المبلغ"].Value?.ToString() ?? "";
            txtNotes.Text = row.Cells["ملاحظات"].Value?.ToString() ?? "";

            if (DateTime.TryParse(row.Cells["التاريخ"].Value?.ToString(), out DateTime entryDate))
                dtpDate.Value = entryDate;
        }

        private void LoadAccounts()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetDataTable(
                    "SELECT Id AS [RealId], EntryType AS [النوع], Party AS [الجهة], Amount AS [المبلغ], EntryDate AS [التاريخ], Notes AS [ملاحظات] FROM Accounts ORDER BY Id"
                );

                if (!dt.Columns.Contains("التسلسل"))
                {
                    DataColumn serialCol = new DataColumn("التسلسل", typeof(int));
                    dt.Columns.Add(serialCol);
                    serialCol.SetOrdinal(0);
                }

                for (int i = 0; i < dt.Rows.Count; i++)
                    dt.Rows[i]["التسلسل"] = i + 1;

                dgvAccounts.DataSource = dt;
                FormatGridColumns();
                selectedRealId = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء جلب القيود المالية:\n" + ex.Message);
            }
        }

        private static bool TryParseDecimal(string text, out decimal value)
        {
            string trimmed = text.Trim();
            return decimal.TryParse(trimmed, NumberStyles.Any, CultureInfo.CurrentCulture, out value) ||
                   decimal.TryParse(trimmed, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }

        private void AddAccountEntry()
        {
            if (string.IsNullOrWhiteSpace(txtParty.Text))
            {
                MessageBox.Show("يرجى إدخال اسم الجهة أو الزبون.");
                return;
            }

            if (!TryParseDecimal(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("يرجى إدخال مبلغ صحيح أكبر من صفر.");
                return;
            }

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO Accounts (EntryType, Party, Amount, EntryDate, Notes) VALUES (@EntryType, @Party, @Amount, @EntryDate, @Notes)",
                    new SqlParameter("@EntryType", cmbEntryType.SelectedItem?.ToString() ?? "قبض"),
                    new SqlParameter("@Party", txtParty.Text.Trim()),
                    new SqlParameter("@Amount", amount),
                    new SqlParameter("@EntryDate", dtpDate.Value.Date),
                    new SqlParameter("@Notes", string.IsNullOrWhiteSpace(txtNotes.Text) ? "بدون ملاحظات" : txtNotes.Text.Trim())
                );
                ClearInputs();
                LoadAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء حفظ القيد المالي:\n" + ex.Message);
            }
        }

        private void UpdateSelectedEntry()
        {
            if (selectedRealId == null && dgvAccounts.CurrentRow != null && dgvAccounts.CurrentRow.Cells["RealId"].Value != null)
                selectedRealId = Convert.ToInt32(dgvAccounts.CurrentRow.Cells["RealId"].Value);

            if (selectedRealId == null)
            {
                MessageBox.Show("يرجى اختيار قيد من الجدول أولاً لتعديله.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtParty.Text))
            {
                MessageBox.Show("يرجى إدخال اسم الجهة أو الزبون.");
                return;
            }

            if (!TryParseDecimal(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("يرجى إدخال مبلغ صحيح أكبر من صفر.");
                return;
            }

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Accounts SET EntryType = @EntryType, Party = @Party, Amount = @Amount, EntryDate = @EntryDate, Notes = @Notes WHERE Id = @Id",
                    new SqlParameter("@Id", selectedRealId.Value),
                    new SqlParameter("@EntryType", cmbEntryType.SelectedItem?.ToString() ?? "قبض"),
                    new SqlParameter("@Party", txtParty.Text.Trim()),
                    new SqlParameter("@Amount", amount),
                    new SqlParameter("@EntryDate", dtpDate.Value.Date),
                    new SqlParameter("@Notes", string.IsNullOrWhiteSpace(txtNotes.Text) ? "بدون ملاحظات" : txtNotes.Text.Trim())
                );
                ClearInputs();
                LoadAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تعديل القيد المالي:\n" + ex.Message);
            }
        }

        private void DeleteSelectedEntry()
        {
            if (dgvAccounts.CurrentRow == null || dgvAccounts.CurrentRow.Cells["RealId"].Value == null) return;

            int id = Convert.ToInt32(dgvAccounts.CurrentRow.Cells["RealId"].Value);
            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Accounts WHERE Id = @Id", new SqlParameter("@Id", id));
                ClearInputs();
                LoadAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء حذف القيد المالي:\n" + ex.Message);
            }
        }

        private void ClearInputs()
        {
            txtParty.Clear();
            txtAmount.Clear();
            txtNotes.Clear();
            cmbEntryType.SelectedIndex = 0;
            dtpDate.Value = DateTime.Today;
            selectedRealId = null;
        }
    }
}