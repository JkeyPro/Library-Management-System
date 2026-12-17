using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    /// <summary>DataGridView with the clean application table style: flat, cream header, hairline rows, gold selection.</summary>
    [DesignerCategory("Code")]
    public class ThemedGrid : DataGridView
    {
        public ThemedGrid()
        {
            DoubleBuffered = true;
            BackgroundColor = AppTheme.White;
            BorderStyle = BorderStyle.None;
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            GridColor = AppTheme.Border;
            EnableHeadersVisualStyles = false;
            RowHeadersVisible = false;
            AllowUserToAddRows = false;
            AllowUserToDeleteRows = false;
            AllowUserToResizeRows = false;
            SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            MultiSelect = false;
            ReadOnly = true;
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            ColumnHeadersHeight = 42;
            RowTemplate.Height = 40;
            Font = AppTheme.FontBody;

            ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Cream;
            ColumnHeadersDefaultCellStyle.ForeColor = AppTheme.Navy;
            ColumnHeadersDefaultCellStyle.Font = AppTheme.FontBodyBold;
            ColumnHeadersDefaultCellStyle.SelectionBackColor = AppTheme.Cream;
            ColumnHeadersDefaultCellStyle.SelectionForeColor = AppTheme.Navy;
            ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            DefaultCellStyle.BackColor = AppTheme.White;
            DefaultCellStyle.ForeColor = AppTheme.TextPrimary;
            DefaultCellStyle.SelectionBackColor = AppTheme.GoldSoft;
            DefaultCellStyle.SelectionForeColor = AppTheme.Navy;
            DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
        }
    }
}
