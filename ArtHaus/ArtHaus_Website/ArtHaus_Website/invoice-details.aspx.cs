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
    public partial class invoice_details : System.Web.UI.Page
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
                    LoadInvoiceDetails(invoiceId);
                }
                else
                {
                    Response.Redirect("order-history.aspx");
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
                    Response.Redirect("order-history.aspx");
                    return;
                }

                // Verify user owns this invoice
                int userId = Convert.ToInt32(Session["UserID"]);
                if (invoice.UserId != userId)
                {
                    Response.Redirect("order-history.aspx");
                    return;
                }

                // Populate invoice header
                litInvoiceNumber.Text = invoice.InvoiceNumber;
                litIssueDate.Text = invoice.IssueDate.ToString("dd MMMM yyyy");
                litDueDate.Text = invoice.DueDate.ToString("dd MMMM yyyy");
                litTotal.Text = invoice.TotalAmount.ToString("F2");
                litSubtotal.Text = (invoice.TotalAmount - 50).ToString("F2"); // Subtract shipping
                litPaymentId.Text = invoice.PayFastPaymentId ?? "Not yet paid";

                // Set payment status
                paymentStatus.InnerText = invoice.Status;
                if (invoice.Status == "Issued")
                {
                    paymentStatus.Attributes["class"] = "badge badge-warning";
                    btnPayNow.Visible = true;
                }
                else if (invoice.Status == "Paid")
                {
                    paymentStatus.Attributes["class"] = "badge badge-success";
                }
                else
                {
                    paymentStatus.Attributes["class"] = "badge badge-danger";
                }

                // Get order details
                var order = client.GetOrderForInvoice(invoiceId);
                if (order != null)
                {
                    litShippingAddress.Text = order.DeliveryAddress;
                }

                // Get user details
                var user = client.GetUserById(userId);
                if (user != null)
                {
                    litBillingName.Text = $"{user.firstName} {user.lastName}";
                    litBillingEmail.Text = user.Email;
                    litBillingPhone.Text = user.PhoneNumber;
                }

                // Get order items
                List<OrderItem> orderItems = client.GetOrderItemsForInvoice(invoiceId).ToList();
                if (orderItems != null && orderItems.Count > 0)
                {
                    StringBuilder itemsHtml = new StringBuilder();
                    foreach (var item in orderItems)
                    {
                        var listing = client.GetListingById(item.ListingId);
                        if (listing != null)
                        {
                            var artwork = client.GetArtById(listing.ArtworkId);
                            if (artwork != null)
                            {
                                itemsHtml.Append("<tr>");
                                itemsHtml.Append($"<td>{artwork.Title}</td>");
                                itemsHtml.Append($"<td>{item.Quantity}</td>");
                                itemsHtml.Append($"<td>R{item.UnitPrice.ToString("F2")}</td>");
                                itemsHtml.Append($"<td>R{item.LineTotal.ToString("F2")}</td>");
                                itemsHtml.Append("</tr>");
                            }
                        }
                    }
                    invoiceItems.InnerHtml = itemsHtml.ToString();
                }
            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                Response.Redirect("order-history.aspx");
            }
        }

        protected void btnDownloadInvoice_Click(object sender, EventArgs e)
        {
            // Implement PDF generation and download
            // This would typically generate a PDF version of the invoice
            ScriptManager.RegisterStartupScript(this, GetType(), "showAlert",
                "alert('PDF download functionality would be implemented here.');", true);
        }

        protected void btnPayNow_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["invoiceId"] != null)
            {
                int invoiceId = Convert.ToInt32(Request.QueryString["invoiceId"]);
                // Redirect to payment processing page
                Response.Redirect($"payment.aspx?invoiceId={invoiceId}");
            }
        }
    }
}