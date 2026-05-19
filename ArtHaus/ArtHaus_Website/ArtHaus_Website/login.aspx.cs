using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ArtHaus_Website.ServiceReference1;
using HashPass;

namespace ArtHaus_Website
{
    public partial class login : System.Web.UI.Page
    {
        Service1Client client = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            var master = Master as Main;
            string type = Convert.ToString(Session["Type"]);
            if (type.ToUpper().Equals("CUSTOMER"))
            {
                master.getLoginID.Visible = false;
                master.getRegisterID.Visible = false;
                master.getProductsID.Visible = false;
                master.getArtistID.Visible = false;
                master.getArtworkID.Visible = false;


            }else if (type.ToUpper().Equals("ARTIST"))
            {

                master.getLoginID.Visible = false;
                master.getRegisterID.Visible = false;
                master.getProductsID.Visible = true;
                master.getArtistID.Visible = false;
                master.getArtworkID.Visible = false;

            }
            else if (type.ToUpper().Equals("MANAGER"))
            {
                master.getLoginID.Visible = false;
                master.getRegisterID.Visible = false;
                master.getProductsID.Visible = true;
                master.getArtistID.Visible = true;
                master.getArtworkID.Visible = true;
            }
            else
            {
                master.getLoginID.Visible = true;
                master.getRegisterID.Visible = true;
                master.getProductsID.Visible = false;
                master.getArtistID.Visible = false;
                master.getArtworkID.Visible = false;
            }
        }

        protected void btnlogin_Click(object sender, EventArgs e)
        {
            var user = client.Login(txtEmail.Value, txtPassword.Value);
            if (user == null)
            {
                // user does not exist
                lblResponse.ForeColor = System.Drawing.Color.Red;
                lblResponse.Text = "Account does not exist!";
            }
            else
            {
                // user exist
                lblResponse.ForeColor = System.Drawing.Color.Green;
                lblResponse.Text = "Welcome Valued " + Convert.ToString(user.Type);
                Session["UserID"] = user.Id;
                Session["Type"] = user.Type;
                Response.Redirect("index.aspx");
            }

        }
    }
}