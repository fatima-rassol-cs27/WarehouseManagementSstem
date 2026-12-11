using System;
using System.Drawing;
using System.Windows.Forms;

namespace WarehouseManagementSystem
{
    public class MainMenu : Form
    {
        private Button btnResources, btnCustomers, btnWarehouses, btnReceipts, btnAccounts, btnUsers, btnReports, btnSettings, btnLogout;
        private Label lblTitle;
        private TableLayoutPanel mainLayout;

        public MainMenu()
        {
            Text = "نظام إدارة المخازن - القائمة الرئيسية";
            Size = new Size(760, 660);
            MinimumSize = new Size(580, 560);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(248, 246, 242);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            BuildResponsiveUI();
            AdjustResponsiveFonts();
            Resize += (s, e) => AdjustResponsiveFonts();
        }

        private void BuildResponsiveUI()
        {
            Color titleColor = Color.FromArgb(30, 41, 59);
            Color warmBeigeButton = Color.FromArgb(214, 199, 179);
            Color borderBeige = Color.FromArgb(185, 167, 143);
            Color logoutCaramelBrown = Color.FromArgb(135, 108, 86);

            mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 246, 242),
                Padding = new Padding(45, 25, 45, 30),
                ColumnCount = 2,
                RowCount = 6
            };

            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 75F)); // عنوان لوحة التحكم
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 22.5F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 22.5F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 22.5F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 22.5F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F)); // زر تسجيل الخروج

            lblTitle = new Label
            {
                Text = "لوحة التحكم الرئيسية",
                Font = new Font("Arial", 22, FontStyle.Bold),
                ForeColor = titleColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            mainLayout.Controls.Add(lblTitle, 0, 0);
            mainLayout.SetColumnSpan(lblTitle, 2);

            btnResources = CreateResponsiveButton("إدارة الموارد والمنتجات", warmBeigeButton, titleColor, borderBeige);
            btnResources.Click += (s, e) => { new ResourcesForm().ShowDialog(); };

            btnCustomers = CreateResponsiveButton("إدارة الزبائن", warmBeigeButton, titleColor, borderBeige);
            btnCustomers.Click += (s, e) => { new AddCustomerForm().ShowDialog(); };

            btnWarehouses = CreateResponsiveButton("إدارة المخازن الرئيسية", warmBeigeButton, titleColor, borderBeige);
            btnWarehouses.Click += (s, e) => { new WarehousesForm().ShowDialog(); };

            btnAccounts = CreateResponsiveButton("الحسابات والمالية", warmBeigeButton, titleColor, borderBeige);
            btnAccounts.Click += (s, e) => { new AccountsForm().ShowDialog(); };

            btnUsers = CreateResponsiveButton("المستخدمون والصلاحيات", warmBeigeButton, titleColor, borderBeige);
            btnUsers.Click += (s, e) => { new AddUser().ShowDialog(); };

            btnReports = CreateResponsiveButton("التقارير والإحصائيات", warmBeigeButton, titleColor, borderBeige);
            btnReports.Click += (s, e) => { new ReportsForm().ShowDialog(); };

            btnReceipts = CreateResponsiveButton("وصولات الإدخال والإخراج", warmBeigeButton, titleColor, borderBeige);
            btnReceipts.Click += (s, e) => { new StockReceiptForm().ShowDialog(); };

            btnSettings = CreateResponsiveButton("إعدادات النظام", warmBeigeButton, titleColor, borderBeige);
            btnSettings.Click += (s, e) => { new SettingsForm().ShowDialog(); };

            // الصف 1 (يمين -> يسار)
            mainLayout.Controls.Add(btnResources, 0, 1);
            mainLayout.Controls.Add(btnCustomers, 1, 1);

            // الصف 2
            mainLayout.Controls.Add(btnWarehouses, 0, 2);
            mainLayout.Controls.Add(btnAccounts, 1, 2);

            // الصف 3
            mainLayout.Controls.Add(btnUsers, 0, 3);
            mainLayout.Controls.Add(btnReports, 1, 3);

            // الصف 4
            mainLayout.Controls.Add(btnReceipts, 0, 4);
            mainLayout.Controls.Add(btnSettings, 1, 4);

            // زر تسجيل الخروج بعرض الصف الأخير
            btnLogout = CreateResponsiveButton("تسجيل الخروج", logoutCaramelBrown, Color.White, Color.FromArgb(110, 86, 67));
            btnLogout.Margin = new Padding(120, 12, 120, 6);
            btnLogout.Click += (s, e) =>
            {
                this.Hide();
                LogingForm login = new LogingForm();
                login.ShowDialog();
                this.Close();
            };
            mainLayout.Controls.Add(btnLogout, 0, 5);
            mainLayout.SetColumnSpan(btnLogout, 2);

            Controls.Add(mainLayout);
        }

        private Button CreateResponsiveButton(string text, Color backColor, Color foreColor, Color borderColor)
        {
            return new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                Margin = new Padding(14, 10, 14, 10),
                BackColor = backColor,
                ForeColor = foreColor,
                Font = new Font("Arial", 13, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 1, BorderColor = borderColor },
                Cursor = Cursors.Hand
            };
        }

        private void AdjustResponsiveFonts()
        {
            float scale = Math.Max(0.9f, Math.Min(1.6f, ClientSize.Width / 760f));
            lblTitle.Font = new Font("Arial", 22f * scale, FontStyle.Bold);

            float btnFontSize = 12.5f * scale;
            foreach (Button btn in new[]
            {
                btnResources, btnCustomers, btnWarehouses, btnAccounts,
                btnUsers, btnReports, btnReceipts, btnSettings, btnLogout
            })
            {
                if (btn != null)
                    btn.Font = new Font("Arial", btnFontSize, FontStyle.Bold);
            }

            int sideMargin = Math.Max(80, ClientSize.Width / 5);
            if (btnLogout != null)
                btnLogout.Margin = new Padding(sideMargin, 10, sideMargin, 6);
        }
    }
}