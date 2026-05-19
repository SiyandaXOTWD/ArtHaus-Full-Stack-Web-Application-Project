<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="ArtHaus_Website.Register" %>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="banner-area organic-breadcrumb">
		<div class="container">
			<div class="breadcrumb-banner d-flex flex-wrap align-items-center justify-content-start">
				<div class="col-first">
					<h1>Register</h1>
					<nav class="d-flex align-items-center">
						<a href="index.aspx">Home<span class="lnr lnr-arrow-right"></span></a>
						<a href="Register.aspx">Register</a>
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
                    <img class="img-fluid" src="img/login.jpeg" alt="" style="width: 400px; height: 650px;">
                    <div class="hover">
                        <div class="col-lg-10 col-md-10 mx-auto">
                            <h3 class="mb-30 text-center">Registration Form</h3>

                            <!-- Form starts here -->
                                <div style="color:aquamarine; text-align:left; margin-bottom: 7px;">
                                        <p style="color:aquamarine; margin: 0 10px 0 0;">Please select User:</p>
                                         <input type="radio" id="rdCustomer" name="type" value="Customer" runat="server" required>
                                         <label for="Customer">Customer</label>

                                         <input type="radio" id="rdArtist" name="type" value="Artist" runat="server" required>
                                         <label for="Artist">Artist</label>
                                </div>
                                
                                <div class="row">
                                    <div class="col-12 mt-10">
                                        <input type="text" class="form-control" name="firstName" id="txtfirstName"
                                            placeholder="Name" required runat="server">
                                    </div>

                                    <div class="col-12 mt-10">
                                        <input type="text" class="form-control" name="lastName" id="txtlastName"
                                            placeholder="Surname" required runat="server">
                                    </div>

                                    <div class="col-12 mt-10">
                                        <input type="email" class="form-control" name="Email" id="txtEmail"
                                            placeholder="Email" required runat="server">
                                    </div>

                                    <div class="col-12 mt-10">
                                        <input type="password" class="form-control" name="Password" id="txtPassword"
                                            placeholder="Password" required runat="server">
                                    </div>

                                    <div class="col-12 mt-10">
                                        <input type="password" class="form-control" name="ConfirmPassword" id="txtConfirmPassword"
                                            placeholder="Confirm Password" required runat="server">
                                    </div>

                                    <div class="col-12 mt-10">
                                        <input type="text" class="form-control" name="ContactNumber" id="txtContact"
                                            placeholder="Contact Number" required runat="server">
                                    </div>

                                    

                                    <div class="col-12 mt-10">
                                        <asp:Button ID="btnRegister" runat="server" Text="Register"
                                            CssClass="generic-btn" OnClick="btnRegister_Click" />
                                    </div>
                                </div>
                            
                            <!-- Form ends here -->

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</section>


</asp:Content>
