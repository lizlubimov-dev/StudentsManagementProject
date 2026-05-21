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
	public partial class GetIDForUpdate : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{

			if (this.IsPostBack) // if "submit" was done
			{
				using (MySqlConnection conn = GlFunc.DbConn())
				{
					DataSet ds = new DataSet();
					string sSqlQuery = "SELECT ID FROM Students WHERE ID = @pID";
					MySqlDataAdapter adapter = new MySqlDataAdapter(sSqlQuery, conn);
					bool isCollegeStudent = false;
					using (MySqlCommand cmd = new MySqlCommand(sSqlQuery, conn))
					{
						cmd.Parameters.AddWithValue("@pID", txtID.Value);
						adapter.SelectCommand = cmd;
						adapter.Fill(ds);
					}
					if (!(ds.Tables[0].Rows.Count > 0))
					{
						isCollegeStudent = true;
					}
					sSqlQuery = "SELECT ID FROM CollegeStudents WHERE ID = @pID";
					using (MySqlCommand cmd = new MySqlCommand(sSqlQuery, conn))
					{
						cmd.Parameters.AddWithValue("@pID", txtID.Value);
						adapter.SelectCommand = cmd;
						adapter.Fill(ds);
					}
					if (!(ds.Tables[0].Rows.Count > 0))
					{
						Response.Write("<script>alert('ID doesn't exist!');</script>");
						return;
					}

					if (isCollegeStudent)
					{
						Response.Redirect("UpdateCollegeStudent.aspx?ID=" + txtID.Value);
					}
					else
					{
						Response.Redirect("UpdateStudent.aspx?ID=" + txtID.Value);
					}
				}
			}	
		}
	}
}