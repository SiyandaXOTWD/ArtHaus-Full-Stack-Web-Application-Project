<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="auction.aspx.cs" Inherits="ArtHaus_Website.auction" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="banner-area organic-breadcrumb">
        <div class="container">
            <div class="breadcrumb-banner d-flex flex-wrap align-items-center justify-content-start">
                <div class="col-first">
                    <h1>Auction</h1>
                    <nav class="d-flex align-items-center">
                        <a href="index.aspx">Home<span class="lnr lnr-arrow-right"></span></a>
                        <a href="auction.aspx">Auction</a>
                    </nav>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="SliderSectionContent" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="MainSectionContent" runat="server">
    <section class="product_description_area">
        <div class="container">
            <section id="form1" runat="server">
                <div class="row s_product_inner">
                    <div class="col-lg-6">
                        <asp:Image ID="imgArtwork" runat="server" CssClass="img-fluid" />
                    </div>
                    <div class="col-lg-5 offset-lg-1">
                        <div class="s_product_text">
                            <asp:Label ID="lblName" runat="server" Font-Bold="true" Font-Size="X-Large"></asp:Label>
                            <h3>
                                <asp:Label ID="lblCurrentBid" runat="server" Font-Bold="true"></asp:Label>
                            </h3>
                            <ul class="list">
                                <li><span>Auction End Date:</span> 
                                    <asp:Label ID="lblEndDate" runat="server"></asp:Label>
                                </li>
                                <li><span>Time Remaining:</span> 
                                    <span id="timeRemaining" runat="server"></span>
                                </li>
                                <li><span>Category:</span> 
                                    <asp:Label ID="lblCategory" runat="server"></asp:Label>
                                </li>
                            </ul>
                            <p>
                                <asp:Label ID="lblDescription" runat="server"></asp:Label>
                            </p>
                            
                            <div class="product_count" id="bidSection" runat="server">
                                <label for="txtBidAmount">Your Bid (R):</label>
                                <asp:TextBox ID="txtBidAmount" runat="server" TextMode="Number" step="0.01" 
                                    CssClass="form-control" placeholder="Enter your bid amount"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvBidAmount" runat="server" 
                                    ControlToValidate="txtBidAmount" ErrorMessage="Bid amount is required" 
                                    Display="Dynamic" ForeColor="Red"></asp:RequiredFieldValidator>
                                <asp:CompareValidator ID="cvBidAmount" runat="server" 
                                    ControlToValidate="txtBidAmount" Operator="DataTypeCheck" Type="Double"
                                    ErrorMessage="Please enter a valid number" Display="Dynamic" ForeColor="Red"></asp:CompareValidator>
                            </div>

                            <div class="card_area d-flex align-items-center">
                                <asp:Button ID="btnPlaceBid" runat="server" Text="Place Bid" 
                                    CssClass="primary-btn" OnClick="btnPlaceBid_Click" />
                                <asp:HyperLink ID="lnkViewBids" runat="server" CssClass="icon_btn" 
                                    NavigateUrl='<%# "bids.aspx?listingId=" + Request.QueryString["listingId"] %>'>
                                    <i class="lnr lnr-eye"></i>
                                </asp:HyperLink>
                            </div>
                            
                            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="mt-3"></asp:Label>
                        </div>
                    </div>
                </div>
            </section>
        </div>
    </section>
</asp:Content>