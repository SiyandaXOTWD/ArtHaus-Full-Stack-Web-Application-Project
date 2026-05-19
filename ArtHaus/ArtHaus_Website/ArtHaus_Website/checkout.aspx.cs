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
    public partial class WebForm2 : System.Web.UI.Page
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
                Response.Redirect("login.aspx");
            }

            if (!IsPostBack)
            {
                // Check if user is logged in
                if (Session["UserID"] == null)
                {
                    Response.Redirect("login.aspx");
                }

                // Check if cart has items
                List<CartItem> cartItems = Session["CartList"] as List<CartItem>;
                if (cartItems == null || cartItems.Count == 0)
                {
                    Response.Redirect("cart.aspx");
                }

                // Populate order summary
                PopulateOrderSummary(cartItems);

                //populate the user info
                var usr = client.GetUserById(Convert.ToInt32(Session["UserID"]));
                first.Value = usr.firstName;
                last.Value = usr.lastName;
                email.Value = usr.Email;
                number.Value = usr.PhoneNumber;
            }
        }

        private void PopulateOrderSummary(List<CartItem> cartItems)
        {
            decimal subtotal = 0;
            StringBuilder itemsHtml = new StringBuilder();
            itemsHtml.Append("<li><a href='#'>Product <span>Total</span></a></li>");

            foreach (var item in cartItems)
            {
                var listing = client.GetListingById(item.ListingId);
                if (listing != null)
                {
                    var artwork = client.GetArtById(listing.ArtworkId);
                    if (artwork != null)
                    {
                        decimal itemTotal = listing.Price * item.Quantity;
                        subtotal += itemTotal;

                        itemsHtml.Append("<li><a href='#'>");
                        itemsHtml.Append(artwork.Title);
                        itemsHtml.Append("<span class='middle'>x ");
                        itemsHtml.Append(item.Quantity);
                        itemsHtml.Append("</span> <span class='last'>R");
                        itemsHtml.Append(itemTotal.ToString("F2"));
                        itemsHtml.Append("</span></a></li>");
                    }
                }
            }

            decimal shipping = 50.00m; // Flat rate shipping
            decimal total = subtotal + shipping;

            orderItemsList.InnerHtml = itemsHtml.ToString();
            this.subtotal.InnerText = "R" + subtotal.ToString("F2");
            this.total.InnerText = "R" + total.ToString("F2");
        }

        protected void btnProceedPayment_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrEmpty(add1.Value) || string.IsNullOrEmpty(city.Value) ||
                    string.IsNullOrEmpty(email.Value) || string.IsNullOrEmpty(number.Value))
                {
                    // Show error message
                    ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "alert('Please fill in all required fields.');", true);
                    return;
                }

                // Get user ID
                int userId = Convert.ToInt32(Session["UserID"]);

                // Build shipping address
                string shippingAddress = $"{add1.Value}, {add2.Value}, {city.Value}, {province.Value}, {zip.Value}, {country.Value}";

                // Create order and invoice
                int invoiceId = client.CreateOrderFromCart(userId, shippingAddress);

                if (invoiceId > 0)
                {
                    // Clear cart session
                    Session["CartList"] = null;

                    // Redirect to payment page with invoice ID
                    Response.Redirect($"payment.aspx?invoiceId={invoiceId}");
                }
                else
                {
                    // Show error message
                    ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "alert('There was an error processing your order. Please try again.');", true);
                }
            }
            catch (Exception ex)
            {
                // Log error and show message
                ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "alert('An error occurred: " + ex.Message + "');", true);
            }
        }
    }
}