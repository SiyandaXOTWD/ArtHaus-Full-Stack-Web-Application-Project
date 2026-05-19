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
    public partial class artist : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Service1Client sc = new Service1Client();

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

            if (!IsPostBack)
            {
                // Check if user is logged in
                if (Session["UserID"] == null)
                {
                    Response.Redirect("login.aspx");
                }
            };

            StringBuilder sb = new StringBuilder();

            // Use the corrected GetArtists method that returns UnverifiedArtist objects
            List<UnverifiedArtist> artists = sc.GetArtists().ToList();

            if (artists != null && artists.Count > 0)
            {
                foreach (var artist in artists)
                {
                    sb.Append("<div class=\"col-lg-4 col-md-6 mb-4\">");
                    sb.Append("<div class=\"artist-card\" style='border-radius:15px; overflow:hidden; box-shadow:0 5px 15px rgba(0,0,0,0.1); transition:transform 0.3s ease;'>");
                    sb.Append("<div style='height:250px; overflow:hidden;'>");
                    sb.Append("<img class=\"img-fluid\" src=\"img/artists/default-artist.jpg\" alt=\"" + artist.FirstName + " " + artist.LastName + "\" style='width:100%; height:100%; object-fit:cover;'>");
                    sb.Append("</div>");
                    sb.Append("<div class=\"p-4\">");
                    sb.Append("<h5 class=\"mb-2\">" + artist.FirstName + " " + artist.LastName + "</h5>");
                    sb.Append("<p class=\"text-muted mb-3\" style='font-size:0.9rem;'>" + (string.IsNullOrEmpty(artist.Bio) ? "No bio available" : TruncateText(artist.Bio, 100)) + "</p>");
                    sb.Append("<a href='single-artist.aspx?artistId=" + artist.ArtistId + "' class='btn btn-primary btn-sm'>View Profile</a>");
                    sb.Append("</div>");
                    sb.Append("</div>");
                    sb.Append("</div>");
                }
            }
            else
            {
                sb.Append("<div class='col-12 text-center'><p>No verified artists found.</p></div>");
            }

            ourArtists.InnerHtml = sb.ToString();
        }

        private string TruncateText(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
                return text;

            return text.Substring(0, maxLength) + "...";
        }
    }
}