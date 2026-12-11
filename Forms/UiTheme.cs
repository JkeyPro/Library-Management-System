using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    internal static class UiTheme
    {
        internal static readonly Color Navy = Color.FromArgb(23, 43, 77);
        internal static readonly Color Gold = Color.FromArgb(197, 160, 74);
        internal static readonly Color White = Color.White;
        internal static readonly Color WarmOffWhite = Color.FromArgb(247, 245, 240);
        internal static readonly Color Border = Color.FromArgb(218, 220, 224);
        internal static readonly Color SecondaryText = Color.FromArgb(105, 112, 123);
        internal static readonly Color InputBack = Color.FromArgb(252, 252, 251);

        private static readonly Font BodyFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        private static readonly Font LabelFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        private static readonly Font ButtonFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        internal static void Apply(Form form)
        {
            form.FormBorderStyle = FormBorderStyle.Sizable;
            form.MaximizeBox = true;
            form.MinimizeBox = true;
            form.BackColor = WarmOffWhite;
            form.ForeColor = Navy;
            form.Font = BodyFont;

            ApplyControlTree(form);
            ApplyResponsiveLayout(form);

            form.ResumeLayout(true);
        }

        private static void ApplyResponsiveLayout(Form form)
        {
            Control header = FindControl(form, "pnlHeader");
            Control formTitle = FindControl(form, "pnlBookFormTitle", "pnlAuthorFormTitle", "pnlPublisherFormTitle", "pnlCategoryFormTitle", "pnlMemberFormTitle");
            Control gridTitle = FindControl(form, "pnlGridTitle");
            Control grid = FindControl(form, "dgvBooks", "dgvAuthors", "dgvPublishers", "dgvCategories", "dgvMembers");

            AnchorControl(header, AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            AnchorControl(formTitle, AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            AnchorControl(gridTitle, AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            AnchorControl(grid, AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
        }

        private static Control FindControl(Control parent, params string[] names)
        {
            foreach (string name in names)
            {
                Control[] matches = parent.Controls.Find(name, true);
                if (matches.Length > 0)
                    return matches[0];
            }
            return null;
        }

        private static void AnchorControl(Control control, AnchorStyles anchor)
        {
            if (control != null)
                control.Anchor = anchor;
        }

        private static void ApplyControlTree(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                Panel panel = control as Panel;
                Button button = control as Button;
                Label label = control as Label;
                TextBox textBox = control as TextBox;
                ComboBox comboBox = control as ComboBox;
                DataGridView grid = control as DataGridView;

                if (panel != null)
                    StylePanel(panel);
                else if (button != null)
                    StyleButton(button);
                else if (label != null)
                    StyleLabel(label);
                else if (textBox != null)
                    StyleTextBox(textBox);
                else if (comboBox != null)
                    StyleComboBox(comboBox);
                else if (grid != null)
                    StyleGrid(grid);

                if (control.HasChildren)
                    ApplyControlTree(control);
            }
        }

        private static void StylePanel(Panel panel)
        {
            string name = panel.Name ?? string.Empty;
            if (name.IndexOf("Header", StringComparison.OrdinalIgnoreCase) >= 0 ||
                name.IndexOf("GridTitle", StringComparison.OrdinalIgnoreCase) >= 0 ||
                name.IndexOf("FormTitle", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                panel.BackColor = Navy;
            }
            else if (name.IndexOf("Sidebar", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                panel.BackColor = Navy;
            }
            else
            {
                panel.BackColor = White;
                panel.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private static void StyleButton(Button button)
        {
            string name = button.Name ?? string.Empty;
            bool primary = name.IndexOf("Login", StringComparison.OrdinalIgnoreCase) >= 0 ||
                           name.IndexOf("Save", StringComparison.OrdinalIgnoreCase) >= 0 ||
                           name.IndexOf("Add", StringComparison.OrdinalIgnoreCase) >= 0 ||
                           name.IndexOf("Dashboard", StringComparison.OrdinalIgnoreCase) >= 0;

            button.Font = ButtonFont;
            button.Cursor = Cursors.Hand;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            button.FlatAppearance.BorderColor = primary ? Gold : Border;
            button.BackColor = primary ? Gold : White;
            button.ForeColor = primary ? Navy : Navy;
            button.UseVisualStyleBackColor = false;
        }

        private static void StyleLabel(Label label)
        {
            string name = label.Name ?? string.Empty;
            label.Font = LabelFont;
            label.ForeColor = SecondaryText;

            if (name.IndexOf("Title", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                label.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                label.ForeColor = Navy;
            }

            if (name.IndexOf("Subtitle", StringComparison.OrdinalIgnoreCase) >= 0 ||
                name.IndexOf("Empty", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                label.ForeColor = SecondaryText;
            }

            Control parent = label.Parent;
            if (parent != null && (parent.Name.IndexOf("Header", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                   parent.Name.IndexOf("GridTitle", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                   parent.Name.IndexOf("FormTitle", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                   parent.Name.IndexOf("Sidebar", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                label.ForeColor = name.IndexOf("Subtitle", StringComparison.OrdinalIgnoreCase) >= 0
                    ? Color.FromArgb(218, 224, 235)
                    : White;
            }
        }

        private static void StyleTextBox(TextBox textBox)
        {
            textBox.BackColor = InputBack;
            textBox.ForeColor = Navy;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Font = BodyFont;
        }

        private static void StyleComboBox(ComboBox comboBox)
        {
            comboBox.BackColor = InputBack;
            comboBox.ForeColor = Navy;
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.Font = BodyFont;
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Border;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = White;
            grid.ColumnHeadersDefaultCellStyle.Font = ButtonFont;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Navy;
            grid.DefaultCellStyle.BackColor = White;
            grid.DefaultCellStyle.ForeColor = Navy;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 224, 184);
            grid.DefaultCellStyle.SelectionForeColor = Navy;
            grid.AlternatingRowsDefaultCellStyle.BackColor = WarmOffWhite;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        }
    }
}
