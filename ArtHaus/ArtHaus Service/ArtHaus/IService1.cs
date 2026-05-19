using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace ArtHaus
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public interface IService1
    {
        [OperationContract]
        List<Artwork> GetArtworks(); //Getting all the products

        [OperationContract]
        bool AddArt(string title, string description, decimal price, string pic, string category, string userEmail, bool isOriginal, int quantity, DateTime? auctionEndDate);

        [OperationContract]
        bool Register(User user);

        [OperationContract]
        Artwork GetArtById(int artId);

        [OperationContract]
        bool BecomeArtist(int userId, string bio, string websiteUrl);

        [OperationContract]
        User Login(string email, string password);

        [OperationContract]
        bool addCartItem(int cartId, int Listingid, int cQuatinty);
        [OperationContract]
        bool QuantityUpdate(int aId, int quantity);

        [OperationContract]
        bool CreateCart(int uId);

        [OperationContract]
        Cart getCart(int uID);

        [OperationContract]
        CartItem getCartItem(int LId);

        [OperationContract]
        List<CartItem> getItems(int cId);



        [OperationContract]
        List<Listing> GetListingsByArtwork(int artworkId);

        [OperationContract]
        Listing GetListingById(int listingId);

        [OperationContract]
        List<Listing> GetAuctionListings();

        [OperationContract]
        List<Listing> GetFixedPriceListings();

        [OperationContract]
        User GetUserById(int userId);

        [OperationContract]
        Artist GetArtistByUserId(int userId);

        [OperationContract]
        List<UnverifiedArtist> GetArtists();

        [OperationContract]
        bool DeleteArt(int artID);

        [OperationContract]
        bool UpdateArt(int artId, string title, string description, string category,
                             int quantity, decimal price, DateTime auctionEndDate);

        [OperationContract]
        bool UpdateArtist(int artistId, string bio, string socials);

        [OperationContract]
        bool EditProfile(int userId, string firstName, string lastName,
                               string password, string phone);

        [OperationContract]
        bool PlaceBid(int listingId, int userId, decimal bidAmount);

        [OperationContract]
        List<Bid> GetBidsForListing(int listingId);

        [OperationContract]
        int AddArtwork(string title, string description, string pic, string cat, int artistId);

        [OperationContract]
        bool AddListing(int artworkId, bool isOriginal, decimal price, int quantity, DateTime? auctionEndDate);

        [OperationContract]
        bool RejectListing(int listingId);

        [OperationContract]
        bool ApproveListing(int listingId);

        [OperationContract]
        List<Listing> GetPendingListings();

        [OperationContract]
        Invoice GetInvoiceForOrder(int orderId);

        [OperationContract]
        Order GetOrderForInvoice(int invoiceId);

        [OperationContract]
        List<OrderItem> GetOrderItemsForInvoice(int invoiceId);

        [OperationContract]
        bool UpdateInvoiceStatus(int invoiceId, string status, string payFastPaymentId);

        [OperationContract]
        List<Invoice> GetInvoicesForUser(int userId);

        [OperationContract]
        Invoice GetInvoiceById(int invoiceId);

        [OperationContract]
        int CreateOrderFromCart(int userId, string shippingAddress);

        [OperationContract]
        bool ApplyToBecomeArtist(int userId, string bio, string socials);

        [OperationContract]
        bool VerifyArtist(int userId, bool isApproved);

        [OperationContract]
        UnverifiedArtist GetUnverifiedArtistById(int artistId);

        [OperationContract]
        List<UnverifiedArtist> GetUnverifiedArtists();

        [OperationContract]
        List<Artwork> GetArtworksByArtist(int artistId);

        [OperationContract]
        List<Listing> GetListingsByArtist(int artistId);

        [OperationContract]
        bool RemoveCartItem(int cartId, int listingId);

        [OperationContract]
        bool ClearCart(int cartId);

        [OperationContract]
        bool DeleteListing(int listingId);

        [OperationContract]
        bool UpdateListing(int listingId, decimal price, int quantity, DateTime? auctionEndDate);
    }

}
