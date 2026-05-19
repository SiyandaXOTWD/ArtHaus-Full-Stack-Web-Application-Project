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
    public partial class admin_listings : System.Web.UI.Page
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
                LoadPendingListings();
            }
        }

        private void LoadPendingListings()
        {
            try
            {
                List<Listing> pendingListings = client.GetPendingListings().ToList();
                if (pendingListings != null && pendingListings.Count > 0)
                {
                    noListings.Visible = false;

                    StringBuilder html = new StringBuilder();
                    foreach (var listing in pendingListings)
                    {
                        var artwork = client.GetArtById(listing.ArtworkId);
                        var artist = client.GetUserById(artwork.ArtistId);

                        html.Append("<div class='listing-card' style='border:1px solid #ddd; padding:15px; margin-bottom:20px;'>");
                        html.Append("<div class='row'>");
                        html.Append("<div class='col-md-2'>");
                        html.Append($"<img src='{artwork.ImageURL}' alt='{artwork.Title}' style='max-width:100px; max-height:100px;' />");
                        html.Append("</div>");
                        html.Append("<div class='col-md-6'>");
                        html.Append($"<h3>{artwork.Title}</h3>");
                        html.Append($"<p><strong>Artist:</strong> {artist.firstName} {artist.lastName}</p>");
                        html.Append($"<p><strong>Type:</strong> {(listing.IsOriginal ? "Original" : "Replica")}</p>");
                        html.Append($"<p><strong>Price:</strong> R{listing.Price.ToString("F2")}</p>");
                        html.Append($"<p><strong>Quantity:</strong> {listing.Quantity}</p>");
                        html.Append($"<p><strong>Description:</strong> {artwork.Desciption}</p>");
                        html.Append($"<p><strong>Category:</strong> {artwork.Category}</p>");
                        html.Append("<span class='badge badge-warning'>Pending Review</span>");
                        html.Append("</div>");
                        html.Append("<div class='col-md-4 text-right'>");
                        html.Append($"<a href='admin-listings.aspx?approve={listing.Id}' class='genric-btn success'>Approve</a> ");
                        html.Append($"<a href='admin-listings.aspx?reject={listing.Id}' class='genric-btn danger'>Reject</a> ");
                        html.Append("</div>");
                        html.Append("</div>");
                        html.Append("</div>");
                    }

                    listingsList.InnerHtml = html.ToString();
                }
                else
                {
                    noListings.Visible = true;
                    listingsList.InnerHtml = "";
                }
            }
            catch (Exception ex)
            {
                noListings.Visible = true;
                listingsList.InnerHtml = "";
                ex.GetBaseException();
            }

            // Handle approve/reject actions
            if (Request.QueryString["approve"] != null)
            {
                int listingId = Convert.ToInt32(Request.QueryString["approve"]);
                bool success = client.ApproveListing(listingId);
                if (success)
                {
                    Response.Redirect("admin-listings.aspx?message=Listing approved successfully");
                }
                else
                {
                    Response.Redirect("admin-listings.aspx?error=Failed to approve listing");
                }
            }

            if (Request.QueryString["reject"] != null)
            {
                int listingId = Convert.ToInt32(Request.QueryString["reject"]);
                bool success = client.RejectListing(listingId);
                if (success)
                {
                    Response.Redirect("admin-listings.aspx?message=Listing rejected");
                }
                else
                {
                    Response.Redirect("admin-listings.aspx?error=Failed to reject listing");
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