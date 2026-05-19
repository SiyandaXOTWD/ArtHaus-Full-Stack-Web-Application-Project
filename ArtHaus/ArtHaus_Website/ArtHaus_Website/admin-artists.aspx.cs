using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ArtHaus_Website.ServiceReference1;

namespace ArtHaus_Website
{
    public partial class admin_artists : System.Web.UI.Page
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

            // Check if user is manager/admin
            if (Session["Type"] == null || Session["Type"].ToString().ToUpper() != "MANAGER")
            {
                Response.Redirect("login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadUnverifiedArtists();
            }
        }

        private void LoadUnverifiedArtists()
        {
            try
            {
                List<UnverifiedArtist> unverifiedArtists = client.GetUnverifiedArtists().ToList();
                if (unverifiedArtists != null && unverifiedArtists.Count > 0)
                {
                    noArtists.Visible = false;

                    StringBuilder html = new StringBuilder();
                    foreach (var artist in unverifiedArtists)
                    {
                        html.Append("<div class='artist-card' style='border:1px solid #ddd; padding:15px; margin-bottom:20px;'>");
                        html.Append("<div class='row'>");
                        html.Append("<div class='col-md-8'>");
                        html.Append($"<h3>{artist.FirstName} {artist.LastName}</h3>");
                        html.Append($"<p><strong>Email:</strong> {artist.Email}</p>");
                        html.Append($"<p><strong>Phone:</strong> {artist.PhoneNumber}</p>");
                        html.Append($"<p><strong>Bio:</strong> {artist.Bio}</p>");
                        html.Append($"<p><strong>Website/Socials:</strong> <a href='{artist.WebsiteUrl}' target='_blank'>{artist.WebsiteUrl}</a></p>");
                        html.Append("<span class='badge badge-warning'>Pending Approval</span>");
                        html.Append("</div>");
                        html.Append("<div class='col-md-4 text-right'>");
                        html.Append($"<a href='admin-artists.aspx?approve={artist.ArtistId}' class='genric-btn success'>Approve</a> ");
                        html.Append($"<a href='admin-artists.aspx?reject={artist.ArtistId}' class='genric-btn danger'>Reject</a> ");
                        html.Append($"<a href='artist-details.aspx?artistId={artist.ArtistId}' class='genric-btn info'>View Profile</a>");
                        html.Append("</div>");
                        html.Append("</div>");
                        html.Append("</div>");
                    }

                    artistsList.InnerHtml = html.ToString();
                }
                else
                {
                    noArtists.Visible = true;
                    artistsList.InnerHtml = "";
                }
            }
            catch (Exception ex)
            {
                noArtists.Visible = true;
                artistsList.InnerHtml = "";
                ex.GetBaseException();
            }

            // Handle approve/reject actions
            if (Request.QueryString["approve"] != null)
            {
                int artistId = Convert.ToInt32(Request.QueryString["approve"]);
                bool success = client.VerifyArtist(artistId, true);
                if (success)
                {
                    Response.Redirect("admin-artists.aspx?message=Artist approved successfully");
                }
                else
                {
                    Response.Redirect("admin-artists.aspx?error=Failed to approve artist");
                }
            }

            if (Request.QueryString["reject"] != null)
            {
                int artistId = Convert.ToInt32(Request.QueryString["reject"]);
                bool success = client.VerifyArtist(artistId, false);
                if (success)
                {
                    Response.Redirect("admin-artists.aspx?message=Artist application rejected");
                }
                else
                {
                    Response.Redirect("admin-artists.aspx?error=Failed to reject artist");
                }
            }

            // Show messages
            if (Request.QueryString["message"] != null)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showMessage",
                    $"alert('{Request.QueryString["message"]}');", true);
            }

            if (Request.QueryString["error"] != null)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showError",
                    $"alert('{Request.QueryString["error"]}');", true);
            }
        }
    }
}