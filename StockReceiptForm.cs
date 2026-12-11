using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WarehouseManagementSystem
{
    public class StockReceiptForm : Form
    {
        private ComboBox cmbReceiptType, cmbWarehouse, cmbResource;
        private TextBox txtParty, txtQty, txtPrice;
        private DateTimePicker dtpDate;
        private Button btnAddItem, btnSaveReceipt, btnClearReceipt, btnPrintReceipt;
        private Panel headerRow, itemRow, bottomBar;
        private DataGridView dgvItems;
        private DataTable itemsTable;

        public StockReceiptForm()
        {
            Text = "الوصولات المخزنية - نظام إدارة المخازن";
            Size = new Size(1020, 560);
            MinimumSize = new Size(860, 480);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(248, 246, 242);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Arial", 10);

            InitItemsTable();
            BuildUI();
            LoadLookupData();
        }

        private void InitItemsTable()
        {
            itemsTable = new DataTable();
            itemsTable.Columns.Add("التسلسل", typeof(int));
            itemsTable.Columns.Add("اسم المادة", typeof(string));
            itemsTable.Columns.Add("الكمية", typeof(decimal));
            itemsTable.Columns.Add("السعر", typeof(decimal));
            itemsTable.Columns.Add("المجموع الفرعي", typeof(decimal));
        }

        private void RefreshSerialNumbers()
        {
            for (int i = 0; i < itemsTable.Rows.Count; i++)
                itemsTable.Rows[i]["التسلسل"] = i + 1;
        }

        private void BuildUI()
        {
            Color titleColor = Color.FromArgb(30, 41, 59);
            Color softGrayHeader = Color.FromArgb(230, 232, 236);
            Color blueSelection = Color.FromArgb(0, 120, 215);

            Color clearSkyBlue = Color.FromArgb(59, 130, 246);
            Color saveGreen = Color.FromArgb(34, 139, 87);
            Color printSlate = Color.FromArgb(71, 85, 105);

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25, 15, 25, 20),
                ColumnCount = 1,
                RowCount = 5,
                BackColor = Color.FromArgb(248, 246, 242)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));

            Label lblTitle = new Label
            {
                Text = "الوصولات المخزنية",
                Font = new Font("Arial", 15, FontStyle.Bold),
                ForeColor = titleColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                RightToLeft = RightToLeft.Yes
            };
            root.Controls.Add(lblTitle, 0, 0);

            headerRow = new Panel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes };
            cmbReceiptType = new ComboBox { Size = new Size(145, 28), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.White, ForeColor = titleColor, RightToLeft = RightToLeft.Yes };
            cmbReceiptType.Items.AddRange(new object[] { "إدخال مخزني", "إخراج مخزني" });
            cmbReceiptType.SelectedIndex = 0;

            txtParty = CreateRightTextBox("الجهة / المورد / الزبون", new Size(195, 28), titleColor);
            cmbWarehouse = new ComboBox { Size = new Size(165, 28), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.White, ForeColor = titleColor, RightToLeft = RightToLeft.Yes };
            dtpDate = new DateTimePicker { Size = new Size(140, 28), Format = DateTimePickerFormat.Short, RightToLeft = RightToLeft.Yes };

            headerRow.Controls.AddRange(new Control[] { cmbReceiptType, txtParty, cmbWarehouse, dtpDate });
            root.Controls.Add(headerRow, 0, 1);

            itemRow = new Panel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes };
            cmbResource = new ComboBox { Size = new Size(225, 28), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.White, ForeColor = titleColor, RightToLeft = RightToLeft.Yes };
            cmbResource.SelectedIndexChanged += (s, e) => FillDefaultPrice();

            txtQty = CreateRightTextBox("الكمية", new Size(120, 28), titleColor);
            txtPrice = CreateRightTextBox("السعر", new Size(120, 28), titleColor);
            btnAddItem = CreateActionButton("+ إضافة مادة للوصل", new Size(150, 30), clearSkyBlue, Color.White, 10f);

            itemRow.Controls.AddRange(new Control[] { cmbResource, txtQty, txtPrice, btnAddItem });
            root.Controls.Add(itemRow, 0, 2);

            dgvItems = new DataGridView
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
                RowHeadersVisible = false,
                DataSource = itemsTable
            };
            dgvItems.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = softGrayHeader,
                ForeColor = titleColor,
                Font = new Font("Arial", 10.5f, FontStyle.Bold),
                SelectionBackColor = softGrayHeader,
                SelectionForeColor = titleColor,
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };
            dgvItems.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = titleColor,
                Font = new Font("Arial", 10.5f),
                SelectionBackColor = blueSelection,
                SelectionForeColor = Color.White,
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };
            dgvItems.RowTemplate.Height = 28;
            dgvItems.ColumnHeadersHeight = 34;

            root.Controls.Add(dgvItems, 0, 3);

            bottomBar = new Panel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes };
            btnSaveReceipt = CreateActionButton("حفظ الوصل", new Size(140, 36), saveGreen, Color.White, 10.5f);
            btnClearReceipt = CreateActionButton("تفريغ الوصل", new Size(130, 36), clearSkyBlue, Color.White, 10f);
            btnPrintReceipt = CreateActionButton("طباعة الوصل", new Size(130, 36), printSlate, Color.White, 10f);

            btnAddItem.Click += (s, e) => AddItemToGrid();
            btnSaveReceipt.Click += (s, e) => SaveReceipt();
            btnClearReceipt.Click += (s, e) => ClearReceipt();
            btnPrintReceipt.Click += (s, e) =>
            {
                string info = $"النوع: {cmbReceiptType.Text} | الجهة: {(string.IsNullOrWhiteSpace(txtParty.Text) ? "غير محدد" : txtParty.Text.Trim())} | المخزن: {cmbWarehouse.Text} | التاريخ: {dtpDate.Value:yyyy/MM/dd}";
                PrintHelper.PrintGrid(dgvItems, "وصل مخزني", info);
            };
            dgvItems.DataBindingComplete += (s, e) => FormatGridColumns();

            bottomBar.Controls.AddRange(new Control[] { btnSaveReceipt, btnClearReceipt, btnPrintReceipt });
            root.Controls.Add(bottomBar, 0, 4);

            Controls.Add(root);

            headerRow.Resize += (s, e) => LayoutHeaderFromRight();
            itemRow.Resize += (s, e) => LayoutItemFromRight();
            bottomBar.Resize += (s, e) => LayoutBottomFromRight();

            LayoutHeaderFromRight();
            LayoutItemFromRight();
            LayoutBottomFromRight();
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

        private void LayoutRowFromRight(Panel? container, Control[] controls, int gap, int y)
        {
            if (container == null) return;
            int rightEdge = container.ClientSize.Width;

            foreach (Control c in controls)
            {
                if (c == null) continue;
                rightEdge -= c.Width;
                c.Location = new Point(Math.Max(0, rightEdge), y);
                rightEdge -= gap;
            }
        }

        private void LayoutHeaderFromRight()
        {
            LayoutRowFromRight(headerRow, new Control[] { cmbReceiptType, txtParty, cmbWarehouse, dtpDate }, 8, 6);
        }

        private void LayoutItemFromRight()
        {
            LayoutRowFromRight(itemRow, new Control[] { cmbResource, txtQty, txtPrice, btnAddItem }, 8, 6);
        }

        private void LayoutBottomFromRight()
        {
            LayoutRowFromRight(bottomBar, new Control[] { btnSaveReceipt, btnClearReceipt, btnPrintReceipt }, 10, 6);
        }

        private void FormatGridColumns()
        {
            if (dgvItems.Columns["التسلسل"] != null)
            {
                dgvItems.Columns["التسلسل"].DisplayIndex = 0;
                dgvItems.Columns["التسلسل"].FillWeight = 45;
            }

            foreach (DataGridViewColumn col in dgvItems.Columns)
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

        private void ClearReceipt()
        {
            itemsTable.Clear();
            txtParty.Clear();
            txtQty.Clear();
            cmbReceiptType.SelectedIndex = 0;
            dtpDate.Value = DateTime.Today;
            FillDefaultPrice();
        }

        private void LoadLookupData()
        {
            try
            {
                DataTable whDt = DatabaseHelper.GetDataTable("SELECT Name FROM Warehouses ORDER BY Id");
                cmbWarehouse.DataSource = whDt;
                cmbWarehouse.DisplayMember = "Name";
                cmbWarehouse.ValueMember = "Name";

                DataTable resDt = DatabaseHelper.GetDataTable("SELECT Name, Price FROM Resources ORDER BY Id");
                cmbResource.DataSource = resDt;
                cmbResource.DisplayMember = "Name";
                cmbResource.ValueMember = "Name";

                FillDefaultPrice();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تحميل بيانات المخازن والمواد:\n" + ex.Message);
            }
        }

        private void FillDefaultPrice()
        {
            if (cmbResource.SelectedItem is DataRowView row && row["Price"] != DBNull.Value)
                txtPrice.Text = Convert.ToDecimal(row["Price"]).ToString(CultureInfo.InvariantCulture);
        }

        private static bool TryParseDecimal(string text, out decimal value)
        {
            string trimmed = text.Trim();
            return decimal.TryParse(trimmed, NumberStyles.Any, CultureInfo.CurrentCulture, out value) ||
                   decimal.TryParse(trimmed, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }

        private void AddItemToGrid()
        {
            string? resourceName = cmbResource.Text?.Trim();
            if (string.IsNullOrWhiteSpace(resourceName))
            {
                MessageBox.Show("يرجى اختيار مادة.");
                return;
            }

            if (!TryParseDecimal(txtQty.Text, out decimal qty) || qty <= 0 ||
                !TryParseDecimal(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("يرجى إدخال كمية أكبر من صفر وسعر صحيح.");
                return;
            }

            decimal subTotal = qty * price;
            itemsTable.Rows.Add(itemsTable.Rows.Count + 1, resourceName, qty, price, subTotal);
            RefreshSerialNumbers();
            txtQty.Clear();
        }

        private void SaveReceipt()
        {
            if (itemsTable.Rows.Count == 0)
            {
                MessageBox.Show("يرجى إضافة مادة واحدة على الأقل إلى الوصل.");
                return;
            }

            string receiptType = cmbReceiptType.SelectedItem?.ToString() ?? "إدخال مخزني";
            string party = string.IsNullOrWhiteSpace(txtParty.Text) ? "غير محدد" : txtParty.Text.Trim();
            string warehouse = cmbWarehouse.Text?.Trim() ?? "المخزن الرئيسي";
            DateTime receiptDate = dtpDate.Value.Date;

            decimal totalAmount = 0;
            foreach (DataRow r in itemsTable.Rows)
                totalAmount += Convert.ToDecimal(r["المجموع الفرعي"]);

            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                int receiptId;
                using (var cmd = new SqlCommand(
                    @"INSERT INTO Receipts (ReceiptType, Party, WarehouseName, ReceiptDate, TotalAmount)
                      OUTPUT INSERTED.Id
                      VALUES (@ReceiptType, @Party, @WarehouseName, @ReceiptDate, @TotalAmount)", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@ReceiptType", receiptType);
                    cmd.Parameters.AddWithValue("@Party", party);
                    cmd.Parameters.AddWithValue("@WarehouseName", warehouse);
                    cmd.Parameters.AddWithValue("@ReceiptDate", receiptDate);
                    cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                    receiptId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                foreach (DataRow item in itemsTable.Rows)
                {
                    string resName = item["اسم المادة"].ToString() ?? "";
                    decimal qty = Convert.ToDecimal(item["الكمية"]);
                    decimal price = Convert.ToDecimal(item["السعر"]);
                    decimal subTotal = Convert.ToDecimal(item["المجموع الفرعي"]);

                    using (var itemCmd = new SqlCommand(
                        @"INSERT INTO ReceiptItems (ReceiptId, ResourceName, Quantity, Price, SubTotal)
                          VALUES (@ReceiptId, @ResourceName, @Quantity, @Price, @SubTotal)", conn, tx))
                    {
                        itemCmd.Parameters.AddWithValue("@ReceiptId", receiptId);
                        itemCmd.Parameters.AddWithValue("@ResourceName", resName);
                        itemCmd.Parameters.AddWithValue("@Quantity", qty);
                        itemCmd.Parameters.AddWithValue("@Price", price);
                        itemCmd.Parameters.AddWithValue("@SubTotal", subTotal);
                        itemCmd.ExecuteNonQuery();
                    }

                    if (receiptType == "إخراج مخزني")
                    {
                        using var checkCmd = new SqlCommand("SELECT Stock FROM Resources WHERE Name = @Name", conn, tx);
                        checkCmd.Parameters.AddWithValue("@Name", resName);
                        object? stockObj = checkCmd.ExecuteScalar();
                        if (stockObj == null || stockObj == DBNull.Value)
                            throw new Exception($"المادة '{resName}' غير موجودة في جدول المواد.");

                        decimal currentStock = Convert.ToDecimal(stockObj);
                        if (currentStock < qty)
                            throw new Exception($"الرصيد غير كافٍ للمادة '{resName}' (المتوفر: {currentStock}).");

                        using var updOutCmd = new SqlCommand("UPDATE Resources SET Stock = Stock - @Qty WHERE Name = @Name", conn, tx);
                        updOutCmd.Parameters.AddWithValue("@Qty", qty);
                        updOutCmd.Parameters.AddWithValue("@Name", resName);
                        updOutCmd.ExecuteNonQuery();
                    }
                    else
                    {
                        using var updInCmd = new SqlCommand("UPDATE Resources SET Stock = Stock + @Qty WHERE Name = @Name", conn, tx);
                        updInCmd.Parameters.AddWithValue("@Qty", qty);
                        updInCmd.Parameters.AddWithValue("@Name", resName);
                        updInCmd.ExecuteNonQuery();
                    }
                }

                tx.Commit();
                itemsTable.Clear();
                txtParty.Clear();
                LoadLookupData();
                MessageBox.Show("تم حفظ الوصل وتحديث الأرصدة بنجاح.");
            }
            catch (Exception ex)
            {
                tx.Rollback();
                MessageBox.Show("تعذر حفظ الوصل:\n" + ex.Message);
            }
        }
    }
}