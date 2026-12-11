using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WarehouseManagementSystem
{
    public class ReportsForm : Form
    {
        private ComboBox cmbReportType;
        private Button btnRefresh, btnPrint;
        private Panel topBar;
        private DataGridView dgvReport;

        public ReportsForm()
        {
            Text = "التقارير - نظام إدارة المخازن";
            Size = new Size(980, 520);
            MinimumSize = new Size(760, 440);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(248, 246, 242);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Arial", 10);

            BuildUI();
            LoadSelectedReport();
        }

        private void BuildUI()
        {
            Color titleColor = Color.FromArgb(30, 41, 59);
            Color softGrayHeader = Color.FromArgb(230, 232, 236);
            Color blueSelection = Color.FromArgb(0, 120, 215);
            Color refreshSkyBlue = Color.FromArgb(59, 130, 246);
            Color printSlate = Color.FromArgb(71, 85, 105);

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25, 15, 25, 20),
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.FromArgb(248, 246, 242)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Label lblTitle = new Label
            {
                Text = "التقارير المخزنية والمالية",
                Font = new Font("Arial", 15, FontStyle.Bold),
                ForeColor = titleColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                RightToLeft = RightToLeft.Yes
            };
            root.Controls.Add(lblTitle, 0, 0);

            topBar = new Panel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes };
            cmbReportType = new ComboBox { Size = new Size(235, 28), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.White, ForeColor = titleColor, RightToLeft = RightToLeft.Yes };
            cmbReportType.Items.AddRange(new object[]
            {
                "تقرير أرصدة المواد",
                "تقرير الوصولات المخزنية",
                "تقرير القيود المالية"
            });
            cmbReportType.SelectedIndex = 0;

            btnRefresh = new Button
            {
                Text = "تحديث التقرير",
                Size = new Size(125, 30),
                BackColor = refreshSkyBlue,
                ForeColor = Color.White,
                Font = new Font("Arial", 10f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                RightToLeft = RightToLeft.Yes
            };
            btnRefresh.FlatAppearance.BorderSize = 0;

            btnPrint = new Button
            {
                Text = "طباعة التقرير",
                Size = new Size(125, 30),
                BackColor = printSlate,
                ForeColor = Color.White,
                Font = new Font("Arial", 10f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                RightToLeft = RightToLeft.Yes
            };
            btnPrint.FlatAppearance.BorderSize = 0;

            topBar.Controls.AddRange(new Control[] { cmbReportType, btnRefresh, btnPrint });
            root.Controls.Add(topBar, 0, 1);

            dgvReport = new DataGridView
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
            dgvReport.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = softGrayHeader,
                ForeColor = titleColor,
                Font = new Font("Arial", 10.5f, FontStyle.Bold),
                SelectionBackColor = softGrayHeader,
                SelectionForeColor = titleColor,
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };
            dgvReport.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = titleColor,
                Font = new Font("Arial", 10.5f),
                SelectionBackColor = blueSelection,
                SelectionForeColor = Color.White,
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };
            dgvReport.RowTemplate.Height = 28;
            dgvReport.ColumnHeadersHeight = 34;

            root.Controls.Add(dgvReport, 0, 2);

            btnRefresh.Click += (s, e) => LoadSelectedReport();
            btnPrint.Click += (s, e) => PrintHelper.PrintGrid(dgvReport, cmbReportType.SelectedItem?.ToString() ?? "تقرير النظام");
            cmbReportType.SelectedIndexChanged += (s, e) => LoadSelectedReport();
            dgvReport.DataBindingComplete += (s, e) => FormatGridColumns();

            Controls.Add(root);

            topBar.Resize += (s, e) => LayoutTopBarFromRight();
            LayoutTopBarFromRight();
        }

        private void LayoutTopBarFromRight()
        {
            if (topBar == null) return;
            int rightEdge = topBar.ClientSize.Width;
            int gap = 8;
            int y = 6;

            foreach (Control c in new Control[] { cmbReportType, btnRefresh, btnPrint })
            {
                if (c == null) continue;
                rightEdge -= c.Width;
                c.Location = new Point(Math.Max(0, rightEdge), y);
                rightEdge -= gap;
            }
        }

        private void FormatGridColumns()
        {
            if (dgvReport.Columns["RealId"] != null)
                dgvReport.Columns["RealId"].Visible = false;

            if (dgvReport.Columns["التسلسل"] != null)
            {
                dgvReport.Columns["التسلسل"].DisplayIndex = 0;
                dgvReport.Columns["التسلسل"].FillWeight = 45;
            }

            foreach (DataGridViewColumn col in dgvReport.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }
        }

        private void LoadSelectedReport()
        {
            try
            {
                string selected = cmbReportType.SelectedItem?.ToString() ?? "";
                string query = selected switch
                {
                    "تقرير الوصولات المخزنية" =>
                        "SELECT Id AS [RealId], ReceiptType AS [النوع], Party AS [الجهة], WarehouseName AS [المخزن], ReceiptDate AS [التاريخ], TotalAmount AS [الإجمالي] FROM Receipts ORDER BY Id DESC",
                    "تقرير القيود المالية" =>
                        "SELECT Id AS [RealId], EntryType AS [النوع], Party AS [الجهة], Amount AS [المبلغ], EntryDate AS [التاريخ], Notes AS [ملاحظات] FROM Accounts ORDER BY Id DESC",
                    _ =>
                        @"SELECT Id AS [RealId], Name AS [اسم المادة], Unit AS [الوحدة], Price AS [السعر],
                                 MinQty AS [الحد الأدنى], Stock AS [الرصيد],
                                 CASE WHEN Stock <= 0 THEN N'منتهي' WHEN Stock <= MinQty THEN N'قليل' ELSE N'جيد' END AS [الحالة]
                          FROM Resources ORDER BY Id"
                };

                DataTable dt = DatabaseHelper.GetDataTable(query);

                if (!dt.Columns.Contains("التسلسل"))
                {
                    DataColumn serialCol = new DataColumn("التسلسل", typeof(int));
                    dt.Columns.Add(serialCol);
                    serialCol.SetOrdinal(0);
                }

                for (int i = 0; i < dt.Rows.Count; i++)
                    dt.Rows[i]["التسلسل"] = i + 1;

                dgvReport.DataSource = dt;
                FormatGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تحميل التقرير:\n" + ex.Message);
            }
        }
    }
}