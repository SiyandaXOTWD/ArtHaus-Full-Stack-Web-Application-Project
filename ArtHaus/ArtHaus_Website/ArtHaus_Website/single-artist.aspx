<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="single-artist.aspx.cs" Inherits="ArtHaus_Website.single_artist" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .artist-hero {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 60px 0;
            text-align: center;
        }
        
        .artist-profile {
            background: white;
            border-radius: 15px;
            box-shadow: 0 10px 30px rgba(0,0,0,0.1);
            margin-top: -80px;
            position: relative;
            z-index: 2;
        }
        
        .artist-image {
            width: 200px;
            height: 200px;
            border-radius: 50%;
            object-fit: cover;
            border: 5px solid white;
            box-shadow: 0 5px 15px rgba(0,0,0,0.2);
        }
        
        .artist-stats {
            background: #f8f9fa;
            border-radius: 10px;
            padding: 20px;
        }
        
        .stat-number {
            font-size: 2rem;
            font-weight: bold;
            color: #667eea;
        }
        
        .stat-label {
            color: #6c757d;
            font-size: 0.9rem;
        }
        
        .artwork-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(250px, 1fr));
            gap: 20px;
            margin-top: 30px;
        }
        
        .artwork-card {
            background: white;
            border-radius: 10px;
            overflow: hidden;
            box-shadow: 0 5px 15px rgba(0,0,0,0.1);
            transition: transform 0.3s ease;
        }
        
        .artwork-card:hover {
            transform: translateY(-5px);
        }
        
        .artwork-image {
            width: 100%;
            height: 200px;
            object-fit: cover;
        }
        
        .social-links a {
            display: inline-block;
            width: 40px;
            height: 40px;
            background: #667eea;
            color: white;
            border-radius: 50%;
            text-align: center;
            line-height: 40px;
            margin: 0 5px;
            transition: all 0.3s ease;
        }
        
        .social-links a:hover {
            background: #764ba2;
            transform: translateY(-3px);
        }
        
        .badge-verified {
            background: linear-gradient(135deg, #28a745, #20c997);
            color: white;
            padding: 5px 15px;
            border-radius: 20px;
            font-size: 0.8rem;
            font-weight: bold;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BannerContent" runat="server">
    <section class="artist-hero">
        <div class="container">
            <div class="row">
                <div class="col-12">
                    <h1 id="artistName" runat="server" class="display-4 mb-3"></h1>
                    <span class="badge-verified">Verified Artist</span>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="SliderSectionContent" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="MainSectionContent" runat="server">
    <div class="container">
        <!-- Artist Profile Section -->
        <div class="row justify-content-center">
            <div class="col-lg-10">
                <div class="artist-profile p-4 p-md-5">
                    <div class="row align-items-center">
                        <div class="col-md-4 text-center">
                            <div id="imgArt" runat="server">
                                <img src="img/artists/default-artist.jpg" alt="Artist" class="artist-image">
                            </div>
                            <div class="social-links mt-3" id="socialLinks" runat="server">
                                <!-- Social links will be added dynamically -->
                            </div>
                        </div>
                        <div class="col-md-8">
                            <div class="artist-info">
                                <h2 id="artistFullName" runat="server" class="mb-3"></h2>
                                <div class="artist-stats mb-4">
                                    <div class="row text-center">
                                        <div class="col-4">
                                            <div class="stat-number" id="artworksCount" runat="server">0</div>
                                            <div class="stat-label">Artworks</div>
                                        </div>
                                        <div class="col-4">
                                            <div class="stat-number" id="auctionsCount" runat="server">0</div>
                                            <div class="stat-label">Auctions</div>
                                        </div>
                                        <div class="col-4">
                                            <div class="stat-number" id="salesCount" runat="server">0</div>
                                            <div class="stat-label">Sales</div>
                                        </div>
                                    </div>
                                </div>
                                <div class="bio-section">
                                    <h5>About the Artist</h5>
                                    <p id="lblBio" runat="server" class="text-muted"></p>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Artist's Artwork Section -->
        <div class="row mt-5">
            <div class="col-12">
                <h3 class="mb-4">Featured Artworks</h3>
                <div class="artwork-grid" id="artworksContainer" runat="server">
                    <!-- Artworks will be populated dynamically -->
                </div>
            </div>
        </div>

        <!-- Contact Section -->
        <div class="row mt-5">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <h4 class="card-title">Contact Artist</h4>
                        <p class="card-text">Interested in commissioning work or purchasing artwork?</p>
                        <a href="#" class="btn btn-primary" id="contactButton" runat="server">Send Message</a>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>