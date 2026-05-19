<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="cart.aspx.cs" Inherits="ArtHaus_Website.cart" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="banner-area organic-breadcrumb" style="max-width:1343px; margin:0 auto;">
		<div class="container">
			<div class="breadcrumb-banner d-flex flex-wrap align-items-center justify-content-start">
				<div class="col-first">
					<h1>Shopping Cart</h1>
					<nav class="d-flex align-items-center">
						<a href="index.aspx">Home<span class="lnr lnr-arrow-right"></span></a>
						<a href="addProduct.aspx">Add Product</a>
					</nav>
				</div>
			</div>
		</div>
	</section>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="SliderSectionContent" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="MainSectionContent" runat="server">
    <section class="cart_area">
        <div class="container">
            <div class="cart_inner">
                <div class="table-responsive">
                    <table class="table">
                    <thead>
                        <tr>
                            <th scope="col">Product</th>
                            <th scope="col">Price</th>
                            <th scope="col">Quantity</th>
                            <th scope="col">Total</th>
                        </tr>
                    </thead>

                    <!-- dynamic cart rows go here -->
                    <tbody id="cartRows" runat="server"></tbody>

                    
                    <tbody>
                        <tr class="bottom_button">
                            <td>
                                <asp:Button ID="btnUpdate" runat="server" class="gray_btn" Style="cursor:pointer" Text="Update Cart" OnClick="btnUpdate_Click" />
                            </td>
                            <td></td>
                            <td></td>
                            <td></td>
                        </tr>
                         <tr>
                            <td></td>
                            <td></td>
                            <td><h5>Subtotal</h5></td>
                            
                             <td><h5><asp:Label ID="lblSub" runat="server" Text=""></asp:Label></h5></td>
                        </tr>
                           <tr class="shipping_area">
                            <td></td>
                            <td></td>
                            <td><h5>Fees</h5></td>
                            <td>
                                <div class="shipping_box">

                                    <ul >
                                        <li><asp:Label ID="lblDiscount" runat="server" Text=""></asp:Label></li>
                                        <li><asp:Label ID="lblShipping" runat="server" Text=""></asp:Label></li>
                                        <li><asp:Label ID="lblShip" runat="server" Text=""></asp:Label></li>
                                        <li><asp:Label ID="lblTax" runat="server" Text=""></asp:Label></li>
                                         
                                    </ul>
                                    
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td></td>
                            <td><h5>Total</h5></td>
                            
                            <td><h5><asp:Label ID="lblTotal" runat="server" Text=""></asp:Label></h5></td>
                        </tr>
    
                        <tr class="out_button_area">
                            <td></td>
                            <td></td>
                            <td></td>
                            <td>
                                <div class="checkout_btn_inner d-flex align-items-center">
                                    
                                    <asp:Button ID="btnShop" runat="server" class="gray_btn" Style="cursor:pointer" Text="Continue Shopping" OnClick="btnShop_Click" />
                                    <asp:Button ID="btnCheck" runat="server" class="primary-btn" Style="border: none; box-shadow: none;" Text="Proceed to checkout" OnClick="btnCheck_Click" />
                                    
                                </div>
                            </td>
                        </tr>
                    </tbody>
                    </table>

                    <div id="Div1" runat="server" style="display:none;"></div>

                   <div id="cartWrapper" runat="server" style="display:none;"></div>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
