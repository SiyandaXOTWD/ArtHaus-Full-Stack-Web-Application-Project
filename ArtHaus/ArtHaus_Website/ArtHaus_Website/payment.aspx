<%@ Page Title="Payment" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="payment.aspx.cs" Inherits="ArtHaus_Website.payment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .payment-methods {
            margin-bottom: 20px;
        }
        .payment-method {
            border: 1px solid #ddd;
            padding: 15px;
            margin-bottom: 10px;
            border-radius: 5px;
        }
        .payment-method.active {
            border-color: #4CAF50;
            background-color: #f9f9f9;
        }
        .payment-details {
            display: none;
            margin-top: 15px;
            padding: 15px;
            border: 1px solid #ddd;
            border-radius: 5px;
        }
        .order-summary-table {
            width: 100%;
            border-collapse: collapse;
        }
        .order-summary-table th, .order-summary-table td {
            padding: 8px;
            text-align: left;
            border-bottom: 1px solid #ddd;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="banner-area organic-breadcrumb">
        <div class="container">
            <div class="breadcrumb-banner d-flex flex-wrap align-items-center justify-content-start">
                <div class="col-first">
                    <h1>Payment</h1>
                    <nav class="d-flex align-items-center">
                        <a href="index.aspx">Home<span class="lnr lnr-arrow-right"></span></a>
                        <a href="checkout.aspx">Checkout<span class="lnr lnr-arrow-right"></span></a>
                        <a href="payment.aspx">Payment</a>
                    </nav>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainSectionContent" runat="server">
    <section class="checkout_area section_gap">
        <div class="container">
            <div class="row">
                <div class="col-lg-8">
                    <div class="order_box">
                        <h2>Payment Method</h2>
                        <div class="payment-methods">
                            <div class="payment-method active" id="paypalMethod">
                                <div class="radion_btn">
                                    <input type="radio" id="f-option6" name="selector" checked>
                                    <label for="f-option6">PayPal</label>
                                    <img src="img/product/card.jpg" alt="">
                                    <div class="check"></div>
                                </div>
                                <p>Pay via PayPal; you can pay with your credit card if you don't have a PayPal account.</p>
                            </div>
                            
                            <div class="payment-method" id="creditCardMethod">
                                <div class="radion_btn">
                                    <input type="radio" id="f-option7" name="selector">
                                    <label for="f-option7">Credit Card</label>
                                    <img src="img/product/card.jpg" alt="">
                                    <div class="check"></div>
                                </div>
                                <div class="payment-details" id="creditCardDetails">
                                    <div class="form-group">
                                        <label for="cardNumber">Card Number</label>
                                        <input type="text" class="form-control" id="cardNumber" placeholder="1234 5678 9012 3456" runat="server">
                                    </div>
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label for="expiryDate">Expiry Date</label>
                                                <input type="text" class="form-control" id="expiryDate" placeholder="MM/YY" runat="server">
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label for="cvv">CVV</label>
                                                <input type="text" class="form-control" id="cvv" placeholder="123" runat="server">
                                            </div>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label for="cardName">Name on Card</label>
                                        <input type="text" class="form-control" id="cardName" placeholder="John Doe" runat="server">
                                    </div>
                                </div>
                            </div>
                        </div>
                        
                        <div class="creat_account">
                            <input type="checkbox" id="termsCheckbox" runat="server">
                            <label for="termsCheckbox">I've read and accept the </label>
                            <a href="#">terms & conditions*</a>
                        </div>
                    </div>
                </div>
                
                <div class="col-lg-4">
                    <div class="order_box">
                        <h2>Your Order</h2>
                        <div class="table-responsive">
                            <table class="order-summary-table">
                                <thead>
                                    <tr>
                                        <th>Product</th>
                                        <th>Total</th>
                                    </tr>
                                </thead>
                                <tbody id="orderItemsList" runat="server">
                                    <!-- Items will be populated dynamically -->
                                </tbody>
                                <tfoot>
                                    <tr>
                                        <td>Subtotal</td>
                                        <td id="subtotal" runat="server">R0.00</td>
                                    </tr>
                                    <tr>
                                        <td>Shipping</td>
                                        <td>R50.00</td>
                                    </tr>
                                    <tr>
                                        <td><strong>Total</strong></td>
                                        <td><strong id="total" runat="server">R0.00</strong></td>
                                    </tr>
                                </tfoot>
                            </table>
                        </div>
                        
                        <asp:Button ID="btnProcessPayment" runat="server" Text="Process Payment" CssClass="primary-btn" OnClick="btnProcessPayment_Click" />
                    </div>
                </div>
            </div>
        </div>
    </section>
    
    <script>
        // Toggle payment method details
        document.querySelectorAll('.payment-method').forEach(method => {
            method.addEventListener('click', function() {
                // Remove active class from all methods
                document.querySelectorAll('.payment-method').forEach(m => m.classList.remove('active'));
                // Add active class to clicked method
                this.classList.add('active');
                
                // Update radio button selection
                const radio = this.querySelector('input[type="radio"]');
                if (radio) radio.checked = true;
                
                // Show/hide payment details
                const creditCardDetails = document.getElementById('creditCardDetails');
                if (this.id === 'creditCardMethod') {
                    creditCardDetails.style.display = 'block';
                } else {
                    creditCardDetails.style.display = 'none';
                }
            });
        });
    </script>
</asp:Content>