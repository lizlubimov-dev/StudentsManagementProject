using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Data;

namespace StudentsManagementProject
{
	public partial class CreateCollegeStudent : Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (this.IsPostBack) // if "submit" was done
			{
				using (MySqlConnection conn = GlFunc.DbConn())
				{
					DataSet ds = new DataSet();
					if (GlFunc.IDExists(txtID.Value))
					{
						Response.Write("<script>alert('ID already exists!');</script>");
						return;
					}
					using (MySqlCommand cmd = new MySqlCommand("INSERT INTO CollegeStudents (ID, Name, Age, Course, Average) VALUES (@pID, @pName, @pAge, @pCourse, @pAverage)", conn))
					{
						cmd.Parameters.AddWithValue("@pID", txtID.Value);
						cmd.Parameters.AddWithValue("@pName", txtName.Value);
						cmd.Parameters.AddWithValue("@pAge", txtAge.Value);
						cmd.Parameters.AddWithValue("@pCourse", txtCourse.Value);
						cmd.Parameters.AddWithValue("@pAverage", txtAverage.Value);

						cmd.ExecuteNonQuery();
						Response.Write("<script>alert('Student Created Successfully!');</script>");
					}
				}
			}
		}
	}
}