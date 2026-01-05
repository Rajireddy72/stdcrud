using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentCRUD
{
    public partial class StudentCrudOperation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            GetAllStd();
        }
        string cs = "Data Source=LENOVO\\SQLEXPRESS;Initial Catalog=SqlServerDb;Integrated Security=True;";
        protected void btnSave_Click(object sender, EventArgs e)
        {
           
            string gender = "";
            if (radiomale.Checked)
                gender = "Male";
            else if (radiofemale.Checked)
                gender = "Female";
           
            
            SqlConnection con = new SqlConnection(cs);
            SqlCommand cmd = new SqlCommand("insert into Std values(@sname,@sage,@semail,@sphno,@sgender,@sloc)", con);
            cmd.Parameters.AddWithValue("@sname", txtsname.Text);
            cmd.Parameters.AddWithValue("@sage", int.Parse(txtsage.Text));
            cmd.Parameters.AddWithValue("@semail", txtsemail.Text);
            cmd.Parameters.AddWithValue("@sphno", int.Parse(txtsphno.Text));
            cmd.Parameters.AddWithValue("@sgender", gender);
            cmd.Parameters.AddWithValue("@sloc", ddlSLocation.SelectedValue);
            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();
            if (i > 0) { 
                LblMsg.Text = "Record is inserted Succesfully..";
                ClearAllFields();
                GetAllStd();
            }
            else
                LblMsg.Text = "Record is not inserted..";
        }
        public void ClearAllFields()
        {
            txtsname.Text = "";
            txtsage.Text = "";
            txtsemail.Text = "";
            txtsphno.Text = "";
            radiomale.Checked = false;
            radiofemale.Checked = false;
            ddlSLocation.SelectedIndex = 0;
        }

        public void GetAllStd()
        {
            SqlConnection con = new SqlConnection(cs);
            SqlCommand cmd = new SqlCommand("select * from Std", con);
            con.Open();
            SqlDataReader dr=cmd.ExecuteReader();
            GridViewStd.DataSource = dr;
            GridViewStd.DataBind();
            con.Close();

        }

        protected void GridViewStd_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int stdid = Convert.ToInt32(GridViewStd.DataKeys[e.RowIndex].Value);
            SqlConnection con = new SqlConnection(cs);
            SqlCommand cmd = new SqlCommand("delete from Std where StdId=@sid", con);
            cmd.Parameters.AddWithValue("@sid", stdid);
            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();
            if (i > 0)
            {
                LblMsg.Text = "Record is Deleted Succesfully..";
                ClearAllFields();
                GetAllStd();
            }
            else
                LblMsg.Text = "Record is not Deleted..";

        }

        protected void GridViewStd_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            //e.Cancel = true;
            
        }
    }
}