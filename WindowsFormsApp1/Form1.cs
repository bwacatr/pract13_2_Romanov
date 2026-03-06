using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private IList<Student> studentList = new List<Student>();
        public Form1()
        {
            InitializeComponent();
            initDataGridView();
        }

        

        private DataGridViewColumn dataGridViewColumn1 = null;
        private DataGridViewColumn dataGridViewColumn2 = null;
        private DataGridViewColumn dataGridViewColumn3 = null;
        private DataGridViewColumn dataGridViewColumn4 = null;
        private DataGridViewColumn dataGridViewColumn5 = null;

        private void initDataGridView()
        {
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Add(getDataGridViewColumn1());
            dataGridView1.Columns.Add(getDataGridViewColumn2());
            dataGridView1.Columns.Add(getDataGridViewColumn3());
            dataGridView1.Columns.Add(getDataGridViewColumn4());
            dataGridView1.Columns.Add(getDataGridViewColumn5());

            dataGridView1.AutoResizeColumns();
        }

        private DataGridViewColumn getDataGridViewColumn1()
        {
            if (dataGridViewColumn1 == null)
            {
                dataGridViewColumn1 = new DataGridViewTextBoxColumn();
                dataGridViewColumn1.Name = "";
                dataGridViewColumn1.HeaderText = "Фамилия";
                dataGridViewColumn1.ValueType = typeof(string);
                dataGridViewColumn1.Width = dataGridView1.Width / 5;
            }
            return dataGridViewColumn1;
        }

        private DataGridViewColumn getDataGridViewColumn2()
        {
            if (dataGridViewColumn2 == null)
            {
                dataGridViewColumn2 = new DataGridViewTextBoxColumn();
                dataGridViewColumn2.Name = "";
                dataGridViewColumn2.HeaderText = "Имя";
                dataGridViewColumn2.ValueType = typeof(string);
                dataGridViewColumn2.Width = dataGridView1.Width / 5;
            }
            return dataGridViewColumn2;
        }

        private DataGridViewColumn getDataGridViewColumn3()
        {
            if (dataGridViewColumn3 == null)
            {
                dataGridViewColumn3 = new DataGridViewTextBoxColumn();
                dataGridViewColumn3.Name = "";
                dataGridViewColumn3.HeaderText = "Отчество";
                dataGridViewColumn3.ValueType = typeof(string);
                dataGridViewColumn3.Width = dataGridView1.Width / 5;
            }
            return dataGridViewColumn3;
        }

        private DataGridViewColumn getDataGridViewColumn4()
        {
            if (dataGridViewColumn4 == null)
            {
                dataGridViewColumn4 = new DataGridViewTextBoxColumn();
                dataGridViewColumn4.Name = "";
                dataGridViewColumn4.HeaderText = "Номер зачетки";
                dataGridViewColumn4.ValueType = typeof(string);
                dataGridViewColumn4.Width = dataGridView1.Width / 5;
            }
            return dataGridViewColumn4;
        }

        private DataGridViewColumn getDataGridViewColumn5()
        {
            if (dataGridViewColumn5 == null)
            {
                dataGridViewColumn5 = new DataGridViewTextBoxColumn();
                dataGridViewColumn5.Name = "";
                dataGridViewColumn5.HeaderText = "Группа";
                dataGridViewColumn5.ValueType = typeof(string);
                dataGridViewColumn5.Width = dataGridView1.Width / 5;
            }
            return dataGridViewColumn5;
        }
        private void Form1_Load(object sender, EventArgs e)
        {   
        }

        private void showListInGrid()
        {
            dataGridView1.Rows.Clear();
            foreach (Student item in studentList)
            {
                DataGridViewRow row = new DataGridViewRow();
                DataGridViewTextBoxCell cell1 = new DataGridViewTextBoxCell();
                DataGridViewTextBoxCell cell2 = new DataGridViewTextBoxCell();
                DataGridViewTextBoxCell cell3 = new DataGridViewTextBoxCell();
                DataGridViewTextBoxCell cell4 = new DataGridViewTextBoxCell();
                DataGridViewTextBoxCell cell5 = new DataGridViewTextBoxCell();

                cell1.ValueType = typeof(string);
                cell1.Value = item.Surname;

                cell2.ValueType = typeof(string);
                cell2.Value = item.Name;

                cell3.ValueType = typeof(string);
                cell3.Value = item.Patronymic;

                cell4.ValueType = typeof(string);
                cell4.Value = item.RecordBookNumber;

                cell5.ValueType = typeof(string);
                cell5.Value = item.Group;

                row.Cells.Add(cell1);
                row.Cells.Add(cell2);
                row.Cells.Add(cell3);
                row.Cells.Add(cell4);
                row.Cells.Add(cell5);

                dataGridView1.Rows.Add(row);


            }
        }

        bool AddClickWorked = false;
        private void Add_Click(object sender, EventArgs e)
        {
            Student student = new Student(FirstName_box.Text, LastName_box.Text, Patronymic_box.Text, RecordBook_box.Text, Group_box.Text);
            string bucket = "";
            foreach (Student item in studentList)
            {
                bucket += " " + item.RecordBookNumber + " ";
            }

            if (bucket.Contains(student.RecordBookNumber))
            {
                MessageBox.Show("Данный номер зачетки уже присутствует в таблице");
            }
            else
            {
                studentList.Add(student);
            }
            
            
            showListInGrid();
            

        }

        private void deleteStudent(int elementIndex)
        {
            studentList.RemoveAt(elementIndex);

            showListInGrid();
        }

        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int index = dataGridView1.SelectedCells[0].RowIndex;

            DialogResult dr = MessageBox.Show("Удалить студента?", "", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    deleteStudent(index);
                }
                catch
                {

                }
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                
                
                    int index = dataGridView1.SelectedCells[0].RowIndex;
                    if (studentList.Count - 1 >= index)
                    {
                        LastName_box.Text = studentList[index].Surname;
                        FirstName_box.Text = studentList[index].Name;
                        Patronymic_box.Text = studentList[index].Patronymic;
                        RecordBook_box.Text = studentList[index].RecordBookNumber;
                        Group_box.Text = studentList[index].Group;
                    }

                
            }
            catch
            {

            }
                
            
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string bucket = "";
                foreach (Student item in studentList)
                {
                    bucket += " " + item.RecordBookNumber + " ";
                }

                if (bucket.Contains(RecordBook_box.Text))
                {
                    MessageBox.Show("Данный номер зачетки уже присутствует в таблице");
                }
                else
                {
                    int index = dataGridView1.SelectedCells[0].RowIndex;
                    if (studentList.Count - 1 >= index)
                    {
                        studentList[index].Surname = LastName_box.Text;
                        studentList[index].Name = FirstName_box.Text;
                        studentList[index].Patronymic = Patronymic_box.Text;
                        studentList[index].RecordBookNumber = RecordBook_box.Text;
                        studentList[index].Group = Group_box.Text;

                        showListInGrid();
                    }
                }

            }
            catch
            {

            }
        }

        private void RecordBook_box_TextChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < RecordBook_box.Text.Length;)
            {
                if (char.IsDigit(RecordBook_box.Text[i]) == false)
                {
                    RecordBook_box.Text = RecordBook_box.Text.Remove(i, 1);
                }
                else
                {
                    i++;
                }
            }
        }
    }
}
