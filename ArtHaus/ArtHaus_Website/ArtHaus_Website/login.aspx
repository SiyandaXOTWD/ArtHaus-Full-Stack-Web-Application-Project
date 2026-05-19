<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="ArtHaus_Website.login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="banner-area organic-breadcrumb">
		<div class="container">
			<div class="breadcrumb-banner d-flex flex-wrap align-items-center justify-content-start">
				<div class="col-first">
					<h1>Login</h1>
					<nav class="d-flex align-items-center">
						<a href="index.html">Home<span class="lnr lnr-arrow-right"></span></a>
						<a href="category.html">Login/Register</a>
					</nav>
				</div>
			</div>
		</div>
	</section>
	<!-- End Banner Area -->
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="SliderSectionContent" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="MainSectionContent" runat="server">
		<!--================Login Box Area =================-->
	<section class="login_box_area section_gap">
		<div class="container">
			<div class="row">
				<div class="col-lg-6">
					<div class="login_box_img">
						<img class="img-fluid" src="img/login.jpeg" alt="" style="width: 350px; height: 400px;">
						<div class="hover">
							<h4>Welcome To ArtHaus</h4>
							<p>Where Art Finds A Home!</p>
							<div >
								<a href="Register.aspx">Create an Account</a>
							</div>
						</div>
					</div>
				</div>
				<div class="col-lg-6">
					<div class="login_form_inner">
						<h3>Log in to enter</h3>
						<section class="row login_form" method="post" id="contactForm" novalidate="novalidate">
							<div class="col-md-12 form-group">
								<input type="text" class="form-control" id="txtEmail" runat="server" name="name" placeholder="email" onfocus="this.placeholder = ''" onblur="this.placeholder = 'Username'">
							</div>
							<div class="col-md-12 form-group">
								<input type="password" class="form-control" id="txtPassword" runat="server" name="name" placeholder="Password" onfocus="this.placeholder = ''" onblur="this.placeholder = 'Password'">
							</div>

							<div class="button-group-area mt-40">
								<asp:Button ID="btnlogin" runat="server"
									
									Text="Log In"
									OnClick="btnlogin_Click"
									Style="padding: 5px 210px; font-size: 15px;color: #fff;
									background: #3ca59d; border: none;border-radius: 8px;
									transition: background 0.3s ease; cursor: pointer;" />
							</div>

							
								<div>
									<asp:Label ID="lblResponse" runat="server" Text=""></asp:Label>
								</div>
							

							<div class="col-md-12 form-group">

								<a href="#">Forgot Password?</a>
							</div>
						</section>
					</div>
				</div>
			</div>
		</div>
	</section>
	<!--================End Login Box Area =================-->
</asp:Content>
