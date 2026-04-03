using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace WeightingSoftware
{
	// Token: 0x0200000F RID: 15
	public class MySQL
	{
		// Token: 0x06000137 RID: 311 RVA: 0x00021129 File Offset: 0x0001F329
		public static SqlConnection getcon()
		{
			SqlConnection sqlConnection = new SqlConnection(MainForm.M_str_sqlcon);
			sqlConnection.Open();
			return sqlConnection;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0002113B File Offset: 0x0001F33B
		public void con_open()
		{
			MySQL.getcon();
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00021144 File Offset: 0x0001F344
		public void getsqlcom(string SQLstr)
		{
			try
			{
				SqlConnection sqlConnection = MySQL.getcon();
				SqlCommand sqlCommand = new SqlCommand(SQLstr, sqlConnection);
				sqlCommand.ExecuteNonQuery();
				sqlCommand.Dispose();
				sqlConnection.Close();
				sqlConnection.Dispose();
			}
			catch
			{
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0002118C File Offset: 0x0001F38C
		public async Task<DataTable> getDataSet(string SQLstr)
		{
			DataTable result;
			try
			{
				SqlConnection sqlConnection = MySQL.getcon();
				DbDataAdapter dbDataAdapter = new SqlDataAdapter(SQLstr, sqlConnection);
				DataTable dataTable = new DataTable();
				dbDataAdapter.Fill(dataTable);
				sqlConnection.Close();
				sqlConnection.Dispose();
				result = dataTable;
			}
			catch (Exception)
			{
				result = new DataTable();
			}
			return result;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x000211D4 File Offset: 0x0001F3D4
		public void WeightInfoAdd(WeightAdd bi)
		{
			string str = string.Concat(new string[]
			{
				"'",
				bi.Dt.ToString(),
				"','",
				bi.WorkName.ToString(),
				"','",
				bi.CraneName.ToString(),
				"','",
				bi.LuNumber.ToString(),
				"','",
				bi.Weight.ToString(),
				"'"
			});
			string sqlstr = "insert into HistoryRecord(投料时间,工作班次,投料车号,投入炉号,投料重量)values(" + str + " )";
			this.getsqlcom(sqlstr);
		}

		// Token: 0x0400029C RID: 668
		public static string Login_ID = "";

		// Token: 0x0400029D RID: 669
		public static string Login_Name = "";

		// Token: 0x0400029E RID: 670
		public static string Mean_SQL = "";

		// Token: 0x0400029F RID: 671
		public static string Mean_Table = "";

		// Token: 0x040002A0 RID: 672
		public static string Mean_Field = "";

		// Token: 0x040002A1 RID: 673
		public static int Login_n = 0;
	}
}
