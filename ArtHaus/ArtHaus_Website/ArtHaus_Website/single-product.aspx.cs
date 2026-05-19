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
    public partial class single_product : System.Web.UI.Page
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

            if (Request.QueryString["ArtworkId"] != null)
            {
                string dis = "";
                int aId = Convert.ToInt32(Request.QueryString["ArtworkId"].ToString());
                var art = client.GetArtById(aId);
                dynamic listing = client.GetListingsByArtwork(aId);

                foreach (Listing l in listing)
                {
                    if (art != null)
                    {
                        dis += "<img src=\"" + art.ImageURL + "\" alt=\"\" width=\"550\" height=\"550\">";
                        lblTitle.Text = art.Title;
                        lblDesc.Text = art.Desciption;
                        lblPrice.Text = Convert.ToString(l.Price);
                        litCategory.Text = art.Category;
                        litInStock.Text = l.IsSold ? " Out Of Stock " : " In Stock";
                    }
                }
                imgArt.InnerHtml = dis;

                var artist = client.GetArtistByUserId(Convert.ToInt32(art.ArtistId));
                var artistUser = client.GetUserById(Convert.ToInt32(art.ArtistId));
                afirstName.InnerText = artistUser.firstName;
                alastName.InnerText = artistUser.lastName;
                aEmail.InnerText = artistUser.Email;
                aBio.InnerText = artist.Bio;
                aSocials.InnerText = artist.Socials;
                more.InnerHtml = $"<a href=\"single-artist.aspx?ArtistId={art.ArtistId}\">More About Artist</a>";

                if (artist.IsVerified)
                {
                    aVerified.InnerText = "Yes";
                }
                else
                {
                    aVerified.InnerText = "No";
                };

                // Populate artwork listings tab
                var listings = client.GetListingsByArtwork(aId);
                StringBuilder listingsHtml = new StringBuilder();

                if (listings != null && listings.Length > 0)
                {
                    foreach (Listing listItem in listings)
                    {
                        listingsHtml.Append("<div class='listing-item mb-4'>");
                        listingsHtml.Append($"<h5>Listing Type: {(listItem.IsOriginal ? "Original (Auction)" : "Replica (Fixed Price)")}</h5>");
                        listingsHtml.Append($"<p>Price: R{listItem.Price.ToString("F2")}</p>");
                        listingsHtml.Append($"<p>Status: {listItem.Status}</p>");

                        if (!listItem.IsOriginal) // Only show add to cart for replicas
                        {
                            listingsHtml.Append($"<a href='?ArtworkId={aId}&action=add&ListingId={listItem.Id}' class='btn btn-primary'>Add to Cart</a>");
                        }
                        else
                        {
                            listingsHtml.Append($"<a href='auction.aspx?ListingId={listItem.Id}' class='btn btn-primary'>View Auction</a>");
                        }

                        listingsHtml.Append("</div><hr>");
                    }
                }
                else
                {
                    listingsHtml.Append("<p>No listings available for this artwork.</p>");
                }

                artworkListings.InnerHtml = listingsHtml.ToString();

                // Check if we need to add to cart directly
                if (Request.QueryString["action"] == "add")
                {
                    btnAddCart_Click(null, null);
                }
            }
            else
            {
                Response.Redirect("index.aspx");
            }
        }

        protected void btnAddCart_Click(object sender, EventArgs e)
        {
            if (Session["UserID"] != null)
            {
                int userId = int.Parse(Session["UserID"].ToString());
                int artworkId = Convert.ToInt32(Request.QueryString["ArtworkId"]);
                int quantity = Convert.ToInt32(idQty.Value);

                // Get listing ID from query string or get the first available listing
                int listingId;
                if (Request.QueryString["ListingId"] != null)
                {
                    listingId = Convert.ToInt32(Request.QueryString["ListingId"]);
                }
                else
                {
                    var listings = client.GetListingsByArtwork(artworkId);
                    if (listings != null && listings.Length > 0)
                    {
                        // Get the first fixed price listing
                        var fixedPriceListing = listings.FirstOrDefault(l => !l.IsOriginal);
                        if (fixedPriceListing != null)
                        {
                            listingId = fixedPriceListing.Id;
                        }
                        else
                        {
                            // No fixed price listings available
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('No available fixed price listings for this artwork.');", true);
                            return;
                        }
                    }
                    else
                    {
                        // No listings available
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('No available listings for this artwork.');", true);
                        return;
                    }
                }

                var cart = client.getCart(userId);
                if (cart == null)
                {
                    bool create = client.CreateCart(userId);
                    if (create)
                    {
                        cart = client.getCart(userId);
                    }
                }

                if (cart != null)
                {
                    // Check if item already exists in cart
                    var existingItem = client.getCartItem(listingId);
                    if (existingItem != null)
                    {
                        int newQuantity = existingItem.Quantity + quantity;
                        client.QuantityUpdate(listingId, newQuantity);
                    }
                    else
                    {
                        client.addCartItem(cart.CartId, listingId, quantity);
                    }

                    // Update session cart
                    List<CartItem> cartItems;
                    if (Session["CartList"] == null)
                    {
                        cartItems = new List<CartItem>();
                    }
                    else
                    {
                        cartItems = (List<CartItem>)Session["CartList"];
                    }

                    var localItem = cartItems.FirstOrDefault(i => i.ListingId == listingId);
                    if (localItem != null)
                    {
                        localItem.Quantity += quantity;
                    }
                    else
                    {
                        cartItems.Add(new CartItem
                        {
                            CartId = cart.CartId,
                            ListingId = listingId,
                            Quantity = quantity
                        });
                    }

                    Session["CartList"] = cartItems;

                    // Update cart count in session
                    Session["CartItemCount"] = cartItems.Sum(item => item.Quantity);

                    Response.Redirect("cart.aspx");
                }
            }
            else
            {
                Response.Redirect("login.aspx?returnUrl=" + Server.UrlEncode(Request.Url.ToString()));
            }
        }
    }
}