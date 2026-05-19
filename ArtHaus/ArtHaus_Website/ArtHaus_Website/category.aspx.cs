using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using ArtHaus_Website.ServiceReference1;

namespace ArtHaus_Website
{
    public partial class Category : System.Web.UI.Page
    {
        Service1Client sc = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            string sortOrder = Request.Form["sortOrder"];
            if (!IsPostBack)
            {
                BindArtworks("Random"); // Default random sort
            }
            else if (!string.IsNullOrEmpty(sortOrder))
            {
                BindArtworks(sortOrder);
            }
        }

        // sorting filter
        private void BindArtworks(string sortOrder)
        {
            List<Artwork> arts = sc.GetArtworks().ToList();

            if (arts == null) arts = new List<Artwork>();

            // Get fixed price listings
            List<Listing> fixedListings = sc.GetFixedPriceListings()?.ToList() ?? new List<Listing>();
            List<Listing> auctionListings = sc.GetAuctionListings()?.ToList() ?? new List<Listing>();

            Dictionary<int, decimal> artworkPrices = new Dictionary<int, decimal>();

            // Process fixed listings
            foreach (var listing in fixedListings)
            {
                if (listing.ArtworkId > 0)
                {
                    if (!artworkPrices.ContainsKey(listing.ArtworkId))
                        artworkPrices[listing.ArtworkId] = listing.Price;
                    else
                        artworkPrices[listing.ArtworkId] = Math.Min(artworkPrices[listing.ArtworkId], listing.Price);
                }
            }

            // Process auction listings
            foreach (var listing in auctionListings)
            {
                if (listing.ArtworkId > 0)
                {
                    decimal price = Convert.ToDecimal(listing.CurrentBid) > 0 ? Convert.ToDecimal(listing.CurrentBid) : listing.Price;
                    if (!artworkPrices.ContainsKey(listing.ArtworkId))
                        artworkPrices[listing.ArtworkId] = price;
                    else
                        artworkPrices[listing.ArtworkId] = Math.Min(artworkPrices[listing.ArtworkId], price);
                }
            }

            // Now, create a list of artworks with price
            var artworksWithPrice = arts.Select(art => new
            {
                Artwork = art,
                Price = artworkPrices.ContainsKey(art.Id) ? artworkPrices[art.Id] : 0
            }).ToList();

            // Now sort
            switch (sortOrder)
            {
                case "Random":
                    artworksWithPrice = artworksWithPrice.OrderBy(a => Guid.NewGuid()).ToList();
                    break;
                case "TitleAsc":
                    artworksWithPrice = artworksWithPrice.OrderBy(a => a.Artwork.Title).ToList();
                    break;
                case "TitleDesc":
                    artworksWithPrice = artworksWithPrice.OrderByDescending(a => a.Artwork.Title).ToList();
                    break;
                case "PriceAsc":
                    artworksWithPrice = artworksWithPrice.OrderBy(a => a.Price).ToList();
                    break;
                case "PriceDesc":
                    artworksWithPrice = artworksWithPrice.OrderByDescending(a => a.Price).ToList();
                    break;
                default:
                    artworksWithPrice = artworksWithPrice.OrderBy(a => Guid.NewGuid()).ToList();
                    break;
            }

            // Now build the HTML
            StringBuilder sb = new StringBuilder();
            string userType = Convert.ToString(Session["Type"]);

            foreach (var ar in artworksWithPrice)
            {
                sb.Append("<div class=\"col-lg-3 col-md-6\">");
                sb.Append("<div class=\"single-product\">");
                sb.Append("<img class=\"img-fluid\" src=\"" + ar.Artwork.ImageURL + "\" alt=\"NotAvailable\">");
                sb.Append("<div class=\"product-details\">");
                sb.Append("<h6>" + ar.Artwork.Title + "</h6>");
                sb.Append("<div class=\"price\">");
                sb.Append("<h6>R" + ar.Price + "</h6>");
                sb.Append("</div>");
                sb.Append("<div class=\"prd-bottom\">");


                if (userType.ToUpper().Equals("MANAGER"))
                {
                    sb.Append("<a href=\"deleteProduct.aspx?ArtworkId=" + ar.Artwork.Id + "\" class=\"social-info\">");
                    sb.Append("<span class=\"ti-trash\"></span>");
                    sb.Append("<p class=\"hover-text\">Delete</p>");
                    sb.Append("</a>");
                }
                else
                {
                    sb.Append("<a href=\"single-product.aspx?action=add&id=" + ar.Artwork.Id + "\" class=\"social-info\">");
                    sb.Append("<span class=\"ti-bag\"></span>");
                    sb.Append("<p class=\"hover-text\">Add to bag</p>");
                    sb.Append("</a>");
                }

                // Always show these
                sb.Append("<a href=\"single-product.aspx?id=" + ar.Artwork.Id + "\" class=\"social-info\">");
                sb.Append("<span class=\"lnr lnr-move\"></span>");
                sb.Append("<p class=\"hover-text\">View Item</p>");
                sb.Append("</a>");

                sb.Append("<a href=\"single-artist.aspx\" class=\"social-info\">");
                sb.Append("<span class=\"lnr lnr-heart\"></span>");
                sb.Append("<p class=\"hover-text\">Artist</p>");
                sb.Append("</a>");

                sb.Append("<a href=\"auctions.aspx\" class=\"social-info\">");
                sb.Append("<span class=\"lnr lnr-sync\"></span>");
                sb.Append("<p class=\"hover-text\">Auction</p>");
                sb.Append("</a>");

                sb.Append("</div>");
                sb.Append("</div>");
                sb.Append("</div>");
                sb.Append("</div>");
            }
            ourProduct.InnerHtml = sb.ToString();
        }
    }
}
