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
    public partial class Register : System.Web.UI.Page
    {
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


            }
            else if (type.ToUpper().Equals("ARTIST"))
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

        protected void btnRegister_Click(object sender, EventArgs e)
        {

            Service1Client client = new Service1Client();
            {
                if (txtPassword.Value == txtConfirmPassword.Value)
                {
                    var pass = txtPassword.Value;
                    string userType = "";
                    if (rdCustomer.Checked)
                    {
                        userType = "Customer";
                    }

                    else if (rdArtist.Checked)
                    {
                        userType = "Artist";
                    }
                    var usr = new User()
                    {
                        firstName = txtfirstName.Value,
                        lastName = txtlastName.Value,
                        Email = txtEmail.Value,
                        Password = pass,
                        PhoneNumber = txtContact.Value,
                        Type = userType

                    };

                    bool reg = client.Register(usr);

                    if(reg==true)
                    {
                        Response.Redirect("login.aspx");
                    }
                   
                }
            }


        }
    }
}