using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace LoginFormWebApp
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-804OC27\\SQLEXPRESS;Initial Catalog=asplogin;Integrated Security=True;TrustServerCertificate=True"))
            {
                con.Open();
                string loginQuery = "SELECT COUNT(*) FROM login WHERE username = @username AND password= @password";
                using (SqlCommand cmd = new SqlCommand(loginQuery, con))
                {
                    cmd.Parameters.AddWithValue("@username", TextBox1.Text);
                    cmd.Parameters.AddWithValue("@password", TextBox2.Text);
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Login success');", true);
                        // Redirect to home page or dashboard
                        Response.Redirect("AdminHome.aspx");
                    }
                    else
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Login fail, check username or password');", true);
                    }

                }
            }
        }
    }
}