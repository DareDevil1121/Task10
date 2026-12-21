using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace GradesLayered
{
    public class MainForm : Form
    {
        readonly GradeService service = new GradeService();
        readonly ComboBox cbStudent = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        readonly ComboBox cbCourse = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        readonly NumericUpDown numScore = new NumericUpDown { Maximum = 100 };
        readonly Label lblAvg = new Label();
        readonly DataGridView grid = new DataGridView
        {
            ReadOnly = true,
            AllowUserToAddRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        public MainForm()
        {
            Text = "Qiymət idarəetməsi";
            ClientSize = new Size(640, 420);

            Put(new Label { Text = "Tələbə:" }, 10, 14, 70);
            Put(cbStudent, 90, 10, 200);
            Put(new Label { Text = "Fənn:" }, 310, 14, 50);
            Put(cbCourse, 370, 10, 200);
            Put(new Label { Text = "Qiymət:" }, 10, 49, 70);
            Put(numScore, 90, 45, 80);
            var btnAdd = Put(new Button { Text = "Əlavə et" }, 190, 45, 100);
            var btnUpdate = Put(new Button { Text = "Yenilə" }, 300, 45, 100);
            var btnDelete = Put(new Button { Text = "Sil" }, 410, 45, 100);
            Put(lblAvg, 10, 85, 300);
            Put(grid, 10, 115, 620);
            grid.Height = 295;

            Load += (s, e) => Run(() =>
            {
                Fill(cbStudent, service.GetStudents());
                Fill(cbCourse, service.GetCourses());
                RefreshGrid();
            });
            cbStudent.SelectedIndexChanged += (s, e) => Run(ShowAverage);

            btnAdd.Click += (s, e) => Run(() =>
            {
                if (cbStudent.SelectedValue is int st && cbCourse.SelectedValue is int co)
                {
                    service.Add(st, co, (int)numScore.Value);
                    RefreshGrid();
                }
            });
            btnUpdate.Click += (s, e) => Run(() =>
            {
                if (grid.CurrentRow?.Cells["GradeId"].Value is int id &&
                    cbStudent.SelectedValue is int st && cbCourse.SelectedValue is int co)
                {
                    service.Update(id, st, co, (int)numScore.Value);
                    RefreshGrid();
                }
            });
            btnDelete.Click += (s, e) => Run(() =>
            {
                if (grid.CurrentRow?.Cells["GradeId"].Value is int id &&
                    MessageBox.Show("Silinsin?", "Təsdiq", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    service.Delete(id);
                    RefreshGrid();
                }
            });

            grid.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = grid.Rows[e.RowIndex];
                cbStudent.SelectedValue = row.Cells["StudentId"].Value;
                cbCourse.SelectedValue = row.Cells["CourseId"].Value;
                numScore.Value = (int)row.Cells["Qiymət"].Value;
            };
            grid.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewColumn col in grid.Columns)
                    if (col.Name.EndsWith("Id")) col.Visible = false;
            };
        }

        T Put<T>(T control, int x, int y, int width) where T : Control
        {
            control.SetBounds(x, y, width, 27);
            Controls.Add(control);
            return control;
        }
        static void Fill(ComboBox cb, DataTable data)
        {
            cb.DisplayMember = "Name";
            cb.ValueMember = "Id";
            cb.DataSource = data;
        }
        void RefreshGrid()
        {
            grid.DataSource = service.GetGrades();
            ShowAverage();
        }
        void ShowAverage()
        {
            if (!(cbStudent.SelectedValue is int id)) return;
            double? avg = service.GetAverage(id);
            lblAvg.Text = avg == null ? "Qiymət yoxdur" : $"Orta bal: {avg:F2}";
        }
        static void Run(Action action)
        {
            try { action(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Xəta"); }
        }
    }
}