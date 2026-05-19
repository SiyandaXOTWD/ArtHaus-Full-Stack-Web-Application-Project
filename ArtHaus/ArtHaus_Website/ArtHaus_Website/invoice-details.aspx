<%@ Page Title="Invoice Details" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="invoice-details.aspx.cs" Inherits="ArtHaus_Website.invoice_details" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="banner-area organic-breadcrumb">
        <div class="container">
            <div class="breadcrumb-banner d-flex flex-wrap align-items-center justify-content-start">
                <div class="col-first">
                    <h1>Invoice Details</h1>
                    <nav class="d-flex align-items-center">
                        <a href="index.aspx">Home<span class="lnr lnr-arrow-right"></span></a>
                        <a href="order-history.aspx">Order History<span class="lnr lnr-arrow-right"></span></a>
                        <a href="invoice-details.aspx">Invoice Details</a>
                    </nav>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainSectionContent" runat="server">
    <section class="order_details section_gap">
        <div class="container">
            <div class="row order_d_inner">
                <div class="col-lg-12">
                    <div class="details_title">
                        <h2>Invoice #<asp:Literal ID="litInvoiceNumber" runat="server"></asp:Literal></h2>
                        <p>Issued on: <asp:Literal ID="litIssueDate" runat="server"></asp:Literal></p>
                    </div>
                </div>
                
                <div class="col-lg-6">
                    <div class="order_details_table">
                        <h3>Order Details</h3>
                        <div class="table-responsive">
                            <table class="table">
                                <thead>
                                    <tr>
                                        <th scope="col">Product</th>
                                        <th scope="col">Quantity</th>
                                        <th scope="col">Price</th>
                                        <th scope="col">Total</th>
                                    </tr>
                                </thead>
                                <tbody id="invoiceItems" runat="server">
                                    <!-- Items will be populated dynamically -->
                                </tbody>
                                <tfoot>
                                    <tr>
                                        <td colspan="3"><strong>Subtotal</strong></td>
                                        <td><strong>R<asp:Literal ID="litSubtotal" runat="server"></asp:Literal></strong></td>
                                    </tr>
                                    <tr>
                                        <td colspan="3">Shipping</td>
                                        <td>R50.00</td>
                                    </tr>
                                    <tr>
                                        <td colspan="3"><strong>Total</strong></td>
                                        <td><strong>R<asp:Literal ID="litTotal" runat="server"></asp:Literal></strong></td>
                                    </tr>
                                </tfoot>
                            </table>
                        </div>
                    </div>
                </div>
                
                <div class="col-lg-6">
                    <div class="order_details_table">
                        <h3>Billing & Shipping Information</h3>
                        <div class="row">
                            <div class="col-md-6">
                                <h4>Billing Address</h4>
                                <p>
                                    <asp:Literal ID="litBillingName" runat="server"></asp:Literal><br>
                                    <asp:Literal ID="litBillingEmail" runat="server"></asp:Literal><br>
                                    <asp:Literal ID="litBillingPhone" runat="server"></asp:Literal>
                                </p>
                            </div>
                            <div class="col-md-6">
                                <h4>Shipping Address</h4>
                                <p>
                                    <asp:Literal ID="litShippingAddress" runat="server"></asp:Literal>
                                </p>
                            </div>
                        </div>
                        
                        <div class="payment_info mt-4">
                            <h4>Payment Information</h4>
                            <p><strong>Status:</strong> <span class="badge badge-primary" id="paymentStatus" runat="server"></span></p>
                            <p><strong>Payment Method:</strong> PayPal</p>
                            <p><strong>Payment ID:</strong> <asp:Literal ID="litPaymentId" runat="server"></asp:Literal></p>
                            <p><strong>Due Date:</strong> <asp:Literal ID="litDueDate" runat="server"></asp:Literal></p>
                        </div>
                        
                        <div class="mt-4">
                            <asp:Button ID="btnDownloadInvoice" runat="server" Text="Download Invoice" CssClass="genric-btn primary" OnClick="btnDownloadInvoice_Click" />
                            <asp:Button ID="btnPayNow" runat="server" Text="Pay Now" CssClass="genric-btn success" Visible="false" OnClick="btnPayNow_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
</asp:Content>