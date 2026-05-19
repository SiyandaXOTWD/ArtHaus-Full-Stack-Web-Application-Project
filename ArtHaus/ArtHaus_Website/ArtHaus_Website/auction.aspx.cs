using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ArtHaus_Website.ServiceReference1;

namespace ArtHaus_Website
{
    public partial class auction : System.Web.UI.Page
    {
        Service1Client client = new Service1Client();
        private int listingId;
        private int userId;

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

            if (!IsPostBack)
            {
                if (Request.QueryString["ListingId"] != null)
                {
                    listingId = Convert.ToInt32(Request.QueryString["ListingId"]);
                    LoadAuctionDetails(listingId);
                }
                else
                {
                    Response.Redirect("index.aspx");
                }
            }

            // Check if user is logged in for bidding
            if (Session["UserID"] != null)
            {
                userId = Convert.ToInt32(Session["UserID"]);
            }
            else
            {
                bidSection.Visible = false;
                lblMessage.Text = "Please login to place a bid.";
                lblMessage.ForeColor = System.Drawing.Color.Blue;
            }
        }

        private void LoadAuctionDetails(int listingId)
        {
            try
            {
                Listing listing = client.GetListingById(listingId);
                if (listing == null || !listing.IsOriginal || listing.IsSold || listing.AuctionEndDate < DateTime.Now)
                {
                    lblMessage.Text = "This auction is no longer available.";
                    bidSection.Visible = false;
                    return;
                }

                var artwork = client.GetArtById(listing.ArtworkId);
                if (artwork != null)
                {
                    // Display artwork details
                    lblName.Text = artwork.Title;
                    lblDescription.Text = artwork.Desciption;
                    lblCategory.Text = artwork.Category;
                    imgArtwork.ImageUrl = artwork.ImageURL;

                    // Display auction details
                    lblCurrentBid.Text = "Current Bid: R" + (listing.CurrentBid > 0 ? Convert.ToDecimal(listing.CurrentBid).ToString("F2") : listing.Price.ToString("F2"));
                    lblEndDate.Text = listing.AuctionEndDate.Value.ToString("dd MMMM yyyy HH:mm");

                    // Set view bids link
                    lnkViewBids.NavigateUrl = "bids.aspx?ListingId=" + listingId;

                    // Check if auction has ended
                    if (listing.AuctionEndDate < DateTime.Now)
                    {
                        bidSection.Visible = false;
                        lblMessage.Text = "This auction has ended.";
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading auction details: " + ex.Message;
            }
        }

        protected void btnPlaceBid_Click(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            if (Request.QueryString["ListingId"] == null)
            {
                lblMessage.Text = "Invalid auction.";
                return;
            }

            listingId = Convert.ToInt32(Request.QueryString["ListingId"]);
            userId = Convert.ToInt32(Session["UserID"]);

            decimal newBid;
            if (decimal.TryParse(txtBidAmount.Text, out newBid))
            {
                try
                {
                    bool success = client.PlaceBid(listingId, userId, newBid);

                    if (success)
                    {
                        lblMessage.Text = "✅ Your bid has been placed!";
                        lblMessage.ForeColor = System.Drawing.Color.Green;

                        // Refresh current bid display
                        var updatedListing = client.GetListingById(listingId);
                        lblCurrentBid.Text = "Current Bid: R" + (updatedListing.CurrentBid > 0 ? Convert.ToDecimal(updatedListing.CurrentBid).ToString("F2") : updatedListing.Price.ToString("F2"));

                        // Clear bid amount
                        txtBidAmount.Text = "";
                    }
                    else
                    {
                        lblMessage.Text = "⚠️ Failed to place bid. Ensure it is higher than the current bid.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error placing bid: " + ex.Message;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                lblMessage.Text = "❌ Please enter a valid bid amount.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}