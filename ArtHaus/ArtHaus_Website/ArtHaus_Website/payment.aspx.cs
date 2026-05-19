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
    public partial class payment : System.Web.UI.Page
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

                // Check if we have an invoice ID
                if (Request.QueryString["invoiceId"] != null)
                {
                    int invoiceId = Convert.ToInt32(Request.QueryString["invoiceId"]);
                    LoadInvoiceDetails(invoiceId);
                }
                else
                {
                    Response.Redirect("checkout.aspx");
                }
            }
        }

        private void LoadInvoiceDetails(int invoiceId)
        {
            try
            {
                // Get invoice details
                var invoice = client.GetInvoiceById(invoiceId);
                if (invoice == null)
                {
                    Response.Redirect("checkout.aspx");
                    return;
                }

                // Verify user owns this invoice
                int userId = Convert.ToInt32(Session["UserID"]);
                if (invoice.UserId != userId)
                {
                    Response.Redirect("checkout.aspx");
                    return;
                }

                // Get order items
                List<OrderItem> orderItems = client.GetOrderItemsForInvoice(invoiceId).ToList();
                if (orderItems != null && orderItems.Count > 0)
                {
                    StringBuilder itemsHtml = new StringBuilder();
                    decimal subtotal = 0;

                    foreach (var item in orderItems)
                    {
                        var listing = client.GetListingById(item.ListingId);
                        if (listing != null)
                        {
                            var artwork = client.GetArtById(listing.ArtworkId);
                            if (artwork != null)
                            {
                                decimal itemTotal = item.UnitPrice * item.Quantity;
                                subtotal += itemTotal;

                                itemsHtml.Append("<tr>");
                                itemsHtml.Append($"<td>{artwork.Title} x {item.Quantity}</td>");
                                itemsHtml.Append($"<td>R{itemTotal.ToString("F2")}</td>");
                                itemsHtml.Append("</tr>");
                            }
                        }
                    }

                    decimal shipping = 50.00m;
                    decimal total = subtotal + shipping;

                    orderItemsList.InnerHtml = itemsHtml.ToString();
                    this.subtotal.InnerText = "R" + subtotal.ToString("F2");
                    this.total.InnerText = "R" + total.ToString("F2");
                }
            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                Response.Redirect("checkout.aspx");
            }
        }

        protected void btnProcessPayment_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if terms are accepted
                if (!termsCheckbox.Checked)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "alert('Please accept the terms and conditions.');", true);
                    return;
                }

                if (Request.QueryString["invoiceId"] != null)
                {
                    int invoiceId = Convert.ToInt32(Request.QueryString["invoiceId"]);

                    // Simulate payment processing
                    // In a real application, you would integrate with PayFast or other payment gateway here

                    // For demo purposes, we'll just update the invoice status to "Paid"
                    bool paymentSuccess = client.UpdateInvoiceStatus(invoiceId, "Paid", "PF-" + Guid.NewGuid().ToString().Substring(0, 8));

                    if (paymentSuccess)
                    {
                        // Redirect to confirmation page
                        Response.Redirect($"confirmation.aspx?invoiceId={invoiceId}");
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "alert('Payment processing failed. Please try again.');", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showAlert", "alert('An error occurred during payment processing: " + ex.Message + "');", true);
            }
        }
    }
}