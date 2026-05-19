<%@ Page Title="Manage Artists" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="admin-artists.aspx.cs" Inherits="ArtHaus_Website.admin_artists" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="banner-area organic-breadcrumb">
        <div class="container">
            <div class="breadcrumb-banner d-flex flex-wrap align-items-center justify-content-start">
                <div class="col-first">
                    <h1>Manage Artists</h1>
                    <nav class="d-flex align-items-center">
                        <a href="index.aspx">Home<span class="lnr lnr-arrow-right"></span></a>
                        <a href="admin-artists.aspx">Manage Artists</a>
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
                    <h2>Unverified Artists</h2>
                    
                    <div id="noArtists" runat="server" visible="false" class="alert alert-info">
                        No unverified artists found.
                    </div>
                    
                    <div id="artistsList" runat="server">
                        <!-- Artists will be populated dynamically -->
                    </div>
                </div>
            </div>
        </div>
    </section>
</asp:Content>