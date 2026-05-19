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
    public partial class confirmation : System.Web.UI.Page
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
                // Check if user is logged in
                if (Session["UserID"] == null)
                {
                    Response.Redirect("login.aspx");
                }

                // Get invoice ID from query string
                if (Request.QueryString["invoiceId"] != null)
                {
                    int invoiceId = Convert.ToInt32(Request.QueryString["invoiceId"]);
                    LoadConfirmationDetails(invoiceId);
                }
                else
                {
                    Response.Redirect("index.aspx");
                }
            }
        }

        private void LoadConfirmationDetails(int invoiceId)
        {
            try
            {
                // Get invoice details
                var invoice = client.GetInvoiceById(invoiceId);
                if (invoice == null)
                {
                    Response.Redirect("index.aspx");
                    return;
                }

                // Verify user owns this invoice
                int userId = Convert.ToInt32(Session["UserID"]);
                if (invoice.UserId != userId)
                {
                    Response.Redirect("index.aspx");
                    return;
                }

                // Populate confirmation details
                litOrderNumber.Text = invoice.InvoiceNumber;

                // Get order details
                var order = client.GetOrderForInvoice(invoiceId);
                if (order != null)
                {
                    litShippingAddress.Text = order.DeliveryAddress;
                }

                // Get order items
                List<OrderItem> orderItems = client.GetOrderItemsForInvoice(invoiceId).ToList();
                if (orderItems != null && orderItems.Count > 0)
                {
                    StringBuilder summaryHtml = new StringBuilder();
                    summaryHtml.Append("<div class='table-responsive'><table class='table'>");
                    summaryHtml.Append("<thead><tr><th>Product</th><th>Quantity</th><th>Price</th><th>Total</th></tr></thead>");
                    summaryHtml.Append("<tbody>");

                    foreach (var item in orderItems)
                    {
                        var listing = client.GetListingById(item.ListingId);
                        if (listing != null)
                        {
                            var artwork = client.GetArtById(listing.ArtworkId);
                            if (artwork != null)
                            {
                                summaryHtml.Append("<tr>");
                                summaryHtml.Append($"<td>{artwork.Title}</td>");
                                summaryHtml.Append($"<td>{item.Quantity}</td>");
                                summaryHtml.Append($"<td>R{item.UnitPrice.ToString("F2")}</td>");
                                summaryHtml.Append($"<td>R{item.LineTotal.ToString("F2")}</td>");
                                summaryHtml.Append("</tr>");
                            }
                        }
                    }

                    summaryHtml.Append("</tbody>");
                    summaryHtml.Append("<tfoot>");
                    summaryHtml.Append($"<tr><td colspan='3'><strong>Subtotal</strong></td><td><strong>R{(invoice.TotalAmount - 50).ToString("F2")}</strong></td></tr>");
                    summaryHtml.Append($"<tr><td colspan='3'>Shipping</td><td>R50.00</td></tr>");
                    summaryHtml.Append($"<tr><td colspan='3'><strong>Total</strong></td><td><strong>R{invoice.TotalAmount.ToString("F2")}</strong></td></tr>");
                    summaryHtml.Append("</tfoot>");
                    summaryHtml.Append("</table></div>");

                    orderSummary.InnerHtml = summaryHtml.ToString();
                }
            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                Response.Redirect("index.aspx");
            }
        }

        protected void btnViewInvoice_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["invoiceId"] != null)
            {
                int invoiceId = Convert.ToInt32(Request.QueryString["invoiceId"]);
                Response.Redirect($"invoice-details.aspx?invoiceId={invoiceId}");
            }
        }
    }
}