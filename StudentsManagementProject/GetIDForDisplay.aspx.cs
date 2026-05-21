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
	public partial class GetIDForDisplay : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{

			if (this.IsPostBack) // if "submit" was done
			{
				using (MySqlConnection conn = GlFunc.DbConn())
				{
					if (!GlFunc.IDExists(txtID.Value))
					{
						Response.Write("<script>alert('ID doesn't exist!');</script>");
						return;
					}
					Response.Redirect("DisplayStudent.aspx?ID=" + txtID.Value);
				}
			}	
		}
	}
}