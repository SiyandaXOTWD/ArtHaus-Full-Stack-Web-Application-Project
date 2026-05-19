using System;
using ArtHaus_Website.ServiceReference1;

namespace ArtHaus_Website
{
    public partial class editProfile : System.Web.UI.Page
    {
        Service1Client client = new Service1Client();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserId"] != null)
                {
                    int userId = Convert.ToInt32(Session["UserId"]);
                    var user = client.GetUserById(userId);

                    if (user != null)
                    {
                        txtFirstName.Text = user.firstName;
                        txtLastName.Text = user.lastName;
                        txtPhone.Text = user.PhoneNumber;
                    }
                }
                else
                {
                    Response.Redirect("login.aspx");
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            bool result = client.EditProfile(
                userId,
                txtFirstName.Text.Trim(),
                txtLastName.Text.Trim(),
                string.IsNullOrEmpty(txtPassword.Text) ? null : txtPassword.Text,
                txtPhone.Text.Trim()
            );

            lblMessage.Text = result ? "Profile updated successfully!" : "Error updating profile.";
            lblMessage.CssClass = result ? "text-success" : "text-danger";
        }
    }
}
