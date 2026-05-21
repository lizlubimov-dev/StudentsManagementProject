using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentsManagementProject
{
	public partial class UpdateCollegeStudent : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (this.IsPostBack)
			{
				using (MySqlConnection conn = GlFunc.DbConn())
				{
					if (txtName.Value != "")
					{
						string sSql = "Update CollegeStudents Set name = @pName Where ID = @pID";
						using (MySqlCommand cmd = new MySqlCommand(sSql, conn))
						{
							cmd.Parameters.AddWithValue("@pID", Request.QueryString["ID"]);
							cmd.Parameters.AddWithValue("@pName", txtName.Value);
							cmd.ExecuteNonQuery();
						}
					}
					if (txtAge.Value != "")
					{
						string sSql = "Update CollegeStudents Set Age = @pAge Where ID = @pID";
						using (MySqlCommand cmd = new MySqlCommand(sSql, conn))
						{
							cmd.Parameters.AddWithValue("@pID", Request.QueryString["ID"]);
							cmd.Parameters.AddWithValue("@pAge", txtName.Value);
							cmd.ExecuteNonQuery();
						}
					}
					if (txtCourse.Value != "")
					{
						string sSql = "Update CollegeStudents Set Course = @pCourse Where ID = @pID";
						using (MySqlCommand cmd = new MySqlCommand(sSql, conn))
						{
							cmd.Parameters.AddWithValue("@pID", Request.QueryString["ID"]);
							cmd.Parameters.AddWithValue("@pCourse", txtName.Value);
							cmd.ExecuteNonQuery();
						}
					}
					if (txtAverage.Value != "")
					{
						string sSql = "Update CollegeStudents Set Average = @pAverage Where ID = @pID";
						using (MySqlCommand cmd = new MySqlCommand(sSql, conn))
						{
							cmd.Parameters.AddWithValue("@pID", Request.QueryString["ID"]);
							cmd.Parameters.AddWithValue("@pAverage", txtName.Value);
							cmd.ExecuteNonQuery();
						}
					}
					if (txtID.Value != "")
					{
						if (GlFunc.IDExists(txtID.Value))
						{
							Response.Write("<script>alert('This ID already exists!');</script>");
							return;
						}

						string sSql = "Update CollegeStudents Set ID = @pNewID Where ID = @pID";
						using (MySqlCommand cmd = new MySqlCommand(sSql, conn))
						{
							cmd.Parameters.AddWithValue("@pID", Request.QueryString["ID"]);
							cmd.Parameters.AddWithValue("@pNewID", txtID.Value);
							cmd.ExecuteNonQuery();
						}
					}

					Response.Write("<script>alert('Updated Successfuly');</script>");
				}
			}
		}
	}
}