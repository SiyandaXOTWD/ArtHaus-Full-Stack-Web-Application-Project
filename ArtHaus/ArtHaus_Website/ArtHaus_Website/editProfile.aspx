<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="editProfile.aspx.cs" Inherits="ArtHaus_Website.editProfile" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .profile-form {
            max-width: 600px;
            margin: auto;
            background: #fff;
            padding: 30px;
            border-radius: 12px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.1);
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="banner-area organic-breadcrumb">
        <div class="container">
            <div class="breadcrumb-banner d-flex flex-wrap align-items-center justify-content-start">
                <div class="col-first">
                    <h1>Edit Profile</h1>
                    <nav class="d-flex align-items-center">
                        <a href="index.aspx">Home<span class="lnr lnr-arrow-right"></span></a>
                        <a href="EditProfile.aspx">Edit Profile</a>
                    </nav>
                </div>
            </div>
        </div>
    </section>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="SliderSectionContent" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="MainSectionContent" runat="server">
    <div class="profile-form mt-5 mb-5">
        <h3 class="mb-4 text-center">Edit Your Profile</h3>
        <asp:Label ID="lblMessage" runat="server" CssClass="text-success d-block text-center mb-3" />
        
        <div class="form-group mb-3">
            <label for="txtFirstName">First Name</label>
            <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" />
        </div>
        
        <div class="form-group mb-3">
            <label for="txtLastName">Last Name</label>
            <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" />
        </div>
        
        <div class="form-group mb-3">
            <label for="txtPhone">Phone Number</label>
            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" />
        </div>
        
        <div class="form-group mb-4">
            <label for="txtPassword">New Password (leave blank to keep current)</label>
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" />
        </div>
        
        <div class="text-center">
            <asp:Button ID="btnSave" runat="server" Text="Save Changes" CssClass="btn btn-primary px-4" OnClick="btnSave_Click" />
        </div>
    </div>

</asp:Content>
