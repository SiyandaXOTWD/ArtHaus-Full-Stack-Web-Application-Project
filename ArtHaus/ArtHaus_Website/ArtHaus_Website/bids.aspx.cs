using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ArtHaus_Website.ServiceReference1;

namespace ArtHaus_Website
{
    public partial class bids : System.Web.UI.Page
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

            if (!IsPostBack)
            {
                if (Request.QueryString["ListingId"] != null)
                {
                    int listingId = Convert.ToInt32(Request.QueryString["ListingId"]);
                    LoadBidDetails(listingId);
                }
                else
                {
                    Response.Redirect("index.aspx");
                }
            }
        }

        private void LoadBidDetails(int listingId)
        {
            try
            {
                //get listing and check if its not null and is not replica
                var listing = client.GetListingById(listingId);
                if (listing == null || !listing.IsOriginal)
                {
                    Response.Redirect("index.aspx");
                    return;
                }

                var artwork = client.GetArtById(listing.ArtworkId);
                if (artwork != null)
                {
                    // Display artwork details
                    imgArtwork.ImageUrl = artwork.ImageURL;
                    lblArtworkTitle.Text = artwork.Title;
                    lblArtworkDescription.Text = artwork.Desciption;

                    // Display auction information
                    lblCurrentBid.Text = "R" + (listing.CurrentBid > 0 ? Convert.ToDecimal(listing.CurrentBid).ToString("F2") : listing.Price.ToString("F2"));
                    lblEndDate.Text = listing.AuctionEndDate.HasValue ?
                        listing.AuctionEndDate.Value.ToString("dd MMMM yyyy HH:mm") : "N/A";
                }

                // Load bids
                List<Bid> bids = client.GetBidsForListing(listingId).ToList();
                if (bids != null && bids.Count > 0)
                {
                    // Create a list with bidder names
                    var bidList = new List<BidDisplay>();
                    foreach (var bid in bids.OrderByDescending(b => b.BidAmount))
                    {
                        var user = client.GetUserById(bid.UserId);
                        bidList.Add(new BidDisplay
                        {
                            BidderName = user != null ? $"{user.firstName} {user.lastName}" : "Unknown Bidder",
                            BidAmount = bid.BidAmount,
                            BidTime = bid.BidTime
                        });
                    }

                    gvBids.DataSource = bidList;
                    lblTotalBids.Text = bids.Count.ToString();
                }
                else
                {
                    lblTotalBids.Text = "0";
                }

                gvBids.DataBind();
            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                Response.Redirect("index.aspx");
            }
        }

        protected void btnBackToAuction_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["ListingId"] != null)
            {
                Response.Redirect($"auction.aspx?ListingId={Request.QueryString["ListingId"]}");
            }
            else
            {
                Response.Redirect("index.aspx");
            }
        }
    }

    // Helper class for displaying bids with bidder names
    public class BidDisplay
    {
        public string BidderName { get; set; }
        public decimal BidAmount { get; set; }
        public DateTime BidTime { get; set; }
    }
}