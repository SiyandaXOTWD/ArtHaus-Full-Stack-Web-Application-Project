<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="addProduct.aspx.cs" Inherits="ArtHaus_Website.addProduct" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="banner-area organic-breadcrumb">
		<div class="container">
			<div class="breadcrumb-banner d-flex flex-wrap align-items-center justify-content-start">
				<div class="col-first">
					<h1>Add Product</h1>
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
    <section>
    <div class="container">
       <div class="row justify-content-center">
         <div class="col-lg-6">
           <div class="login_box_img">
                <div class="hover">
                   <div class="col-lg-10 col-md-10 mx-auto">
                      <h3 class="mb-30 text-center">Artwork Upload Form</h3>

                       <div class="row">

                       <div class="col-12 mt-10">
                          <input type="text" class="form-control" id="txtImage"
                           placeholder ="Image URL" required runat="server" />
                        </div>
                                    
                       <div class="col-12 mt-10">
                          <input type="text" class="form-control" id="txtName"
                          placeholder="Art Title" required runat="server" />
                        </div>

                       <div class="col-12 mt-10">
                         <input type="text" class="form-control" id="txtDescription"
                         placeholder="Description" required runat="server" />
                      </div>

                     <div class="col-12 mt-10">
                        <asp:RadioButton ID="btnIsOriginal" runat="server" Text="I Am Uploading The Original To List for an Auction" OnCheckedChanged="btnIsOriginal_CheckedChanged" AutoPostBack="true" />
                     </div>

                    <div class="col-12 mt-10">
                       <input type="number" step="1.00" class="form-control" id="txtPrice"
                          placeholder="Enter Fixed Price(For Replicas) / Starting Price (For Auction) (e.g. 0.00)" required runat="server" />
                     </div>
                           
                     <div class="col-12 mt-10">
                       <input type="number" class="form-control" id="txtQuantity"
                       placeholder="How Many Replicas Are Up For Sale" required runat="server" />
                    </div>

                    <div class="col-12 mt-10">
                       <input type="text" class="form-control" id="txtEmail"
                       placeholder="Enter The Artist's Email" required runat="server" />
                    </div>

                    <div class="col-12 mt-10">
                       <input type="text" class="form-control" id="txtCategory"
                       placeholder="What Category Does The Peice Fall Under" required runat="server" />
                    </div>

                    <div class="col-12 mt-10">
                        <label>Enter The Auction End Date</label>
                        <asp:Calendar ID="EndDateId" runat="server"></asp:Calendar>
                    </div>

                    <div class="col-12 mt-10">       
                       <asp:Label ID="lblResponse" runat="server" Text=""></asp:Label>
                   </div>

                   <div class="col-12 mt-10">
                   <asp:Button ID="btnAdd" runat="server"
                   Text="Add Product"
                   CssClass="generic-btn success circle"
                   OnClick="btnAdd_Click" />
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