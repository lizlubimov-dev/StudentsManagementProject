using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentsManagementProject
{
	public partial class What : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (this.IsPostBack)
			{
				using (MySqlConnection conn = GlFunc.DbConn())
				{
					if (txtName.Value != "")
					{
						string sSql = "Update Students Set name = @pName";
						using (MySqlCommand cmd = new MySqlCommand(sSql, conn))
						{
							cmd.Parameters.AddWithValue("@pName", txtName.Value);
							cmd.ExecuteNonQuery();
						}
					}
					if (txtAge.Value != "")
					{
						string sSql = "Update Students Set Age = @pAge";
						using (MySqlCommand cmd = new MySqlCommand(sSql, conn))
						{
							cmd.Parameters.AddWithValue("@pAge", txtName.Value);
							cmd.ExecuteNonQuery();
						}
					}
					if (txtCourse.Value != "")
					{
						string sSql = "Update Students Set Course = @pCourse";
						using (MySqlCommand cmd = new MySqlCommand(sSql, conn))
						{
							cmd.Parameters.AddWithValue("@pCourse", txtName.Value);
							cmd.ExecuteNonQuery();
						}
					}
					if (txtAverage.Value != "")
					{
						string sSql = "Update Students Set Average = @pAverage";
						using (MySqlCommand cmd = new MySqlCommand(sSql, conn))
						{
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

						string sSql = "Update Students Set ID = @ID";
						using (MySqlCommand cmd = new MySqlCommand(sSql, conn))
						{
							cmd.Parameters.AddWithValue("@pID", txtID.Value);
							cmd.ExecuteNonQuery();
						}
					}

					Response.Write("<script>alert('Updated Successfuly');</script>");
				}
			}
		}
	}
}