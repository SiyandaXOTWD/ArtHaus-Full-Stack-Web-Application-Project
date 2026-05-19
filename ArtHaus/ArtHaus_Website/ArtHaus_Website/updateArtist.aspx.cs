using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ArtHaus_Website.ServiceReference1;

namespace ArtHaus_Website
{
    public partial class updateArtist : System.Web.UI.Page
    {
        Service1Client sc = new Service1Client();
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

            // Check if user is logged in and is an artist
            if (Session["UserID"] == null || Session["Type"] == null || Session["Type"].ToString().ToUpper() != "ARTIST")
            {
                Response.Redirect("login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                // Load current artist data
                int artistId = Convert.ToInt32(Session["UserID"]);
                var artist = sc.GetArtistByUserId(artistId);
                var user = sc.GetUserById(artistId);

                if (artist != null && user != null)
                {
                    txtName.Value = user.firstName;
                    txtSurname.Value = user.lastName;
                    txtEmail.Value = user.Email;
                    txtPhone.Value = user.PhoneNumber;
                    txtBio.Value = artist.Bio;
                    txtSocials.Value = artist.Socials;
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int artistId = Convert.ToInt32(Session["UserID"]);
                string fName = txtName.Value;
                string lName = txtSurname.Value;
                string password = txtPassword.Value;
                string num = txtPhone.Value;
                string bio = txtBio.Value;
                string socials = txtSocials.Value;

                // Use the correct service method
                bool usrUpdated = sc.EditProfile(artistId, fName, lName, password, num);
                bool artistUpdated = sc.UpdateArtist(artistId, bio, socials);

                if (usrUpdated && artistUpdated)
                {
                    lblMessage.Text = "Artist profile updated successfully";
                    lblMessage.CssClass = "text-success";
                }
                else
                {
                    lblMessage.Text = "Error updating artist profile.";
                    lblMessage.CssClass = "text-danger";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "An error occurred: " + ex.Message;
                lblMessage.CssClass = "text-danger";
            }
        }
    }
}