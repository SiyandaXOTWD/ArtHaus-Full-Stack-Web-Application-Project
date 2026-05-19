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
    public partial class index : System.Web.UI.Page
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

            StringBuilder sb = new StringBuilder();
            string userType = Convert.ToString(Session["Type"]);
            //get the listings for the fixed price artworks(replicas)
            dynamic fixedlistings = client.GetFixedPriceListings();
            dynamic auctionlistings = client.GetAuctionListings();

            foreach (Listing flist in fixedlistings)
            {
                //use the single listing to get the related artwork
                var art = client.GetArtById(flist.ArtworkId);

                sb.Append("<div class=\"col-lg-3 col-md-6\">");
                sb.Append("<div class=\"single-product\">");
                sb.Append("<img class=\"img-fluid\" src=\"" + art.ImageURL + "\" alt=\"NotAvailable\">");
                sb.Append("<div class=\"product-details\">");
                sb.Append("<h6>" + art.Title + "</h6>");
                sb.Append("<div class=\"price\">");
                sb.Append("<h6>R" + flist.Price + "</h6>");
                sb.Append("</div>");

                sb.Append("<div class=\"prd-bottom\">");
                
                if (userType.ToUpper().Equals("MANAGER"))
                {
                    sb.Append("<a href=\"deleteProduct.aspx?ArtworkId=" + art.Id + "\" class=\"social-info\">");
                    sb.Append("<span class=\"ti-trash\"></span>");
                    sb.Append("<p class=\"hover-text\">Delete</p>");
                    sb.Append("</a>");
                }
                else
                {
                    sb.Append("<a href=\"single-product.aspx?ArtworkId=" + art.Id + "&action=add\" class=\"social-info\">");
                    sb.Append("<span class=\"ti-bag\">");
                    sb.Append("</span>");
                    sb.Append("<p class=\"hover-text\">Add to bag</p>");
                    sb.Append("</a>");

                }

                sb.Append("<a href=\"single-product.aspx?ArtworkId=" + art.Id + "\" class=\"social-info\">");
                sb.Append("<span class=\"lnr lnr-move\"></span>");
                sb.Append("<p class=\"hover-text\">View Item</p>");
                sb.Append("</a>");

                sb.Append("<a href=\"single-artist.aspx\" class=\"social-info\">");
                sb.Append("<span class=\"lnr lnr-heart\"></span>");
                sb.Append("<p class=\"hover-text\">Artist</p>");
                sb.Append("</a>");

                sb.Append("</div>");
                sb.Append("</div>");
                sb.Append("</div>");
                sb.Append("</div>");
            }
            ReplicaProducts.InnerHtml = sb.ToString();

            StringBuilder stb = new StringBuilder();
            foreach (Listing alist in auctionlistings)
            {
                //use the single listing to get the related artwork
                Artwork art = client.GetArtById(alist.ArtworkId);

                stb.Append("<div class=\"col-lg-3 col-md-6\">");
                stb.Append("<div class=\"single-product\">");
                stb.Append("<img class=\"img-fluid\" src=\"" + art.ImageURL + "\" alt=\"NotAvailable\">");
                stb.Append("<div class=\"product-details\">");
                stb.Append("<h6>" + art.Title + "</h6>");
                stb.Append("<div class=\"price\">");
                stb.Append("<h6>Starting Bid  " + alist.Price + "</h6>");
                stb.Append("</div>");
                stb.Append("<div class=\"prd-bottom\">");
                stb.Append("<a href=\"bids.aspx?ListingId=" + alist.Id + "\" class=\"social-info\">");


                stb.Append("<span class=\"ti-bag\">");
                stb.Append("</span>");
                stb.Append("<p class=\"hover-text\">View Bids</p>");
                stb.Append("</a>");
                stb.Append("<a href=\"auction.aspx?ListingId=" + alist.Id + "\" class=\"social-info\">");
                stb.Append("<span class=\"lnr lnr-move\"></span>");
                stb.Append("<p class=\"hover-text\">View Item</p>");
                stb.Append("</a>");
                stb.Append("<a href=\"single-artist.aspx\" class=\"social-info\">");
                stb.Append("<span class=\"lnr lnr-heart\"></span>");

                stb.Append("<p class=\"hover-text\">Artist</p>");
                stb.Append("</a>");
                stb.Append("</div>");
                stb.Append("</div>");
                stb.Append("</div>");
                stb.Append("</div>");
            }
            AuctionProducts.InnerHtml = stb.ToString();


        }
        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
        
        }
    }
}