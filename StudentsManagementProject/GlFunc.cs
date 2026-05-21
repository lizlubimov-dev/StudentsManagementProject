using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace StudentsManagementProject
{
	public static class GlFunc
	{
		public static bool IDExists(string sID)
		{
			using (MySqlConnection conn = DbConn())
			{
				DataSet ds = new DataSet();
				string sSqlQuery = "SELECT ID FROM Students WHERE ID = @pID";
				MySqlDataAdapter adapter = new MySqlDataAdapter(sSqlQuery, conn);
				using (MySqlCommand cmd = new MySqlCommand(sSqlQuery, conn))
				{
					cmd.Parameters.AddWithValue("@pID", sID);
					adapter.SelectCommand = cmd;
					adapter.Fill(ds);
				}
				sSqlQuery = "SELECT ID FROM CollegeStudents WHERE ID = @pID";
				using (MySqlCommand cmd = new MySqlCommand(sSqlQuery, conn))
				{
					cmd.Parameters.AddWithValue("@pID", sID);
					adapter.SelectCommand = cmd;
					adapter.Fill(ds);
				}
				if (ds.Tables[0].Rows.Count > 0)
				{
					return true;
				}
				return false;
			}
		}

		public static MySqlConnection DbConn()
		{
			string _sConnection = "server=127.0.0.1;uid=Liz;pwd=Liz;database=StudentsManagement";
			MySqlConnection conn = new MySqlConnection(_sConnection);
			conn.Open();
			return conn;
		}
	}
}