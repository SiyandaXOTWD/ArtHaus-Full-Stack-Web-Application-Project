<%@ Page Title="Home" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="ArtHaus_Website.index" %>
<asp:Content ID="Content1" ContentPlaceHolderID="BannerContent" runat="server">
    <!-- start banner Area -->
    <section class="banner-area">
        <div class="container" style="padding-top: 100px">
            <div class="row fullscreen align-items-center justify-content-start">
                <div class="col-lg-12">
                        <!-- single-slide -->
                        <div class="row single-slide align-items-center d-flex">
                            <div class="col-lg-5 col-md-6">
                                <div class="banner-content">
                                    <h1><br />New South African <br />Artwork Collection!</h1>
                                    <p style="font-size:16px"><i>ArtHaus is an online marketplace connecting local artists with buyers. Artists can
                                       upload and sell their paintings, manage profiles/inventory, and accept commissioned
                                       work requests. Buyers browse artworks, read artist bios, and request custom pieces.
                                       The platform emphasizes direct artist-customer transactions with support for secure
                                       payments, local pickup, and commission negotiations. Amongst other features, ArtHaus also offers
                                       Auctions - where a user can place bids - to purchase the original piece of art instead of purchasing a replica.
                                    </i></p>
                                </div>
                            </div>
                            <div class="col-lg-7">
                                <div class="banner-img">
                                    <img class="img-fluid" src="data:image/jpeg;base64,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" alt="" />
                                </div>
                            </div>
                        </div>

                </div>
            </div>
        </div>
    </section>
    <!-- End banner Area -->
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainSectionContent" runat="server">
     <!-- start product Area -->
	<section class="owl-carousel active-product-area section_gap"  style="padding-top: 270px;">

        <div class="single-product-slider">
            <div class="row justify-content-center">
					<div class="col-lg-6 text-center">
						<div class="section-title">
							<h1>Replica Art Listings</h1>
							<p>Purchase a Replica of you Favourite Art Peice at a Fixed Price</p>
						</div>
					</div>
				</div>
			<div class="container">
				<div class="row" id="ReplicaProducts" runat="server">
					<!-- single product -->
					
				</div>
			</div>
            </div>

        <div class="single-product-slider">
            <div class="row justify-content-center">
					<div class="col-lg-6 text-center">
						<div class="section-title">
							<h1>Auction Art Listings</h1>
							<p>Purchase the Original Artwork on Auction</p>
						</div>
					</div>
				</div>
			<div class="container">
				<div class="row" id="AuctionProducts" runat="server">
					<!-- single product -->
					
				</div>
			</div>
        </div>
	</section>
	<!-- end product Area -->
    
    <!-- start features Area -->
    <section class="features-area section_gap">
        <div class="container">
            <div class="row features-inner">
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="single-features">
                        <div class="f-icon">
                            <img src="img/features/f-icon1.png" alt="" />
                        </div>
                        <h6>Free Delivery</h6>
                        <p>Free Shipping on all order</p>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="single-features">
                        <div class="f-icon">
                            <img src="img/features/f-icon2.png" alt="" />
                        </div>
                        <h6>Return Policy</h6>
                        <p>Free Shipping on all order</p>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="single-features">
                        <div class="f-icon">
                            <img src="img/features/f-icon3.png" alt="" />
                        </div>
                        <h6>24/7 Support</h6>
                        <p>Free Shipping on all order</p>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="single-features">
                        <div class="f-icon">
                            <img src="img/features/f-icon4.png" alt="" />
                        </div>
                        <h6>Secure Payment</h6>
                        <p>Free Shipping on all order</p>
                    </div>
                </div>
            </div>
        </div>
    </section>
    <!-- end features Area -->

    <!-- Start category Area -->
    <section class="category-area">
        <div class="container">
            <!-- Category content from your original HTML remains unchanged -->
            <!-- Copy the inner rows and image sections here -->
        </div>
    </section>
    <!-- End category Area -->


    <section class="exclusive-deal-area">
        <!-- Exclusive deal area content copied here -->
    </section>

    
</asp:Content>
