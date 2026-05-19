<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="single-product.aspx.cs" Inherits="ArtHaus_Website.single_product" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="banner-area organic-breadcrumb">
		<div class="container">
			<div class="breadcrumb-banner d-flex flex-wrap align-items-center justify-content-start">
				<div class="col-first">
					<h1>Artwork Detail Page</h1>
					<nav class="d-flex align-items-center">
						<a href="index.aspx">Home<span class="lnr lnr-arrow-right"></span></a>
						<a href="Category.aspx">Shop<span class="lnr lnr-arrow-right"></span></a>
						<a href="single-product.aspx">Artwork Details</a>
					</nav>
				</div>
			</div>
		</div>
	</section>
	<!-- End Banner Area -->
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="SliderSectionContent" runat="server">
	<!--================Single Product Area =================-->
	<div class="product_image_area" runat="server" >
		<div class="container">
			<div class="row s_product_inner">
				<div class="col-lg-6">
					
						<div class="single-prd-item" id="imgArt" runat="server">
							
						</div>
							
				</div>

					<!--product information-->
				<div class="col-lg-5 offset-lg-1">
					<div class="s_product_text">
						
						<asp:Label ID="lblTitle" runat="server" Text=""></asp:Label>

						<h2>R <asp:Label ID="lblPrice" runat="server" Text=""></asp:Label></h2>
						
						<ul class="list">
							<li><a class="active" href="#"><span>Category</span><asp:Literal ID="litCategory" runat="server"></asp:Literal> </a></li>
							<li><span>Product Availability: </span><asp:Literal ID="litInStock" runat="server"></asp:Literal></li>
						</ul>
						
						<p><asp:Label ID="lblDesc" runat="server" Text=""></asp:Label></p>

						<div class="product_count">
							<label for="qty">Quantity:</label>
							<input type="number" name="qty" id="idQty" min="1" value="1" title="Quantity:" class="input-text qty" runat="server">
						</div>

						<div class="card_area d-flex align-items-center">
							
							<asp:Button ID="btnAddCart" class="primary-btn" runat="server" Text="Add to Bag" style="border: none;" OnClick="btnAddCart_Click" />
						</div>
					</div>
				</div>
			</div>
		</div>
	</div>
	<!--================End Single Product Area =================-->
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="MainSectionContent" runat="server">





	<!--================Product Description Area =================-->
	<section class="product_description_area">
		<div class="container">
			<ul class="nav nav-tabs" id="myTab" role="tablist">
    <li class="nav-item">
        <a class="nav-link active" id="profile-tab" data-toggle="tab" href="#profile" role="tab" aria-controls="profile" aria-selected="false">Artist Details</a>
    </li>
    <li class="nav-item">
        <a class="nav-link" id="review-tab" data-toggle="tab" href="#review" role="tab" aria-controls="review" aria-selected="false">Reviews</a>
    </li>
    <li class="nav-item">
        <a class="nav-link" id="listings-tab" data-toggle="tab" href="#listings" role="tab" aria-controls="listings" aria-selected="false">Artwork Listings</a>
    </li>
</ul>

<div class="tab-content" id="myTabContent">
    <!-- Artist Details Tab -->
    <div class="tab-pane fade show active" id="profile" role="tabpanel" aria-labelledby="profile-tab">
        <div class="table-responsive" id="artistInfo" runat="server">
            <table class="table">
                <tbody>
                    <tr>
                        <td>
                            <h5>First Name</h5>
                        </td>
                        <td>
                            <h5 id ="afirstName" runat="server"></h5>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <h5>Last Name</h5>
                        </td>
                        <td>
                            <h5 id ="alastName" runat="server"></h5>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <h5>Bio</h5>
                        </td>
                        <td>
                            <h5 id ="aBio" runat="server"></h5>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <h5>Socials</h5>
                        </td>
                        <td>
                            <h5 id ="aSocials" runat="server"></h5>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <h5>Email</h5>
                        </td>
                        <td>
                            <h5 id ="aEmail" runat="server"></h5>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <h5>Verified</h5>
                        </td>
                        <td>
                            <h5 id ="aVerified" runat="server"></h5>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <h5 id="more" runat="server"></h5>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
    
    <!-- Reviews Tab -->
    <div class="tab-pane fade" id="review" role="tabpanel" aria-labelledby="review-tab">
        <div class="row">
            <div class="col-lg-6">
                <div class="review_box">
                    <h4>Add a Review</h4>
                    <section class="row contact_form" action="contact_process.php" method="post" id="reviewForm" novalidate="novalidate">
                        <div class="col-md-12">
                            <div class="form-group">
                                <input type="text" class="form-control" id="name" name="name" placeholder="Your Full name" onfocus="this.placeholder = ''" onblur="this.placeholder = 'Your Full name'">
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="form-group">
                                <input type="email" class="form-control" id="email" name="email" placeholder="Email Address" onfocus="this.placeholder = ''" onblur="this.placeholder = 'Email Address'">
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="form-group">
                                <input type="text" class="form-control" id="number" name="number" placeholder="Phone Number" onfocus="this.placeholder = ''" onblur="this.placeholder = 'Phone Number'">
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="form-group">
                                <textarea class="form-control" name="message" id="message" rows="1" placeholder="Review" onfocus="this.placeholder = ''" onblur="this.placeholder = 'Review'"></textarea>
                            </div>
                        </div>
                        <div class="col-md-12 text-right">
                            <button type="submit" value="submit" class="primary-btn">Submit Now</button>
                        </div>
                    </section>
                </div>
            </div>
        </div>
    </div>
    
    <!-- Listings Tab -->
    <div class="tab-pane fade" id="listings" role="tabpanel" aria-labelledby="listings-tab">
        <div class="row">
            <div class="col-lg-12">
                <div class="comment_list">
                    <div class="review_item" id="artworkListings" runat="server">
                        <!-- Listings will be populated dynamically -->
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
		</div>
	</section>
	<!--================End Product Description Area =================-->

</asp:Content>
