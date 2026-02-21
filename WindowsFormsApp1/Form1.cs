using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private string con="Server=DESKTOP-SE02T72\\SQLEXPRESS;Database=basa38;Trusted_Connection=True;";
        public Form1()
        {
            InitializeComponent();
            SetupGrids();
        }
        private void SetupGrids()
        {
            colTeacher.Items.AddRange(new string[] { "Аслан А.", "Павел Л.", "Влад И." });
            colDay.Items.AddRange(new string[] { "ПНД", "ВТ", "СР", "ЧТ", "ПТ", "Сб" });

            string[] days = { "ПНД", "ВТ", "СР", "ЧТ", "ПТ", "Сб" };
            dgv2.Rows.Clear();
            foreach (var day in days)
            {
                for (int i = 1; i <= 6; i++)
                {
                    dgv2.Rows.Add(i == 1 ? day : "", i + " пара", "", "", "", "", "");
                }
            }
            RefreshScheduleGrid();
        }
        private void RefreshScheduleGrid()
        {
            using (SqlConnection connection = new SqlConnection(con))
            {
                foreach (DataGridViewRow row in dgv2.Rows)
                {
                    for (int i = 2; i <= 4; i++) row.Cells[i].Value = "";
                }
                string query = "SELECT TeacherName, DayOfWeek, Lesson1, Lesson2, Lesson3, Lesson4, Lesson5, Lesson6 FROM Schedule";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                foreach (DataRow dbRow in dt.Rows)
                {
                    string day = dbRow["DayOfWeek"].ToString();
                    string teacher = dbRow["TeacherName"].ToString();
                    int teacherColIndex = -1;
                    if (teacher == "Аслан А.") teacherColIndex = 2; 
                    else if (teacher == "Павел Л.") teacherColIndex = 3; 
                    else if (teacher == "Влад И.") teacherColIndex = 4;
                    if (teacherColIndex == -1) continue;
                    for (int lessonNum = 1; lessonNum <= 6; lessonNum++)
                    {
                        bool isBusy = dbRow["Lesson" + lessonNum] != DBNull.Value && Convert.ToBoolean(dbRow["Lesson" + lessonNum]);

                        if (isBusy)
                        {
                            foreach (DataGridViewRow dgvRow in dgv2.Rows)
                            {
                                int currentRowIdx = dgvRow.Index;
                                int dayStartIndex = (currentRowIdx / 6) * 6;
                                string rowDay = dgv2.Rows[dayStartIndex].Cells[0].Value.ToString();
                                string rowLesson = dgvRow.Cells[1].Value.ToString();
                                if (rowDay == day && rowLesson.Contains(lessonNum.ToString()))
                                {
                                    dgvRow.Cells[teacherColIndex].Value = "Занят";
                                    dgvRow.Cells[teacherColIndex].Style.BackColor = Color.LightPink;
                                }
                            }
                        }
                    }
                }
            }
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (dgv1.CurrentRow == null || dgv1.CurrentRow.IsNewRow) return;

            using (SqlConnection connection = new SqlConnection(con))
            {
                string sql = @"INSERT INTO Schedule (TeacherName, SubjectName, DayOfWeek, Lesson1, Lesson2, Lesson3, Lesson4, Lesson5, Lesson6) VALUES (@t, @s, @d, @p1, @p2, @p3, @p4, @p5, @p6)";
                SqlCommand cmd = new SqlCommand(sql, connection);
                var row = dgv1.CurrentRow;
                cmd.Parameters.AddWithValue("@t", row.Cells["colTeacher"].Value ?? "");
                cmd.Parameters.AddWithValue("@s", row.Cells["colSubject"].Value ?? "");
                cmd.Parameters.AddWithValue("@d", row.Cells["colDay"].Value ?? "");
                cmd.Parameters.AddWithValue("@p1", row.Cells["colL1"].Value ?? false);
                cmd.Parameters.AddWithValue("@p2", row.Cells["colL2"].Value ?? false);
                cmd.Parameters.AddWithValue("@p3", row.Cells["colL3"].Value ?? false);
                cmd.Parameters.AddWithValue("@p4", row.Cells["colL4"].Value ?? false);
                cmd.Parameters.AddWithValue("@p5", row.Cells["colL5"].Value ?? false);
                cmd.Parameters.AddWithValue("@p6", row.Cells["colL6"].Value ?? false);
                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();
                MessageBox.Show("Данные сохранены!");
                RefreshScheduleGrid();
            }
        }
        private void dgv1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgv1.Columns[e.ColumnIndex].Name == "colTeacher")
            {
                var cellSubj = dgv1.Rows[e.RowIndex].Cells["colSubject"] as DataGridViewComboBoxCell;
                string teacher = dgv1.Rows[e.RowIndex].Cells["colTeacher"].Value?.ToString();
                cellSubj.Items.Clear();
                if (teacher == "Аслан А.") cellSubj.Items.AddRange("Математика", "Базы данных");
                else if (teacher == "Павел Л.") cellSubj.Items.AddRange("ТРПО", "РПМ");
                else if (teacher == "Влад И.") cellSubj.Items.AddRange("Физ-ра", "ОБЖ");
                else cellSubj.Items.Add("Общая дисциплина");
            }
        }
    }
}