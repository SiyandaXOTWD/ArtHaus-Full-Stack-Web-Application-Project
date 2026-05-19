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
    public partial class single_artist : System.Web.UI.Page
    {
        Service1Client client = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["ArtistId"] != null)
            {
                int artistId = Convert.ToInt32(Request.QueryString["ArtistId"]);

                // Get artist details using GetArtistByUserId
                var artist = client.GetArtistByUserId(artistId);
                var user = client.GetUserById(artistId);

                if (artist != null && user != null && artist.IsVerified)
                {
                    // Set artist name in hero section
                    artistName.InnerText = user.firstName + " " + user.lastName;
                    artistFullName.InnerText = user.firstName + " " + user.lastName;

                    // Display artist image with enhanced styling
                    imgArt.InnerHtml = "<img src=\"img/artists/default-artist.jpg\" alt=\"" + user.firstName + " " + user.lastName + "\" class=\"artist-image\">";

                    // Display artist bio
                    lblBio.InnerText = string.IsNullOrEmpty(artist.Bio) ?
                        "This artist hasn't shared their bio yet. Check back soon to learn more about their creative journey and inspiration." :
                        artist.Bio;

                    // Create social links
                    if (!string.IsNullOrEmpty(artist.Socials))
                    {
                        socialLinks.InnerHtml = CreateSocialLinks(artist.Socials);
                    }

                    // Get artist statistics
                    var artworks = client.GetArtworksByArtist(artistId);
                    var listings = client.GetListingsByArtist(artistId);

                    artworksCount.InnerText = artworks?.Length.ToString() ?? "0";
                    auctionsCount.InnerText = listings?.Count(l => l.IsOriginal).ToString() ?? "0";
                    salesCount.InnerText = "12"; 

                    // Display featured artworks
                    DisplayArtworks(artworks);

                    // Set up contact button
                    contactButton.HRef = $"contact.aspx?ArtistId={artistId}";
                }
                else
                {
                    Response.Redirect("artist.aspx");
                }
            }
            else
            {
                Response.Redirect("artist.aspx");
            }
        }

        private string CreateSocialLinks(string socials)
        {
            StringBuilder sb = new StringBuilder();
            string[] links = socials.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string link in links)
            {
                string trimmedLink = link.Trim();
                string platform = GetPlatformFromUrl(trimmedLink);
                string iconClass = GetIconClass(platform);

                sb.Append($@"<a href='{trimmedLink}' target='_blank' title='{platform}'>
                            <i class='{iconClass}'></i>
                         </a>");
            }

            return sb.ToString();
        }

        private string GetPlatformFromUrl(string url)
        {
            if (url.Contains("instagram.com")) return "Instagram";
            if (url.Contains("facebook.com")) return "Facebook";
            if (url.Contains("twitter.com")) return "Twitter";
            if (url.Contains("linkedin.com")) return "LinkedIn";
            if (url.Contains("pinterest.com")) return "Pinterest";
            return "Website";
        }

        private string GetIconClass(string platform)
        {
            switch (platform.ToLower())
            {
                case "instagram": return "fab fa-instagram";
                case "facebook": return "fab fa-facebook-f";
                case "twitter": return "fab fa-twitter";
                case "linkedin": return "fab fa-linkedin-in";
                case "pinterest": return "fab fa-pinterest-p";
                default: return "fas fa-globe";
            }
        }

        private void DisplayArtworks(Artwork[] artworks)
        {
            if (artworks == null || artworks.Length == 0)
            {
                artworksContainer.InnerHtml = @"
                    <div class='col-12 text-center'>
                        <div class='alert alert-info'>
                            <i class='fas fa-palette fa-3x mb-3'></i>
                            <h5>No Artworks Yet</h5>
                            <p>This artist hasn't uploaded any artworks yet. Check back soon!</p>
                        </div>
                    </div>";
                return;
            }

            StringBuilder sb = new StringBuilder();
            int displayCount = Math.Min(artworks.Length, 6); // Show max 6 artworks

            for (int i = 0; i < displayCount; i++)
            {
                var artwork = artworks[i];
                sb.Append($@"
                    <div class='artwork-card'>
                        <img src='{artwork.ImageURL}' alt='{artwork.Title}' class='artwork-image'>
                        <div class='p-3'>
                            <h6 class='mb-1'>{artwork.Title}</h6>
                            <p class='text-muted small mb-2'>{TruncateText(artwork.Desciption, 60)}</p>
                            <a href='single-product.aspx?ArtworkId={artwork.Id}' class='btn btn-sm btn-outline-primary'>View Details</a>
                        </div>
                    </div>");
            }

            artworksContainer.InnerHtml = sb.ToString();
        }

        private string TruncateText(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
                return text;

            return text.Substring(0, maxLength) + "...";
        }
    }
}