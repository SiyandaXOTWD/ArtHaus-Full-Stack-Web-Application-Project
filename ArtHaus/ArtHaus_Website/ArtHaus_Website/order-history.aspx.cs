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
    public partial class order_history : System.Web.UI.Page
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

                LoadOrderHistory();
            }
        }

        private void LoadOrderHistory()
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserID"]);
                List<Invoice> invoices = client.GetInvoicesForUser(userId).ToList();

                if (invoices == null || invoices.Count == 0)
                {
                    noOrdersMessage.Visible = true;
                    orderHistoryTable.Visible = false;
                    return;
                }

                StringBuilder ordersHtml = new StringBuilder();

                foreach (var invoice in invoices)
                {
                    var order = client.GetOrderForInvoice(invoice.Id);
                    var orderItems = client.GetOrderItemsForInvoice(invoice.Id);

                    int itemCount = orderItems?.Sum(oi => oi.Quantity) ?? 0;

                    string statusClass = "";
                    switch (invoice.Status)
                    {
                        case "Paid": statusClass = "badge-success"; break;
                        case "Issued": statusClass = "badge-warning"; break;
                        default: statusClass = "badge-danger"; break;
                    }

                    ordersHtml.Append("<tr>");
                    ordersHtml.Append($"<td>{invoice.InvoiceNumber}</td>");
                    ordersHtml.Append($"<td>{invoice.IssueDate.ToString("dd MMM yyyy")}</td>");
                    ordersHtml.Append($"<td>{itemCount} item(s)</td>");
                    ordersHtml.Append($"<td>R{invoice.TotalAmount.ToString("F2")}</td>");
                    ordersHtml.Append($"<td><span class='badge {statusClass}'>{invoice.Status}</span></td>");
                    ordersHtml.Append($"<td><a href='invoice-details.aspx?invoiceId={invoice.Id}' class='genric-btn primary small'>View Details</a></td>");
                    ordersHtml.Append("</tr>");
                }

                orderHistoryTable.InnerHtml = ordersHtml.ToString();
            }
            catch (Exception ex)
            {
                noOrdersMessage.Visible = true;
                orderHistoryTable.Visible = false;
                ex.GetBaseException();
            }
        }
    }
}