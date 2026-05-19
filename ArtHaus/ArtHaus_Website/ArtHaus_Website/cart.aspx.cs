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
    public partial class cart : System.Web.UI.Page
    {
        Service1Client client = new Service1Client();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Set up master page navigation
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
                LoadCart();
            }
        }

        private void LoadCart()
        {
            if (Session["UserID"] != null)
            {
                int userId = int.Parse(Session["UserID"].ToString());
                var cart = client.getCart(userId);

                List<CartItem> cartItems = null;

                // Check session first
                if (Session["CartList"] != null)
                {
                    cartItems = (List<CartItem>)Session["CartList"];
                }
                else if (cart != null) // Get from database if no session
                {
                    cartItems = client.getItems(cart.CartId)
                                      .Where(i => i.Quantity > 0)
                                      .ToList();
                    Session["CartList"] = cartItems;
                }
                else
                {
                    cartItems = new List<CartItem>();
                    Session["CartList"] = cartItems;
                }

                DisplayCartItems(cartItems);
            }
            else
            {
                // User not logged in - check if we have guest cart items
                if (Session["CartList"] == null)
                {
                    ShowEmptyCart();
                }
                else
                {
                    List<CartItem> cartItems = (List<CartItem>)Session["CartList"];
                    DisplayCartItems(cartItems);
                }
            }
        }

        private void DisplayCartItems(List<CartItem> cartItems)
        {
            if (cartItems != null && cartItems.Count > 0)
            {
                decimal subtotal = 0;
                StringBuilder sb = new StringBuilder();

                foreach (var item in cartItems)
                {
                    // Get listing details instead of product
                    var listing = client.GetListingById(item.ListingId);
                    if (listing != null)
                    {
                        var artwork = client.GetArtById(listing.ArtworkId);
                        if (artwork != null)
                        {
                            decimal itemTotal = listing.Price * item.Quantity;
                            subtotal += itemTotal;

                            sb.Append("<tr>");
                            sb.Append("<td>");
                            sb.Append("<div class=\"media\">");
                            sb.Append("<div class='d-flex'>");
                            sb.Append("<img src=\"" + artwork.ImageURL + "\" alt=\"" + artwork.Title + "\" width=\"100\" />");
                            sb.Append("</div>");
                            sb.Append("<div class=\"media-body\">");
                            sb.Append("<p>" + artwork.Title + "</p>");
                            if (listing.IsOriginal)
                            {
                                sb.Append("<small class='text-warning'>(Original Artwork)</small>");
                            }
                            else
                            {
                                sb.Append("<small class='text-info'>(Replica)</small>");
                            }
                            sb.Append("</div>");
                            sb.Append("</div>");
                            sb.Append("</td>");
                            sb.Append("<td><h5>R" + listing.Price.ToString("F2") + "</h5></td>");
                            sb.Append("<td>");
                            sb.Append("<div class='product_count flex-column align-items-start'>");
                            sb.Append($"<input type='number' min='0' name='qty_{item.ListingId}' id='qty_{item.ListingId}' value='{item.Quantity}' class='input-text qty' />");
                            sb.Append("</div>");
                            sb.Append("</td>");
                            sb.Append("<td><h5 id='total_" + item.ListingId + "'>R" + itemTotal.ToString("F2") + "</h5></td>");
                            sb.Append("</tr>");
                        }
                    }
                }

                CalculateTotals(subtotal);
                cartRows.InnerHtml = sb.ToString();
                cartWrapper.Visible = true;
            }
            else
            {
                ShowEmptyCart();
            }
        }

        private void CalculateTotals(decimal subtotal)
        {
            decimal discountRate = 0.15m;
            decimal discount = 0;
            decimal shipping = 20.00m;
            decimal taxRate = 0.15m;

            // Apply discount if subtotal >= 1000
            if (subtotal >= 1000)
            {
                discount = subtotal * discountRate;
                subtotal -= discount;
                lblDiscount.Text = "Discount: R" + discount.ToString("F2");
            }
            else
            {
                lblDiscount.Text = "";
            }

            // Apply free shipping if subtotal >= 500
            if (subtotal >= 500)
            {
                shipping = 0;
                lblShip.Text = "-R20.00";
                lblShipping.Text = "Shipping: FREE";
            }
            else
            {
                lblShip.Text = "";
                lblShipping.Text = "Shipping: R" + shipping.ToString("F2");
            }

            // Calculate tax and total
            decimal tax = subtotal * taxRate;
            decimal total = subtotal + shipping + tax;

            // Store the values
            Session["Subtotal"] = subtotal;
            Session["Discount"] = discount;
            Session["Shipping"] = shipping;
            Session["Tax"] = tax;
            Session["Total"] = total;

            // Display the values
            lblTax.Text = "Tax: R" + tax.ToString("F2");
            lblTotal.Text = "R" + total.ToString("F2");
            lblSub.Text = "R" + subtotal.ToString("F2");
        }

        private void ShowEmptyCart()
        {
            cartRows.InnerHtml = "<tr><td colspan='4' class='text-center'>Your cart is empty.</td></tr>";
            lblShipping.Text = "";
            lblTax.Text = "";
            lblTotal.Text = "";
            lblSub.Text = "";
            lblDiscount.Text = "";
            lblShip.Text = "";
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (Session["UserID"] != null)
            {
                int userId = int.Parse(Session["UserID"].ToString());
                var cart = client.getCart(userId);

                if (cart != null && Session["CartList"] != null)
                {
                    List<CartItem> cartItems = (List<CartItem>)Session["CartList"];

                    foreach (var item in cartItems.ToList())
                    {
                        string quantity = Request.Form[$"qty_{item.ListingId}"];
                        if (int.TryParse(quantity, out int newQuantity))
                        {
                            if (newQuantity <= 0)
                            {
                                RemoveItem(cartItems, item.ListingId);
                            }
                            else
                            {
                                UpdateItemQuantity(cartItems, item.ListingId, newQuantity);
                            }
                        }
                    }

                    Session["CartList"] = cartItems;
                    Response.Redirect("cart.aspx");
                }
            }
            else if (Session["CartList"] != null)
            {
                // Handle guest cart update
                List<CartItem> cartItems = (List<CartItem>)Session["CartList"];

                foreach (var item in cartItems.ToList())
                {
                    string quantity = Request.Form[$"qty_{item.ListingId}"];
                    if (int.TryParse(quantity, out int newQuantity))
                    {
                        if (newQuantity <= 0)
                        {
                            cartItems.Remove(item);
                        }
                        else
                        {
                            item.Quantity = newQuantity;
                        }
                    }
                }

                Session["CartList"] = cartItems;
                Response.Redirect("cart.aspx");
            }
        }

        private void UpdateItemQuantity(List<CartItem> cartItems, int listingId, int newQuantity)
        {
            var item = cartItems.FirstOrDefault(i => i.ListingId == listingId);
            if (item != null)
            {
                item.Quantity = newQuantity;

                // Update in database if user is logged in
                if (Session["UserID"] != null)
                {
                    client.QuantityUpdate(listingId, newQuantity);
                }
            }
        }

        private void RemoveItem(List<CartItem> cartItems, int listingId)
        {
            var item = cartItems.FirstOrDefault(i => i.ListingId == listingId);
            if (item != null)
            {
                cartItems.Remove(item);

                // Update in database if user is logged in
                if (Session["UserID"] != null)
                {
                    client.QuantityUpdate(listingId, 0);
                }

                // Update item count in session
                if (Session["CartItemCount"] != null)
                {
                    int count = (int)Session["CartItemCount"];
                    count--;
                    Session["CartItemCount"] = count >= 0 ? count : 0;
                }
            }
        }

        protected void btnShop_Click(object sender, EventArgs e)
        {
            Response.Redirect("category.aspx");
        }

        protected void btnCheck_Click(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("login.aspx?returnUrl=checkout.aspx");
            }
            else if (Session["CartList"] != null)
            {
                List<CartItem> cartItems = (List<CartItem>)Session["CartList"];
                if (cartItems.Count > 0)
                {
                    Response.Redirect("checkout.aspx");
                }
                else
                {
                    // Show message that cart is empty
                    ClientScript.RegisterStartupScript(this.GetType(), "emptyCart",
                        "alert('Your cart is empty. Please add items before checkout.');", true);
                }
            }
        }
    }
}