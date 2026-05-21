using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentsManagementProject
{
	public partial class DisplayStudent : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{

			using (MySqlConnection conn = GlFunc.DbConn())
			{
				DataSet ds = new DataSet();
				string sSqlQuery = "SELECT ID FROM Students WHERE ID = @pID";
				MySqlDataAdapter adapter = new MySqlDataAdapter(sSqlQuery, conn);
				bool isCollegeStudent = false;
				using (MySqlCommand cmd = new MySqlCommand(sSqlQuery, conn))
				{
					cmd.Parameters.AddWithValue("@pID", Request.QueryString["ID"]);
					adapter.SelectCommand = cmd;
					adapter.Fill(ds);
				}
				if (ds.Tables[0].Rows.Count > 0)
				{
					sSqlQuery = "SELECT ID, Name, Age FROM Students WHERE ID = @pID";
				}
				else
				{
					isCollegeStudent = true;
					sSqlQuery = "SELECT ID, Name, Age, Course, Average FROM CollegeStudents WHERE ID = @pID";
				}

				IPerson stud;
				ds = new DataSet();
				using (MySqlCommand cmd = new MySqlCommand(sSqlQuery, conn))
				{
					adapter = new MySqlDataAdapter(sSqlQuery, conn);
					cmd.Parameters.AddWithValue("@pID", Request.QueryString["ID"]);
					adapter.SelectCommand = cmd;
					adapter.Fill(ds);
					if (isCollegeStudent)
					{
						stud = new CollegeStudent(ds.Tables[0].Rows[0]["Name"].ToString(), Convert.ToInt32(ds.Tables[0].Rows[0]["Age"]), Convert.ToInt32(ds.Tables[0].Rows[0]["ID"]), Convert.ToInt32(ds.Tables[0].Rows[0]["Average"]), ds.Tables[0].Rows[0]["Course"].ToString());
					}
					else
					{
						stud = new Student(ds.Tables[0].Rows[0]["Name"].ToString(), Convert.ToInt32(ds.Tables[0].Rows[0]["Age"]), Convert.ToInt32(ds.Tables[0].Rows[0]["ID"]));
					}

					string Info = stud.DisplayInformation();
					string[] InfoArr = Info.Split(new string[] { "\r\n" }, StringSplitOptions.None);
					span1.InnerText = InfoArr[0];
					span2.InnerText = InfoArr[1];
					span3.InnerText = InfoArr[2];
					if (isCollegeStudent)
					{
						span4.InnerText = InfoArr[3];
						span5.InnerText = InfoArr[4];
					}
				}

				
			}
			
		}

		interface IPerson
		{
			string DisplayInformation();
		}

		class Student : IPerson
		{
			protected string studentName { get; set; }
			protected int age { get; set; }
			protected int studentID { get; set; }

			public Student(string studentName, int age, int studentID)
			{
				this.studentName = studentName;
				this.age = age;
				this.studentID = studentID;
			}

			public virtual string DisplayInformation()
			{
				string info = $"Student Name: {this.studentName}\r\nAge: {this.age}\r\nStudent ID: {studentID}";
				return info;
			}

			public Tuple<string, int, int> GetStudentInfo()
			{
				return Tuple.Create(this.studentName, this.age, this.studentID);
			}
		}

		class CollegeStudent : Student
		{
			private string course { get; set; }
			private int average { get; set; }
			public CollegeStudent(string studentName, int age, int studentID, int average, string course) : base(studentName, age, studentID)
			{
				this.average = average;
				this.course = course;
			}
			public override string DisplayInformation()
			{
				string info = base.DisplayInformation();
				info = info + $"\r\nAverage: {this.average}\r\nCourse: {this.course}";
				return info;
			}
		}
	}
}