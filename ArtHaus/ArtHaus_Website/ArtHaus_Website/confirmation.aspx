<%@ Page Title="Order Confirmation" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="confirmation.aspx.cs" Inherits="ArtHaus_Website.confirmation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="banner-area organic-breadcrumb">
        <div class="container">
            <div class="breadcrumb-banner d-flex flex-wrap align-items-center justify-content-start">
                <div class="col-first">
                    <h1>Order Confirmation</h1>
                    <nav class="d-flex align-items-center">
                        <a href="index.aspx">Home<span class="lnr lnr-arrow-right"></span></a>
                        <a href="confirmation.aspx">Order Confirmation</a>
                    </nav>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainSectionContent" runat="server">
    <section class="order-confirmation section_gap">
        <div class="container">
            <div class="row">
                <div class="col-lg-12">
                    <div class="confirmation-content text-center">
                        <i class="fa fa-check-circle" style="font-size: 80px; color: #4CAF50;"></i>
                        <h2>Thank You For Your Order!</h2>
                        <p>Your order has been placed successfully.</p>
                        <p>Order #: <strong><asp:Literal ID="litOrderNumber" runat="server"></asp:Literal></strong></p>
                        <p>You will receive an email confirmation shortly.</p>
                    </div>
                </div>
            </div>
            
            <div class="row confirmation-details">
                <div class="col-lg-6">
                    <div class="order-details">
                        <h3>Order Details</h3>
                        <div class="order-summary" id="orderSummary" runat="server">
                            <!-- Order summary will be populated dynamically -->
                        </div>
                    </div>
                </div>
                
                <div class="col-lg-6">
                    <div class="billing-details">
                        <h3>Shipping Information</h3>
                        <p><strong>Shipping Address:</strong><br>
                        <asp:Literal ID="litShippingAddress" runat="server"></asp:Literal></p>
                        
                        <h3>What's Next?</h3>
                        <ul>
                            <li>You will receive an order confirmation email</li>
                            <li>We will notify you when your order ships</li>
                            <li>Estimated delivery: 3-5 business days</li>
                        </ul>
                    </div>
                </div>
            </div>
            
            <div class="row">
                <div class="col-lg-12 text-center mt-5">
                    <asp:Button ID="btnViewInvoice" runat="server" Text="View Invoice" CssClass="genric-btn primary" OnClick="btnViewInvoice_Click" />
                    <a href="order-history.aspx" class="genric-btn success">View Order History</a>
                    <a href="category.html" class="genric-btn info">Continue Shopping</a>
                </div>
            </div>
        </div>
    </section>
</asp:Content>