<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Category.aspx.cs" Inherits="ArtHaus_Website.Category" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="banner-area organic-breadcrumb">
        <div class="container">
            <div class="breadcrumb-banner d-flex flex-wrap align-items-center justify-content-start">
                <div class="col-first">
                    <h1>Shop Category</h1>
                    <nav class="d-flex align-items-center">
                        <a href="index.html">Home<span class="lnr lnr-arrow-right"></span></a>
                        <a href="category.html">Cart</a>
                    </nav>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="SliderSectionContent" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="MainSectionContent" runat="server">

<div class="sorting" style="padding-left: 120px; color: navy; background-color: darkorange;">
        <select id="sortSelect" name="sortOrder" onchange="this.form.submit();">
            <option value="Random">Sort Filter</option>
            <option value="TitleAsc">Title (A-Z)</option>
            <option value="TitleDesc">Title (Z-A)</option>
            <option value="PriceAsc">Price (Low-High)</option>
            <option value="PriceDesc">Price (High-Low)</option>
        </select>
    </div>
    <div class="container" style="padding-top: 100px">
        <div class="row" id="ourProduct" runat="server">
        </div>
    </div>

</asp:Content>
