using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ArtHaus_Website.ServiceReference1;

namespace ArtHaus_Website
{
    public partial class addArtist : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is logged in 
            if (Session["UserID"] == null || Session["Type"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }
        }

        protected void btnAddArtist_Click(object sender, EventArgs e)
        {
            Service1Client sc = new Service1Client();

            // Get current user ID
            int userId = Convert.ToInt32(Session["UserID"]);
            string bio = txtBio.Value;
            string socials = txtSocials.Value;

            // Use the correct service method - ApplyToBecomeArtist
            bool added = sc.ApplyToBecomeArtist(userId, bio, socials);

            if (added)
            {
                Response.Write("<script>alert('Artist application submitted successfully! Awaiting admin approval.');</script>");
            }
            else
            {
                Response.Write("<script>alert('Error submitting artist application. You may have already applied.');</script>");
            }
        }
    }
}