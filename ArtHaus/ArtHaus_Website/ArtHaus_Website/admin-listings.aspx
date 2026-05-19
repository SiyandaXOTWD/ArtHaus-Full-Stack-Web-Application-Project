<%@ Page Title="Approve Listings" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="admin-listings.aspx.cs" Inherits="ArtHaus_Website.admin_listings" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="banner-area organic-breadcrumb">
        <div class="container">
            <div class="breadcrumb-banner d-flex flex-wrap align-items-center justify-content-start">
                <div class="col-first">
                    <h1>Approve Listings</h1>
                    <nav class="d-flex align-items-center">
                        <a href="index.aspx">Home<span class="lnr lnr-arrow-right"></span></a>
                        <a href="admin-listings.aspx">Approve Listings</a>
                    </nav>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainSectionContent" runat="server">
    <section class="section_gap">
        <div class="container">
            <div class="row">
                <div class="col-12">
                    <h2>Pending Listings</h2>
                    
                    <div id="noListings" runat="server" visible="false" class="alert alert-info">
                        No pending listings found.
                    </div>
                    
                    <div id="listingsList" runat="server">
                        <!-- Listings will be populated dynamically -->
                    </div>
                </div>
            </div>
        </div>
    </section>
</asp:Content>