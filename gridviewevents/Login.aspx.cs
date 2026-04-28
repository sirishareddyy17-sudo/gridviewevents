using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace gridviewevents
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;


            if (!IsPostBack)
                BindGridData();

        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
    "Data Source=ANSHUCHOTU\\SQLEXPRESS;Initial Catalog=LoginDB;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand(
    "INSERT INTO login VALUES('" + txtUsername.Text + "','" + txtPassword.Text + "')", con);
            cmd.ExecuteNonQuery();
            Response.Write("login details submitted successfully");
            con.Close();
            BindGridData();
        }
        

        protected void grdData_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdData.PageIndex= e.NewPageIndex;
            BindGridData();

        }

        protected void grdData_RowEditing(object sender, GridViewEditEventArgs e)
        {
            grdData.EditIndex= e.NewEditIndex;
            BindGridData();

        }

        protected void grdData_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            grdData.EditIndex = -1;
            BindGridData();

        }

        protected void grdData_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            SqlConnection con = new SqlConnection(
    @"Data Source=ANSHUCHOTU\SQLEXPRESS;Initial Catalog=LoginDB;Integrated Security=True"
);
            con.Open();
            GridViewRow grd = grdData.Rows[e.RowIndex];
            int UID = Convert.ToInt32(grdData.DataKeys[e.RowIndex].Value);
            string Username=((TextBox)grd.FindControl("txtUsername")).Text;
            string Password = ((TextBox)grd.FindControl("txtPassword")).Text;
            SqlCommand cmd = new SqlCommand("update login set Username=@username," + "Password=@password where UID=@id", con);
            cmd.Parameters.AddWithValue("@username", Username);
            cmd.Parameters.AddWithValue("@password", Password);
            cmd.Parameters.AddWithValue("@id", UID);
            cmd.ExecuteNonQuery();
            con.Close();
            BindGridData();

        }

        protected void grdData_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            SqlConnection con = new SqlConnection(
    @"Data Source=ANSHUCHOTU\SQLEXPRESS;Initial Catalog=LoginDB;Integrated Security=True"
);
            con.Open();
            GridViewRow grd = grdData.Rows[e.RowIndex];
            int UID = Convert.ToInt32(grdData.DataKeys[e.RowIndex].Value);
            

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM login WHERE UID=@id",
                con
            );

            cmd.Parameters.AddWithValue("@id", UID);

            cmd.ExecuteNonQuery();
            con.Close();
            BindGridData();

        }

        private void BindGridData()
        {
            SqlConnection con = new SqlConnection(
                "Data Source=ANSHUCHOTU\\SQLEXPRESS;Initial Catalog=LoginDB;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("select * from login", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            grdData.DataSource = ds;
            grdData.DataBind();
        }



        protected void btnSearch_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
    "Data Source=ANSHUCHOTU\\SQLEXPRESS;Initial Catalog=LoginDB;Integrated Security=True");
            SqlCommand cmd = new SqlCommand(
    "SELECT * FROM login WHERE Username LIKE '%" + txtSearch.Text + "%'",
    con
);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            grdData.DataSource = ds;
            grdData.DataBind();
        }
    }
}