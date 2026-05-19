<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="checkout.aspx.cs" Inherits="ArtHaus_Website.WebForm2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="banner-area organic-breadcrumb">
        <div class="container">
            <div class="breadcrumb-banner d-flex flex-wrap align-items-center justify-content-start">
                <div class="col-first">
                    <h1>Checkout</h1>
                    <nav class="d-flex align-items-center">
                        <a href="index.aspx">Home<span class="lnr lnr-arrow-right"></span></a>
                        <a href="checkout.aspx">Checkout</a>
                    </nav>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="SliderSectionContent" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="MainSectionContent" runat="server">
    <!--================Checkout Area =================-->
    <section class="checkout_area section_gap">
        <div class="container">
            
            <div class="cupon_area">
                <div class="check_title">
                    <h2>Have a coupon? <a href="#">Click here to enter your code</a></h2>
                </div>
                <input type="text" placeholder="Enter coupon code">
                <a class="tp_btn" href="#">Apply Coupon</a>
            </div>
            <div class="billing_details">
                <div class="row">
                    <div class="col-lg-8">
                        <h3>Billing Details</h3>
                        <section class="row contact_form" action="#" method="post" novalidate="novalidate">
                            <div class="col-md-6 form-group p_star">
                                <input type="text" class="form-control" id="first" name="name" runat="server" placeholder="First name">
                                <%--<span class="placeholder" data-placeholder="First name"></span>--%>
                            </div>
                            <div class="col-md-6 form-group p_star">
                                <input type="text" class="form-control" id="last" name="name" runat="server" placeholder="Last name">
                                <!--<span class="placeholder" data-placeholder="Last name"></span>-->
                            </div>
                            <div class="col-md-12 form-group">
                                <input type="text" class="form-control" id="company" name="company" placeholder="Company name" runat="server">
                            </div>
                            <div class="col-md-6 form-group p_star">
                                <input type="text" class="form-control" id="number" name="number" runat="server" placeholder="Phone number">
                               <%-- <span class="placeholder" data-placeholder="Phone number"></span>--%>
                            </div>
                            <div class="col-md-6 form-group p_star">
                                <input type="text" class="form-control" id="email" name="compemailany" runat="server" placeholder="Email Address">
                               <%-- <span class="placeholder" data-placeholder="Email Address"></span>--%>
                            </div>
                            <div class="col-md-12 form-group p_star">
                                <select class="country_select" id="country" runat="server">
                                    <option value="1">South Africa</option>
                                    <option value="2">Other Country</option>
                                </select>
                            </div>
                            <div class="col-md-12 form-group p_star">
                                <input type="text" class="form-control" id="add1" name="add1" runat="server" placeholder="Address line 01">
                             <%--   <span class="placeholder" data-placeholder="Address line 01"></span>--%>
                            </div>
                            <div class="col-md-12 form-group p_star">
                                <input type="text" class="form-control" id="add2" name="add2" runat="server" placeholder="Address line 02">
                              <%--  <span class="placeholder" data-placeholder="Address line 02"></span>--%>
                            </div>
                            <div class="col-md-12 form-group p_star">
                                <input type="text" class="form-control" id="city" name="city" runat="server" placeholder="Town/City">
                               <%-- <span class="placeholder" data-placeholder="Town/City"></span>--%>
                            </div>
                            <div class="col-md-12 form-group p_star">
                                <select class="country_select" id="province" runat="server">
                                    <option value="1">Gauteng</option>
                                    <option value="2">Western Cape</option>
                                    <option value="3">KwaZulu-Natal</option>
                                    <option value="4">Eastern Cape</option>
                                    <option value="5">Free State</option>
                                    <option value="6">Limpopo</option>
                                    <option value="7">Mpumalanga</option>
                                    <option value="8">North West</option>
                                    <option value="9">Northern Cape</option>
                                </select>
                            </div>
                            <div class="col-md-12 form-group">
                                <input type="text" class="form-control" id="zip" name="zip" placeholder="Postcode/ZIP" runat="server">
                            </div>
                            <div class="col-md-12 form-group">
                                <div class="creat_account">
                                    <input type="checkbox" id="f-option2" name="selector">
                                    <label for="f-option2">Create an account?</label>
                                </div>
                            </div>
                            <div class="col-md-12 form-group">
                                <div class="creat_account">
                                    <h3>Shipping Details</h3>
                                    <input type="checkbox" id="f-option3" name="selector">
                                    <label for="f-option3">Ship to a different address?</label>
                                </div>
                                <textarea class="form-control" name="message" id="message" rows="1" placeholder="Order Notes" runat="server"></textarea>
                            </div>
                        </section>
                    </div>
                    <div class="col-lg-4">
                        <div class="order_box">
                            <h2>Your Order</h2>
                            <ul class="list" id="orderItemsList" runat="server">
                                <li><a href="#">Product <span>Total</span></a></li>
                                <!-- Items will be populated dynamically -->
                            </ul>
                            <ul class="list list_2" id="orderSummary" runat="server">
                                <li><a href="#">Subtotal <span id="subtotal" runat="server">R0.00</span></a></li>
                                <li><a href="#">Shipping <span>Flat rate: R50.00</span></a></li>
                                <li><a href="#">Total <span id="total" runat="server">R0.00</span></a></li>
                            </ul>
                            <div class="payment_item">
                                <div class="radion_btn">
                                    <input type="radio" id="f-option5" name="selector">
                                    <label for="f-option5">Check payments</label>
                                    <div class="check"></div>
                                </div>
                                <p>Please send a check to Store Name, Store Street, Store Town, Store State / County,
                                    Store Postcode.</p>
                            </div>
                            <div class="payment_item active">
                                <div class="radion_btn">
                                    <input type="radio" id="f-option6" name="selector" checked>
                                    <label for="f-option6">Paypal </label>
                                    <img src="img/product/card.jpg" alt="">
                                    <div class="check"></div>
                                </div>
                                <p>Pay via PayPal; you can pay with your credit card if you don't have a PayPal
                                    account.</p>
                            </div>
                            <div class="creat_account">
                                <input type="checkbox" id="f-option4" name="selector">
                                <label for="f-option4">I've read and accept the </label>
                                <a href="#">terms & conditions*</a>
                            </div>
                            <asp:Button ID="btnProceedPayment" class="primary-btn" runat="server" Text="Proceed to Payment" OnClick="btnProceedPayment_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
    <!--================End Checkout Area =================-->
</asp:Content>