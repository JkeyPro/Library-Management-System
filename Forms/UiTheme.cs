using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    internal static class UiTheme
    {
        internal static readonly Color Navy = Color.FromArgb(16, 27, 53);
        internal static readonly Color NavyLight = Color.FromArgb(27, 42, 74);
        internal static readonly Color Gold = Color.FromArgb(214, 168, 79);
        internal static readonly Color White = Color.White;
        internal static readonly Color WarmOffWhite = Color.FromArgb(244, 246, 250);
        internal static readonly Color PrimaryText = Color.FromArgb(32, 43, 60);
        internal static readonly Color Border = Color.FromArgb(225, 230, 239);
        internal static readonly Color SecondaryText = Color.FromArgb(119, 129, 150);
        internal static readonly Color Success = Color.FromArgb(46, 157, 112);
        internal static readonly Color Warning = Color.FromArgb(228, 162, 59);
        internal static readonly Color Danger = Color.FromArgb(217, 83, 79);
        internal static readonly Color InputBack = Color.White;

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
            form.AutoScaleMode = AutoScaleMode.Font;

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
            Control sidebar = FindControl(form, "pnlSidebar");
            Control main = FindControl(form, "pnlMain");

            AnchorControl(header, AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            AnchorControl(formTitle, AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            AnchorControl(gridTitle, AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            AnchorControl(grid, AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
            AnchorControl(sidebar, AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left);
            AnchorControl(main, AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);

            foreach (DataGridView dataGrid in FindControls<DataGridView>(form))
            {
                dataGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                dataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
                dataGrid.RowTemplate.Height = 32;
            }

            foreach (string panelName in new[] { "pnlBookForm", "pnlMemberForm", "pnlAuthorForm", "pnlPublisherForm", "pnlCategoryForm" })
            {
                Control panel = FindControl(form, panelName);
                AnchorControl(panel, AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left);
            }
        }

        private static IEnumerable<T> FindControls<T>(Control parent) where T : Control
        {
            foreach (Control control in parent.Controls)
            {
                T typed = control as T;
                if (typed != null) yield return typed;
                if (control.HasChildren)
                    foreach (T child in FindControls<T>(control)) yield return child;
            }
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
                NumericUpDown numericUpDown = control as NumericUpDown;
                DateTimePicker dateTimePicker = control as DateTimePicker;
                CheckBox checkBox = control as CheckBox;
                ListControl listControl = control as ListControl;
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
                else if (numericUpDown != null)
                    StyleNumericUpDown(numericUpDown);
                else if (dateTimePicker != null)
                    StyleDateTimePicker(dateTimePicker);
                else if (checkBox != null)
                    StyleCheckBox(checkBox);
                else if (listControl != null)
                    StyleListControl(listControl);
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
            bool danger = name.IndexOf("Delete", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Deactivate", StringComparison.OrdinalIgnoreCase) >= 0;
            bool primary = !danger && (name.IndexOf("Login", StringComparison.OrdinalIgnoreCase) >= 0 ||
                           name.IndexOf("Save", StringComparison.OrdinalIgnoreCase) >= 0 ||
                           name.IndexOf("Add", StringComparison.OrdinalIgnoreCase) >= 0 ||
                           name.IndexOf("Dashboard", StringComparison.OrdinalIgnoreCase) >= 0 ||
                           name.IndexOf("Update", StringComparison.OrdinalIgnoreCase) >= 0);

            button.Font = ButtonFont;
            button.Cursor = Cursors.Hand;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = primary || danger ? 0 : 1;
            button.FlatAppearance.BorderColor = danger ? Danger : (primary ? Gold : Border);
            button.BackColor = danger ? Danger : (primary ? Gold : White);
            button.ForeColor = danger || primary ? White : PrimaryText;
            button.Padding = new Padding(8, 0, 8, 0);
            button.AutoEllipsis = true;
            button.UseVisualStyleBackColor = false;
        }

        private static void StyleLabel(Label label)
        {
            string name = label.Name ?? string.Empty;
            bool emphasized = label.Font != null && (label.Font.Style & FontStyle.Bold) == FontStyle.Bold;
            float originalSize = label.Font == null ? LabelFont.Size : label.Font.Size;
            bool displayHeading = originalSize >= 14F;
            label.Font = LabelFont;
            label.ForeColor = SecondaryText;

            // Preserve intentionally emphasized field labels from code-built dialogs.
            // The shared theme should normalize their family and size without making
            // required-field captions look like secondary helper text.
            if (emphasized)
            {
                label.Font = new Font("Segoe UI", displayHeading ? originalSize : 9.5F, FontStyle.Bold);
                label.ForeColor = PrimaryText;
            }

            if (name.IndexOf("Title", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                label.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                label.ForeColor = PrimaryText;
            }

            if (name.IndexOf("Subtitle", StringComparison.OrdinalIgnoreCase) >= 0 ||
                name.IndexOf("Empty", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                label.ForeColor = SecondaryText;
            }

            // Single-line labels hosted by a layout cell read best when vertically
            // centered. Multiline/helper labels keep their original top alignment.
            if (!label.AutoSize && label.Dock == DockStyle.Fill && label.Height <= 34 && label.TextAlign == ContentAlignment.TopLeft)
                label.TextAlign = ContentAlignment.MiddleLeft;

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
            textBox.ForeColor = PrimaryText;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Font = BodyFont;
            textBox.Margin = new Padding(0, 3, 0, 3);
        }

        private static void StyleComboBox(ComboBox comboBox)
        {
            comboBox.BackColor = InputBack;
            comboBox.ForeColor = PrimaryText;
            // Standard keeps the native dropdown border visible while retaining
            // the project's white surface and dark navy text.
            comboBox.FlatStyle = FlatStyle.Standard;
            comboBox.Font = BodyFont;
            comboBox.Margin = new Padding(0, 3, 0, 3);
        }

        private static void StyleNumericUpDown(NumericUpDown numericUpDown)
        {
            numericUpDown.BackColor = InputBack;
            numericUpDown.ForeColor = PrimaryText;
            numericUpDown.BorderStyle = BorderStyle.FixedSingle;
            numericUpDown.Font = BodyFont;
            numericUpDown.Margin = new Padding(0, 3, 0, 3);
        }

        private static void StyleDateTimePicker(DateTimePicker dateTimePicker)
        {
            dateTimePicker.CalendarMonthBackground = InputBack;
            dateTimePicker.CalendarForeColor = PrimaryText;
            dateTimePicker.CalendarTitleBackColor = Navy;
            dateTimePicker.CalendarTitleForeColor = White;
            dateTimePicker.Font = BodyFont;
            dateTimePicker.Margin = new Padding(0, 3, 0, 3);
        }

        private static void StyleCheckBox(CheckBox checkBox)
        {
            checkBox.ForeColor = SecondaryText;
            checkBox.Font = BodyFont;
            checkBox.TextAlign = ContentAlignment.MiddleLeft;
            checkBox.Margin = new Padding(0, 3, 0, 3);
        }

        private static void StyleListControl(ListControl listControl)
        {
            listControl.BackColor = InputBack;
            listControl.ForeColor = PrimaryText;
            listControl.Font = BodyFont;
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
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Navy;
            grid.DefaultCellStyle.BackColor = White;
            grid.DefaultCellStyle.ForeColor = PrimaryText;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(244, 231, 198);
            grid.DefaultCellStyle.SelectionForeColor = PrimaryText;
            grid.AlternatingRowsDefaultCellStyle.BackColor = WarmOffWhite;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        }
    }
}
