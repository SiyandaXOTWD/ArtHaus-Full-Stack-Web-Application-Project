<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="artist.aspx.cs" Inherits="ArtHaus_Website.artist" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="banner-area organic-breadcrumb">
        <div class="container">
            <div class="breadcrumb-banner d-flex flex-wrap align-items-center justify-content-start">
                <div class="col-first">
                    <h1>Our Artists</h1>
                    <nav class="d-flex align-items-center">
                        <a href="index.aspx">Home<span class="lnr lnr-arrow-right"></span></a>
                        <a href="artist.aspx">Artists</a>
                    </nav>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="SliderSectionContent" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="MainSectionContent" runat="server">
    <div class="container">
        <div class="row">
            <div class="col-12 text-center mb-5">
                <h2>Meet Our Verified Artists</h2>
                <p>Discover the talented artists behind our beautiful artwork collection</p>
            </div>
        </div>
        <div class="row" id="ourArtists" runat="server">
            <!-- Artists will be populated dynamically -->
        </div>
    </div>
</asp:Content>