<%@ Page Title="Bids" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="bids.aspx.cs" Inherits="ArtHaus_Website.bids" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="banner-area organic-breadcrumb">
        <div class="container">
            <div class="breadcrumb-banner d-flex flex-wrap align-items-center justify-content-start">
                <div class="col-first">
                    <h1>Auction Bids</h1>
                    <nav class="d-flex align-items-center">
                        <a href="index.aspx">Home<span class="lnr lnr-arrow-right"></span></a>
                        <a href="auction.aspx">Auction<span class="lnr lnr-arrow-right"></span></a>
                        <a href="bids.aspx">Bids</a>
                    </nav>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="SliderSectionContent" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="MainSectionContent" runat="server">
    <section class="order_details section_gap">
        <div class="container">
            <div class="order_details_table">
                <h2>Auction Bids</h2>
                
                <div class="row">
                    <div class="col-lg-6">
                        <asp:Image ID="imgArtwork" runat="server" CssClass="img-fluid" Width="300" />
                        <h4 class="mt-3">
                            <asp:Label ID="lblArtworkTitle" runat="server"></asp:Label>
                        </h4>
                        <p>
                            <asp:Label ID="lblArtworkDescription" runat="server"></asp:Label>
                        </p>
                    </div>
                    
                    <div class="col-lg-6">
                        <div class="order_summary">
                            <h4>Auction Information</h4>
                            <p><strong>Current Bid:</strong> 
                                <asp:Label ID="lblCurrentBid" runat="server"></asp:Label>
                            </p>
                            <p><strong>Auction Ends:</strong> 
                                <asp:Label ID="lblEndDate" runat="server"></asp:Label>
                            </p>
                            <p><strong>Total Bids:</strong> 
                                <asp:Label ID="lblTotalBids" runat="server"></asp:Label>
                            </p>
                        </div>
                    </div>
                </div>
                
                <div class="table-responsive mt-4">
                    <h4>Bid History</h4>
                    <asp:GridView ID="gvBids" runat="server" AutoGenerateColumns="False" 
                        CssClass="table table-striped" GridLines="None" EmptyDataText="No bids have been placed yet.">
                        <Columns>
                            <asp:BoundField DataField="BidderName" HeaderText="Bidder" />
                            <asp:BoundField DataField="BidAmount" HeaderText="Bid Amount (R)" 
                                DataFormatString="{0:F2}" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="BidTime" HeaderText="Time Placed" 
                                DataFormatString="{0:dd MMM yyyy HH:mm}" />
                        </Columns>
                        <HeaderStyle CssClass="thead-dark" />
                    </asp:GridView>
                </div>
                
                <div class="text-center mt-4">
                    <asp:Button ID="btnBackToAuction" runat="server" Text="Back to Auction" 
                        CssClass="genric-btn primary" OnClick="btnBackToAuction_Click" />
                </div>
            </div>
        </div>
    </section>
</asp:Content>