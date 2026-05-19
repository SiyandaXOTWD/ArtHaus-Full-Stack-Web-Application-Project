<%@ Page Title="Order History" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="order-history.aspx.cs" Inherits="ArtHaus_Website.order_history" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="banner-area organic-breadcrumb">
        <div class="container">
            <div class="breadcrumb-banner d-flex flex-wrap align-items-center justify-content-start">
                <div class="col-first">
                    <h1>Order History</h1>
                    <nav class="d-flex align-items-center">
                        <a href="index.aspx">Home<span class="lnr lnr-arrow-right"></span></a>
                        <a href="order-history.aspx">Order History</a>
                    </nav>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainSectionContent" runat="server">
    <section class="order_history section_gap">
        <div class="container">
            <div class="row">
                <div class="col-lg-12">
                    <div class="order_history_table">
                        <h2>Your Order History</h2>
                        <div class="table-responsive">
                            <table class="table">
                                <thead>
                                    <tr>
                                        <th scope="col">Order #</th>
                                        <th scope="col">Date</th>
                                        <th scope="col">Items</th>
                                        <th scope="col">Total</th>
                                        <th scope="col">Status</th>
                                        <th scope="col">Actions</th>
                                    </tr>
                                </thead>
                                <tbody id="orderHistoryTable" runat="server">
                                    <!-- Orders will be populated dynamically -->
                                </tbody>
                            </table>
                        </div>
                    </div>
                    
                    <div class="text-center" id="noOrdersMessage" runat="server" visible="false">
                        <h3>You haven't placed any orders yet.</h3>
                        <p>Start shopping to see your orders here.</p>
                        <a href="Category.aspx" class="primary-btn">Start Shopping</a>
                    </div>
                </div>
            </div>
        </div>
    </section>
</asp:Content>