using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace WarehouseManagementSystem
{
    public static class PrintHelper
    {
        public static void PrintGrid(DataGridView dgv, string reportTitle, string? subtitle = null)
        {
            if (dgv == null || dgv.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات في الجدول للطباعة.");
                return;
            }

            List<DataGridViewColumn> visibleCols = new List<DataGridViewColumn>();
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (col.Visible && col.Name != "RealId" && col.Name != "الرمز")
                    visibleCols.Add(col);
            }
            visibleCols.Sort((a, b) => a.DisplayIndex.CompareTo(b.DisplayIndex));

            int currentRowIndex = 0;

            PrintDocument printDoc = new PrintDocument();
            printDoc.DefaultPageSettings.Landscape = visibleCols.Count > 5;

            using Font titleFont = new Font("Arial", 16, FontStyle.Bold);
            using Font subFont = new Font("Arial", 10, FontStyle.Regular);
            using Font headerFont = new Font("Arial", 10, FontStyle.Bold);
            using Font cellFont = new Font("Arial", 9.5f, FontStyle.Regular);
            using StringFormat rtlCenter = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.DirectionRightToLeft
            };

            printDoc.PrintPage += (s, e) =>
            {
                Graphics g = e.Graphics!;
                int left = e.MarginBounds.Left;
                int right = e.MarginBounds.Right;
                int top = e.MarginBounds.Top;
                int width = e.MarginBounds.Width;
                int y = top;

                // عنوان التقرير والنظام
                g.DrawString("نظام إدارة المخازن", subFont, Brushes.DimGray, new RectangleF(left, y, width, 22), rtlCenter);
                y += 24;
                g.DrawString(reportTitle, titleFont, Brushes.Black, new RectangleF(left, y, width, 30), rtlCenter);
                y += 32;

                string meta = $"تاريخ الطباعة: {DateTime.Now:yyyy/MM/dd HH:mm}";
                if (!string.IsNullOrWhiteSpace(subtitle))
                    meta = $"{subtitle}   |   {meta}";

                g.DrawString(meta, subFont, Brushes.Black, new RectangleF(left, y, width, 22), rtlCenter);
                y += 30;

                float totalWeight = 0;
                foreach (var c in visibleCols) totalWeight += c.FillWeight;

                int headerHeight = 32;
                float currentX = right;

                // رسم رؤوس الأعمدة من اليمين إلى اليسار
                foreach (var col in visibleCols)
                {
                    float colW = (col.FillWeight / totalWeight) * width;
                    currentX -= colW;
                    RectangleF rect = new RectangleF(currentX, y, colW, headerHeight);
                    g.FillRectangle(Brushes.LightGray, rect);
                    g.DrawRectangle(Pens.Black, rect.X, rect.Y, rect.Width, rect.Height);
                    g.DrawString(col.HeaderText, headerFont, Brushes.Black, rect, rtlCenter);
                }

                y += headerHeight;
                int rowHeight = 28;

                // رسم الصفوف
                while (currentRowIndex < dgv.Rows.Count)
                {
                    DataGridViewRow row = dgv.Rows[currentRowIndex];
                    if (row.IsNewRow)
                    {
                        currentRowIndex++;
                        continue;
                    }

                    if (y + rowHeight > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    currentX = right;
                    foreach (var col in visibleCols)
                    {
                        float colW = (col.FillWeight / totalWeight) * width;
                        currentX -= colW;
                        RectangleF rect = new RectangleF(currentX, y, colW, rowHeight);
                        g.DrawRectangle(Pens.Gray, rect.X, rect.Y, rect.Width, rect.Height);
                        string val = row.Cells[col.Index].Value?.ToString() ?? "";
                        g.DrawString(val, cellFont, Brushes.Black, rect, rtlCenter);
                    }

                    y += rowHeight;
                    currentRowIndex++;
                }

                e.HasMorePages = false;
                currentRowIndex = 0;
            };

            using PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = printDoc,
                Width = 1000,
                Height = 700,
                RightToLeft = RightToLeft.Yes,
                RightToLeftLayout = true
            };
            preview.ShowDialog();
        }
    }
}