<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="updateArtist.aspx.cs" Inherits="ArtHaus_Website.updateArtist" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="banner-area organic-breadcrumb">
		<div class="container">
			<div class="breadcrumb-banner d-flex flex-wrap align-items-center justify-content-start">
				<div class="col-first">
					<h1>Update Artist Profile</h1>
					<nav class="d-flex align-items-center">
						<a href="index.aspx">Home<span class="lnr lnr-arrow-right"></span></a>
						<a href="updateArtist.aspx">Update Profile</a>
					</nav>
				</div>
			</div>
		</div>
	</section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="SliderSectionContent" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="MainSectionContent" runat="server">
    <section class="login_box_area section_gap">
        <div class="container">
            <div class="row justify-content-center">
                <div class="col-lg-6">
                    <div class="login_box_img">
                        <img class="img-fluid" src="img/login.jpeg" alt="" style="width: 400px; height: 500px;">
                        <div class="hover">
                            <div class="col-lg-10 col-md-10 mx-auto">
                                <h3 class="mb-30 text-center">Update Artist Profile</h3>
                                <div class="row">

                                    <div class="col-12 mt-10">
                                        <textarea class="form-control" id="txtName" placeholder="Artist Name" required runat="server" rows="4"></textarea>
                                    </div>

                                    <div class="col-12 mt-10">
                                        <textarea class="form-control" id="txtSurname" placeholder="Artist Last Name" required runat="server" rows="4"></textarea>
                                    </div>

                                    <div class="col-12 mt-10">
                                        <textarea class="form-control" id="txtEmail" placeholder="Artist Email" required runat="server" rows="4"></textarea>
                                    </div>

                                    <div class="col-12 mt-10">
                                        <textarea class="form-control" id="txtPhone" placeholder="Artist Phone Number" required runat="server" rows="4"></textarea>
                                    </div>

                                    <div class="col-12 mt-10">
                                        <textarea class="form-control" id="txtBio" placeholder="Artist Bio" required runat="server" rows="4"></textarea>
                                    </div>

                                    <div class="col-12 mt-10">
                                        <input type="text" class="form-control" id="txtSocials" placeholder="Website or Social Media Links" required runat="server" />
                                    </div>

                                    <div class="col-12 mt-10">
                                        <input type="text" class="form-control" id="txtPassword" placeholder="Enter New Password/Old Password If Unchanged" required runat="server" />
                                    </div>

                                    <div class="col-12 mt-10">
                                        <asp:Button ID="btnUpdate" runat="server" 
                                            Text="Update Profile" CssClass="genric-btn primary circle" OnClick="btnUpdate_Click" />
                                    </div>

                                    <div class="col-12 mt-10">
                                        <asp:Label ID="lblMessage" runat="server" CssClass="text-danger"></asp:Label>
                                    </div>

                                </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
    </section>
</asp:Content>